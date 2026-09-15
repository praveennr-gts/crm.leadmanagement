# Gabriels.CRM.Services.MediaCarouselSync — v4

Windows Service that reconciles Media Carousel listing slides against the listings feed for every
active agent and brokerage, once a night.

.NET Framework 4.7.2 · Autofac · Dapper via `BaseDataAccessLayer` · log4net through
`ExceptionLogger` · hand-rolled scheduler · `HttpListener` control endpoint.

**Two other pieces are required and ship separately:** the CRM solution changes
(`STEP1-FILE-CHANGES.md` and the 13 new files) and the SQL deployment scripts (`RUN-ORDER.md`,
scripts 01–10). Neither is optional — the service won't compile without the first or run without
the second.

---

## What one run does

Pre-flight: sample the first 30 agents holding listing slides. If **every** one returns an empty
feed, the feed is down rather than 30 carousels having been delisted overnight — abandon the run
without touching anything.

Then, per user, from a single feed read:

1. **Cleanup** — delete listing slides whose listing left the feed, and those whose listing lost
   its image. Not gated on Auto Activate. Agents left with no listing slides get Auto Activate
   switched back on.
2. **Auto-activate** — for opted-in users, create and activate slides for listings that are new
   since the last snapshot and have an image, capped per run.
3. **Mutual exclusivity** — if agent listings arrived, drop brokerage-sourced slides.
4. **Fallback** — last: if the carousel now has no active slides of any type, fill it from the
   brokerage's top listings.
5. **Snapshot** — record the feed exactly as returned, as tomorrow's baseline.

Users skipped: agents configured to show brokerage listings, extra admin rows for a brokerage
already processed, and repeat rows for one user. All three are counted in the run log.

## Rules the code assumes

- **A persisted listing slide is always active.** Imageless listings never become slides — the
  picker builds them from the feed on demand — so an image loss *deletes* the slide. Custom,
  location and neighborhood slides persist in either state.
- **"New" and "activate" are separate.** New = in the feed, absent from the last snapshot.
  Activate = has an image. A listing that arrives without a photo is in the snapshot from that day
  and never auto-activates later; same for anything beyond the per-run cap. Both stay available in
  the picker.
- **The snapshot is the raw feed**, unfiltered.
- **Brokerage carousels key on `IdWebsite`** and are shared by every admin on that brokerage.
- **The service never publishes.** `SaveSlides`, `DeleteSlide` and `SlidesActivation` write
  `Log_*WebsiteChanges` rows; a separate system acts on those.

## Setup

1. Apply the CRM solution changes and run SQL scripts 01–10.
2. Add this project to the solution and fix the six `ProjectReference` paths in the `.csproj`.
3. Wire the two `TODO`s — see below.
4. Fill in `App.config`, register the event log source, run with `--console` once.
5. Install: `sc.exe create "Gabriels.CRM.Services.MediaCarouselSync" binPath= "..." start= delayed-auto`

### The two TODOs

**`Program.RegisterAutoMapperProfiles`** — the slide mapping uses the static `Mapper` API and
throws until the global configuration is built. Call the solution's existing bootstrapper rather
than initialising a subset here, or the service and the web application will drift on how the same
objects map.

**`ContainerFactory.RegisterBatchOverrides`** — `IApplicationUserProvider` needs a registration.
`BusinessLayerModule` doesn't provide one; the web application does, backed by the current
request. Without it the container can't construct `ListingsBL` and the service fails at startup.
`ServiceApplicationUserProvider` is the intended stand-in — it throws rather than returning null,
because any path reaching ambient user resolution would be running with no account scoping.

The same file already overrides `IListingsBL` to drop its security interceptor, which expects a
logged-in user. That's safe here only because every listings call passes an explicit
`ListingsQueryContext`; anything added later must keep doing so.

## Configuration

| Setting | Default | Notes |
|---|---|---|
| `Scheduler.RunTimesLocal` | `08:00` | CSV of local `HH:mm` |
| `Sync.MaxDegreeOfParallelism` | `8` | |
| `Sync.PerUserRetryCount` | `2` | exponential backoff |
| `Sync.FailureRateThresholdPercent` | `25` | above this the run is `Failed`, below it `PartialSuccess` |
| `Carousel.BackgroundListingSlideCount` | `10` | per-run activation cap |
| `Carousel.FallbackListingCount` | `10` | brokerage listings requested on fallback |
| `Safety.GuardSampleSize` | `30` | agents sampled by the pre-flight check |
| `Snapshot.RetentionDays` | `7` | only the previous day is needed for correctness |
| `Http.Prefix` | `http://localhost:5005/` | unauthenticated — keep on loopback |

## Endpoints

`POST /trigger` — 202, or 409 while a run is in progress · `GET /status` · `GET /health`

## After a run

```sql
SELECT TOP 20 * FROM MediaCarouselSyncRuns ORDER BY StartedAt DESC;
SELECT * FROM MediaCarouselSyncAudit WHERE IdRun = <id> ORDER BY IdAppUser, CreatedAtUtc;
```

The audit table answers "why did my carousel change overnight" — one row per automated action.

E-mail goes out only on failure or when a user raised an alert; a clean run is silent, so absence
of mail is not proof the service ran. Use `/health` and the run log for that.

## First live run

Run it manually with `POST /trigger` before letting the scheduler have it, and read the audit
table before the second run. The whole image rule rests on `ListingFeedHelper.HasImage`, and if
that reads the feed wrongly the first run deletes far more than intended. `SlidesRemovedNoImage`
being large in the run summary is the signal to stop.

## Deliberate deviations from the tech notes

- **Fallback is checked at the end of the pass**, not inside cleanup — otherwise it fills a
  carousel that auto-activation is about to fill properly, and mutual exclusivity deletes the
  fallback slides seconds later in the same run.
- **New slides are inserted already active** rather than inserted inactive then activated one by
  one. Halves the round trips, and inactive listing slides are not a state that exists.
- **No per-user safety threshold** — only the pre-flight guard. A partial feed outage affecting a
  subset of users will delete their slides.

## Known gaps

- `usp_CRM_*MediaCarousel_SaveSlides` treats a batch as all-inserts or all-updates, so a mixed
  batch silently drops the new rows. The service always sends one kind at a time.
- `usp_CRM_BrokerWebsiteMediaCarousel_GetSlides` sets `BrokerWebsite_TrialPeriod.IsBrokerWebsiteVisited`.
  The sync calls it several times per broker per night, so every brokerage will read as visited
  whether or not anyone opened the site.
- `ListingSource` is hard-coded to `AgentListings` in the stored procedure until the column exists,
  so no agent is skipped yet.
- `GetFallbackBrokerListingsFeedAsync` is a stub returning an empty list — fallback will alert
  rather than fill until it's implemented.
- `HasImage` accepts any photo with a value while the mapper takes `Photos[0]`, so a listing whose
  first photo is empty but whose second isn't yields a slide with a blank image.
