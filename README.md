# Focus Compass

A Blazor WebAssembly (.NET 10) dashboard for life priorities, their areas, tasks, status and milestones.

- **Data:** everything lives in `wwwroot/data/priorities.json`. Edit that file (or ask Chief to) and push; Vercel rebuilds.
- **Statuses:** `Todo`, `Doing`, `Blocked`, `Done`. Set `"focus": true` on a task to pin it to *Focus now*.
- **Run locally:** `dotnet watch`
- **Deploy:** Vercel builds it with `vercel.json`, which installs the .NET 10 SDK during the build and serves the static `wwwroot` output.
