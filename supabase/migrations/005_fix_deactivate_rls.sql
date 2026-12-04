-- Fix take-down: owners can deactivate their listings without RLS fighting the update.
-- Run in Supabase SQL editor.

create or replace function public.deactivate_party_listing(p_id uuid)
returns void
language plpgsql
security definer
set search_path = public
as $$
begin
  if auth.uid() is null then
    raise exception 'Not signed in';
  end if;

  update public.party_listings
    set is_active = false
    where id = p_id
      and host_id = auth.uid();

  if not found then
    raise exception 'Listing not found or not yours';
  end if;
end;
$$;

create or replace function public.deactivate_player_listing(p_id uuid)
returns void
language plpgsql
security definer
set search_path = public
as $$
begin
  if auth.uid() is null then
    raise exception 'Not signed in';
  end if;

  update public.player_listings
    set is_active = false
    where id = p_id
      and player_id = auth.uid();

  if not found then
    raise exception 'Listing not found or not yours';
  end if;
end;
$$;

grant execute on function public.deactivate_party_listing(uuid) to anon, authenticated;
grant execute on function public.deactivate_player_listing(uuid) to anon, authenticated;

-- Make update policies explicit: owner may change any columns on their row
-- (including is_active = false). Also let owners see their own inactive rows.
drop policy if exists "party_select_active" on public.party_listings;
drop policy if exists "party_update_own" on public.party_listings;
create policy "party_select_active" on public.party_listings
  for select using (
    (is_active = true and is_hidden = false)
    or auth.uid() = host_id
  );
create policy "party_update_own" on public.party_listings
  for update
  using (auth.uid() = host_id)
  with check (auth.uid() = host_id);

drop policy if exists "player_select_active" on public.player_listings;
drop policy if exists "player_update_own" on public.player_listings;
create policy "player_select_active" on public.player_listings
  for select using (
    (is_active = true and is_hidden = false)
    or auth.uid() = player_id
  );
create policy "player_update_own" on public.player_listings
  for update
  using (auth.uid() = player_id)
  with check (auth.uid() = player_id);
