# Azem product lock

## Pitch
The encouraging raid platform that teaches you your role, builds your confidence, and matches you with groups — and groups with players — through clear culture tags.

## MVP
1. Two-sided tagged finder (parties + players) — shipped
2. Official fight overview + role briefs (plain language, accurate) — shipped
3. Inline lingo tooltips + Lingo & Markers page — shipped (diagrams; real screenshots optional)
4. Soft after-duty feedback (private, pride-framed) — shipped
5. Community guides + visual links + Helpful votes — shipped
6. Reports / vibe checks / demote→hide moderation — shipped
7. Veterans as mentors/teachers (light host tools) — shipped
8. Azem timeline engine (casts / ActionEffect / VFX) — shipped

## Ops
Apply `supabase/migrations/004_mvp_features.sql` and `005_fix_deactivate_rls.sql` in the Supabase SQL editor if not already applied.

## Timeline engine (Azem-owned)
Private cast-window coaching — not a parse meter.
- Every duty arms via `TimelineCatalog.Resolve` (dense + hand packs when authored)
- Hand packs: Arcadion Normal+Savage M1–M12, Dawntrail trials/EX
- Observer: `CombatSenseService` · Hooks: `NetworkSenseService` · Engine: `TimelineEngine`
- Feeds After Duty coaching only (no party ranks)

## Not in MVP
- Parse overlays / public DPS scoreboards
- BossMod-style automation
- Shame/blame party boards

## Content standard
Soft tone, hard accuracy. If a brief fits any boss, it's too vague to ship.

## Submit notes
- Plugin: `plugin/Azem.csproj` → Dalamud API 15 / .NET 10
- Commands: `/azem`, `/softengage`
- Ship publishable/anon Supabase key only (see `SupabaseConfig`)
