# Focus Compass: how Chief updates it

The site is a static Blazor WebAssembly app on Vercel (https://focus-compass-beta.vercel.app/).
Every push to `main` redeploys in about 3 minutes. Only edit the JSON files under `wwwroot/data/`;
code changes are not needed for routine updates.

## The site is PUBLIC: privacy rules for anything written here
- No children's or relatives' names, no addresses or locations, no attendees, no event descriptions.
  Use generic labels: "Family time", "Family lunch", "Family birthday", "Errand".
- No third-party names (clients, contacts, barbers, friends). "Consulting lead gen" not "X's site".
- Don't mention the employer by name. Work project names Reid typed himself may appear.
- Don't copy Google Calendar `htmlLink` URLs: their `eid` encodes the account email. Day links are
  built by the app from the date.
- Skip the "Chief: morning/evening check-in" reminder events.

## wwwroot/data/today.json: calendar snapshot + shortlist (refresh after every check-in)
```json
{
  "generated": "2026-12-10T10:20:00+02:00",          // when the snapshot was taken (SAST offset)
  "days": [                                          // today + next 6 days, include empty days
    { "date": "2026-12-10", "events": [
      { "start": "07:00", "end": "16:00", "title": "Work", "kind": "work", "block": true },  // background band
      { "allDay": true, "title": "Family birthday", "kind": "family" },
      { "start": "08:15", "end": "08:45", "title": "5 km run", "kind": "health" }
    ]}
  ],
  "shortlist": [                                     // 5-10 items, today's must-dos
    { "title": "Verify the prepaid deploy", "priority": "career", "due": "2026-12-10", "done": false }
  ]
}
```
`kind` / `priority` take a priority id (`deen`, `family`, `craft`, `health`, `career`, `consultancy`,
`finances`, `home`) or `work` (= career) or `personal` (grey).

Refresh recipe: list Google Calendar events for today 00:00 to +7 days, drop check-in reminders,
sanitise titles per the rules above, rewrite `today.json`, set `generated`, update the shortlist from
the check-in, commit and push.

## wwwroot/data/priorities.json: priorities > areas > tasks + milestones
Task `status` is `Todo`, `Doing`, `Blocked` or `Done`; `"focus": true` pins it to "Focus now"; `"daily": true` marks a habit that repeats every day (shown with a "Daily" tag).
Bump `updated` (yyyy-MM-dd) whenever you change it.

## Ticks and tasks made on the page
Reid can tick any task or shortlist item, hide completed ones and add his own tasks on the page. These live only in that
browser's localStorage (`focus-compass.v1`), so they aren't in the repo, aren't public and Chief can't see them: ask him.
A tick is matched by priority id, area name and task title, so rewording a title drops its tick. When a task is confirmed
finished, set its `status` to `Done` here too.
