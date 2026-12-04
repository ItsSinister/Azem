-- Allow full-game duty categories in Azem listings.
-- Run in Supabase SQL Editor.

alter table public.party_listings
  drop constraint if exists party_listings_content_type_check;

alter table public.party_listings
  add constraint party_listings_content_type_check
  check (content_type in (
    'dungeon', 'trial', 'alliance', 'normal_raid', 'extreme', 'savage', 'ultimate'
  ));

alter table public.player_listings
  drop constraint if exists player_listings_content_type_check;

alter table public.player_listings
  add constraint player_listings_content_type_check
  check (content_type in (
    'dungeon', 'trial', 'alliance', 'normal_raid', 'extreme', 'savage', 'ultimate'
  ));
