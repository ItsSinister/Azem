# Azem playtest checklist

Reload the plugin from Dalamud, then verify:

## Load
- [ ] `/xllog` shows `Azem ready` and `network/VFX hooks enabled` (or cast-bar-only fallback)
- [ ] `/azem` opens; Home reads clean (no unfinished “waiting on you” notes)
- [ ] Settings open; Supabase shows signed-in after Find/List if needed

## Soft engage
- [ ] Find Party / List Yourself load without errors
- [ ] Briefs open for a Dawntrail fight; blue words (mit, stack, GCD) show hover tips
- [ ] Lingo → Jargon lists mit / GCD / etc.

## Timeline + After Duty
- [ ] Enter any duty → `/xllog` shows `Azem timeline armed`
- [ ] Clear or leave after wipes → After Duty opens (if setting on) with timeline block
- [ ] Arcadion Normal: cue lines mention real ability names when possible
- [ ] Hooks line shows `cast bar + ActionEffect + VFX` when hooks installed

## Regression
- [ ] No spam errors in `/xllog` during a full pull
- [ ] Plugin unloads/reloads cleanly
