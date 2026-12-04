-- Azem MVP features: after-duty reflections, demote/hide, mentor host fields,
-- guides/votes/reports/vibe policies + helper RPCs.
-- Run in Supabase SQL editor after 001 + 003.

-- ---- Mentor / moderation columns on listings ----
alter table public.party_listings
  add column if not exists is_mentor_host boolean not null default false,
  add column if not exists wall_note text,
  add column if not exists teaching_promise text,
  add column if not exists demote_score integer not null default 0,
  add column if not exists is_hidden boolean not null default false;

alter table public.player_listings
  add column if not exists demote_score integer not null default 0,
  add column if not exists is_hidden boolean not null default false;

alter table public.guides
  add column if not exists demote_score integer not null default 0;

-- ---- Private after-duty reflections ----
create table if not exists public.after_duty_reflections (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references public.profiles (id) on delete cascade,
  fight_id text,
  content_type text,
  pride_tags text[] not null default '{}',
  note text,
  created_at timestamptz not null default now()
);

alter table public.after_duty_reflections enable row level security;

-- ---- Profiles auto-create on auth ----
create or replace function public.handle_new_user()
returns trigger
language plpgsql
security definer
set search_path = public
as $$
begin
  insert into public.profiles (id, display_name)
  values (
    new.id,
    coalesce(new.raw_user_meta_data->>'display_name', 'Adventurer')
  )
  on conflict (id) do nothing;
  return new;
end;
$$;

drop trigger if exists on_auth_user_created on auth.users;
create trigger on_auth_user_created
  after insert on auth.users
  for each row execute function public.handle_new_user();

-- ---- Helpful vote RPC ----
create or replace function public.vote_guide_helpful(p_guide_id uuid)
returns integer
language plpgsql
security definer
set search_path = public
as $$
declare
  inserted_rows integer := 0;
  new_count integer;
begin
  if auth.uid() is null then
    raise exception 'Not signed in';
  end if;

  insert into public.guide_votes (guide_id, voter_id, is_helpful)
  values (p_guide_id, auth.uid(), true)
  on conflict (guide_id, voter_id) do nothing;

  get diagnostics inserted_rows = row_count;
  if inserted_rows > 0 then
    update public.guides
      set helpful_count = helpful_count + 1
      where id = p_guide_id and is_hidden = false;
  end if;

  select helpful_count into new_count
  from public.guides
  where id = p_guide_id;

  return coalesce(new_count, 0);
end;
$$;

-- ---- Report + soft demote/hide ----
create or replace function public.submit_azem_report(
  p_target_type text,
  p_target_id uuid,
  p_reason text,
  p_details text default null
) returns void
language plpgsql
security definer
set search_path = public
as $$
declare
  score integer;
begin
  if auth.uid() is null then
    raise exception 'Not signed in';
  end if;

  if p_target_type not in ('party', 'player', 'guide') then
    raise exception 'Invalid target type';
  end if;

  if p_reason not in ('wrong_info', 'mean_tone', 'fake_tags', 'harassment', 'other') then
    raise exception 'Invalid reason';
  end if;

  insert into public.reports (reporter_id, target_type, target_id, reason, details)
  values (auth.uid(), p_target_type, p_target_id, p_reason, p_details);

  if p_target_type = 'party' then
    update public.party_listings
      set demote_score = demote_score + 1,
          is_hidden = (demote_score + 1) >= 3
      where id = p_target_id
      returning demote_score into score;
  elsif p_target_type = 'player' then
    update public.player_listings
      set demote_score = demote_score + 1,
          is_hidden = (demote_score + 1) >= 3
      where id = p_target_id
      returning demote_score into score;
  elsif p_target_type = 'guide' then
    update public.guides
      set demote_score = demote_score + 1,
          is_hidden = (demote_score + 1) >= 3 or is_hidden
      where id = p_target_id
      returning demote_score into score;
  end if;
end;
$$;

-- ---- Vibe check: mark party vibe_verified after 2 matching checks ----
create or replace function public.submit_vibe_check(
  p_party_listing_id uuid,
  p_tags_matched boolean
) returns void
language plpgsql
security definer
set search_path = public
as $$
declare
  match_count integer;
