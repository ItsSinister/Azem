# Azem

Soft-engage raid companion for Final Fantasy XIV.

Azem helps players believe raiding is for them — tagged learning parties, plain-language fight and role briefs, hoverable raid lingo, private after-duty coaching from casts and telegraphs, community guides, and pride-framed growth. No parse scoreboards. No shame.

## Commands

- `/azem`
- `/softengage`

## Repo layout

- `plugin/` — Dalamud plugin (API 15 / .NET 10)
- `content/` — lingo images + content copied into the plugin build
- `supabase/` — SQL migrations for the Azem backend
- `docs/` — product notes + playtest checklist

## Backend

Supabase project: `ayvgnjqapagczjfylzbs`  
URL: `https://ayvgnjqapagczjfylzbs.supabase.co`

Publishable/anon key only (baked in `SupabaseConfig` / settings). Never ship the secret key.

## Build

Requires XIVLauncher + Dalamud (`%AppData%\XIVLauncher\addon\Hooks\`).

```powershell
cd E:\Azem
dotnet build plugin\Azem.csproj -c Release
```

Output: `plugin\bin\Release\Azem.dll` (and packaged `Azem\` folder / `latest.zip` from the SDK).

## Playtest

See `docs/PLAYTEST.md` before submitting to Dalamud.

## Ethos

Raid Door energy: get people through the door, teach them their part kindly, match them with the right people.
