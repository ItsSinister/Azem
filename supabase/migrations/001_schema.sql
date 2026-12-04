-- Azem MVP schema (already applied to project ayvgnjqapagczjfylzbs)

create extension if not exists "pgcrypto";

create table public.profiles (
  id uuid primary key references auth.users (id) on delete cascade,
  display_name text,
  created_at timestamptz not null default now(),
  trust_score integer not null default 100,
  is_suspended boolean not null default false
);

create table public.party_listings (
  id uuid primary key default gen_random_uuid(),
  host_id uuid not null references public.profiles (id) on delete cascade,
  title text not null,
  content_type text not null check (content_type in ('alliance', 'normal_raid', 'extreme')),
  fight_id text not null,
  roles_needed text[] not null default '{}',
  culture_tags text[] not null default '{}',
  note text,
  is_active boolean not null default true,
  vibe_verified boolean not null default false,
  created_at timestamptz not null default now(),
  expires_at timestamptz not null default (now() + interval '4 hours')
);

create table public.player_listings (
  id uuid primary key default gen_random_uuid(),
  player_id uuid not null references public.profiles (id) on delete cascade,
  content_type text not null check (content_type in ('alliance', 'normal_raid', 'extreme')),
  fight_id text,
  role_tags text[] not null default '{}',
  intent_tags text[] not null default '{}',
  note text,
  is_active boolean not null default true,
  created_at timestamptz not null default now(),
  expires_at timestamptz not null default (now() + interval '4 hours')
);

create table public.guides (
  id uuid primary key default gen_random_uuid(),
  author_id uuid not null references public.profiles (id) on delete cascade,
  fight_id text not null,
  role text not null check (role in ('tank', 'healer', 'dps', 'any')),
  guide_type text not null check (guide_type in ('text', 'visual_link')),
  title text not null,
  body text,
  external_url text,
  creator_credit text,
  helpful_count integer not null default 0,
  is_hidden boolean not null default false,
  needs_update boolean not null default false,
  created_at timestamptz not null default now()
);

create table public.guide_votes (
  id uuid primary key default gen_random_uuid(),
  guide_id uuid not null references public.guides (id) on delete cascade,
  voter_id uuid not null references public.profiles (id) on delete cascade,
  is_helpful boolean not null default true,
  created_at timestamptz not null default now(),
  unique (guide_id, voter_id)
);

create table public.reports (
  id uuid primary key default gen_random_uuid(),
  reporter_id uuid not null references public.profiles (id) on delete cascade,
  target_type text not null check (target_type in ('party', 'player', 'guide')),
  target_id uuid not null,
  reason text not null check (reason in ('wrong_info', 'mean_tone', 'fake_tags', 'harassment', 'other')),
  details text,
  created_at timestamptz not null default now()
);

create table public.vibe_checks (
  id uuid primary key default gen_random_uuid(),
  party_listing_id uuid references public.party_listings (id) on delete set null,
  reviewer_id uuid not null references public.profiles (id) on delete cascade,
  tags_matched boolean not null,
  created_at timestamptz not null default now()
);

alter table public.profiles enable row level security;
alter table public.party_listings enable row level security;
alter table public.player_listings enable row level security;
alter table public.guides enable row level security;
alter table public.guide_votes enable row level security;
alter table public.reports enable row level security;
alter table public.vibe_checks enable row level security;