begin
  if auth.uid() is null then
    raise exception 'Not signed in';
  end if;

  insert into public.vibe_checks (party_listing_id, reviewer_id, tags_matched)
  values (p_party_listing_id, auth.uid(), p_tags_matched);

  if p_tags_matched then
    select count(*) into match_count
    from public.vibe_checks
    where party_listing_id = p_party_listing_id
      and tags_matched = true;

    if match_count >= 2 then
      update public.party_listings
        set vibe_verified = true
        where id = p_party_listing_id;
    end if;
  end if;
end;
$$;

grant execute on function public.vote_guide_helpful(uuid) to anon, authenticated;
grant execute on function public.submit_azem_report(text, uuid, text, text) to anon, authenticated;
grant execute on function public.submit_vibe_check(uuid, boolean) to anon, authenticated;

-- ---- RLS policies (idempotent drops) ----
-- profiles
drop policy if exists "profiles_select" on public.profiles;
drop policy if exists "profiles_update_own" on public.profiles;
create policy "profiles_select" on public.profiles for select using (true);
create policy "profiles_update_own" on public.profiles for update using (auth.uid() = id);

-- party_listings
drop policy if exists "party_select_active" on public.party_listings;
drop policy if exists "party_insert_own" on public.party_listings;
drop policy if exists "party_update_own" on public.party_listings;
create policy "party_select_active" on public.party_listings
  for select using (is_active = true and is_hidden = false);
create policy "party_insert_own" on public.party_listings
  for insert with check (auth.uid() = host_id);
create policy "party_update_own" on public.party_listings
  for update using (auth.uid() = host_id);

-- player_listings
drop policy if exists "player_select_active" on public.player_listings;
drop policy if exists "player_insert_own" on public.player_listings;
drop policy if exists "player_update_own" on public.player_listings;
create policy "player_select_active" on public.player_listings
  for select using (is_active = true and is_hidden = false);
create policy "player_insert_own" on public.player_listings
  for insert with check (auth.uid() = player_id);
create policy "player_update_own" on public.player_listings
  for update using (auth.uid() = player_id);

-- guides
drop policy if exists "guides_select" on public.guides;
drop policy if exists "guides_insert_own" on public.guides;
drop policy if exists "guides_update_own" on public.guides;
create policy "guides_select" on public.guides
  for select using (is_hidden = false);
create policy "guides_insert_own" on public.guides
  for insert with check (auth.uid() = author_id);
create policy "guides_update_own" on public.guides
  for update using (auth.uid() = author_id);

-- guide_votes
drop policy if exists "guide_votes_select" on public.guide_votes;
drop policy if exists "guide_votes_insert_own" on public.guide_votes;
create policy "guide_votes_select" on public.guide_votes for select using (true);
create policy "guide_votes_insert_own" on public.guide_votes
  for insert with check (auth.uid() = voter_id);

-- reports (insert only; no public read)
drop policy if exists "reports_insert_own" on public.reports;
create policy "reports_insert_own" on public.reports
  for insert with check (auth.uid() = reporter_id);

-- vibe_checks
drop policy if exists "vibe_insert_own" on public.vibe_checks;
drop policy if exists "vibe_select" on public.vibe_checks;
create policy "vibe_insert_own" on public.vibe_checks
  for insert with check (auth.uid() = reviewer_id);
create policy "vibe_select" on public.vibe_checks for select using (true);

-- after_duty_reflections (private)
drop policy if exists "reflections_select_own" on public.after_duty_reflections;
drop policy if exists "reflections_insert_own" on public.after_duty_reflections;
drop policy if exists "reflections_delete_own" on public.after_duty_reflections;
create policy "reflections_select_own" on public.after_duty_reflections
  for select using (auth.uid() = user_id);
create policy "reflections_insert_own" on public.after_duty_reflections
  for insert with check (auth.uid() = user_id);
create policy "reflections_delete_own" on public.after_duty_reflections
  for delete using (auth.uid() = user_id);
