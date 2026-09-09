# Media Carousel — database deployment runbook

**CLM-19493** · staging first, then production. Neither environment has had any part of this
applied.

Sixteen files, run in filename order. Everything is idempotent: re-running a script that has
already been applied reports that and changes nothing. `00`, `98` and `99` are read-only.

**One deployment window is required, for scripts 04 and 05.** Everything else runs against a live
system.

This replaces the three earlier run-order documents and the earlier script sets — see the appendix
for what to delete.

---

## What this deploys

Two features that share a schema:

- the **Media Carousel sync service**, a nightly job reconciling listing slides against the
  listings feed — three new tables, and additions to existing carousel objects;
- the **Broker Listings picker**, letting an agent build their carousel from the brokerage's
  listings — one column and four procedure updates.

They ship together because both touch `usp_GetActiveAgentsAndBrokers` and the display option
procedures. Deploying them separately means editing the same objects twice.

---

## Before the deployment starts

Two things, and the second cannot be done afterwards.

**1. Run script 00 and read the output.** Three of its checks gate the deployment — see the next
section.

**2. Capture the current definitions** of the nine procedures and the `SlideTVP` type. Scripts 04,
05, 06, 07 and 13 replace them, and the only copy of what was there before is whatever is captured
now. The statements are at the top of script 98.

Every script in the set is now complete — there is no hand-editing left anywhere in it.

---

## Order

| # | Script | What it does | Window |
|---|---|---|---|
| 00 | `PreDeploymentChecks` | read-only survey; **three results gate the deployment** | – |
| 01 | `AddSlideOriginColumns` | `SlideOrigin` on both slide tables | no |
| 02 | `BackfillSlideOrigin` | sets existing slides to `AgentSelected`, batched | no |
| 03 | `AddListingSourceColumns` | `ListingSource` on both display option tables | no |
| 04 | `RecreateSlideTVP` | drops 2 procedures, recreates the type | **opens** |
| 05 | `RecreateSaveSlidesProcs` | recreates both `SaveSlides` | **closes** |
| 06 | `AlterGetSlidesProcs` | `GetSlides` returns `Location` + `SlideOrigin` | no |
| 07 | `AlterDisplayOptionProcs` | all four display option procedures carry `ListingSource` | no |
| 08 | `CreateSlideIndexes` | one index per slide table | no |
| 09 | `CreateFeedSnapshot` | snapshot table, type, 4 procedures | no |
| 10 | `CreateSyncAudit` | audit table, type, 1 procedure | no |
| 11 | `CreateSyncRunsTable` | run log table | no |
| 12 | `CreateSyncRunProcs` | run log procedures | no |
| 13 | `AlterGetActiveAgentsAndBrokers` | rewrites the sync's driver query | no |
| 98 | `RollbackReference` | **not runnable** — reference only, everything commented | – |
| 99 | `PostDeploymentVerification` | read-only; every check states its expected result | – |

### Why this order

**01 → 02 → 03 first.** Columns must exist before any procedure references them, and the backfill
wants to run while nothing else is touching the tables.

**04 and 05 are one unit.** A table type cannot be altered, so `SlideTVP` is dropped and recreated,
and every procedure taking it as a parameter must be dropped first. Between the two scripts both
`SaveSlides` procedures do not exist and **saving a carousel from the site fails**. Run them back to
back; the pair takes seconds.

**03 before 07 and 13.** Both read `ListingSource`. Adding the column first means each of those
procedures is written once, against a column that already exists.

**08 before 13.** The driver query aggregates slide counts across every active user; the indexes
are what stop that scanning both slide tables.

**13 last.** It is the query the service depends on and it returns columns only the new code
consumes, so it should land close to the application deploy rather than days earlier.

---

## The three results in script 00 that gate the deployment

**Check 2 — dependencies on `SlideTVP`.** Expect exactly two procedures:
`usp_CRM_AgentWebsiteMediaCarousel_SaveSlides` and `usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides`.
`usp_CRM_AgentWebsiteMediaCarousel_SaveSlides_NewAgentWebsite` should **not** appear — it takes
`SlideTVP_AgentWebsite`, a different type, and the query excludes it. **Anything else on that list
must be scripted for recreation before script 04 runs**, or it will be left broken.

**Check 3 — the current `SlideTVP` definition.** Compare against the `CREATE TYPE` in script 04. It
should match column for column, plus `SlideOrigin` at the end. If the live type differs, correct
script 04 before running it: it recreates the type from the definition written into it, and any
column it does not know about would be lost.

**Check 7 — `IdWebsite` resolution.** Expect no rows. Rows mean two parts of the system resolve a
broker's website differently, and the service would write audit rows against one and snapshots
against another. Worth resolving before go-live, though it does not block the scripts.

---

## Deploy sequence around the application

The scripts are backward compatible: the current application keeps working with all of them
applied. New columns are additive, and every procedure keeps its existing output plus extra
columns.

1. Script **00**, and act on the three checks
2. Capture the procedure definitions (script 98, top section)
3. Scripts **01–03** — any time
4. **Window:** scripts **04–05**
5. Scripts **06–13**
6. Script **99**, and confirm the results
7. Deploy the CRM application
8. Deploy the sync service, **stopped**
9. Trigger one run manually, read `MediaCarouselSyncAudit`, then let the schedule take over

Steps 7–9 belong to the application team, listed so the sequencing is visible.

**Script 06 must be applied before the application deploy.** The new code round-trips slides
through `SaveSlides`, and until `GetSlides` returns `Location` that round trip writes the column
back as an empty string. This is a pre-existing defect in `ReorderSlidesAsync` that script 06 also
fixes. Worth checking whether live data has already lost values:

```sql
SELECT COUNT(*) FROM AgentWebsiteMediaCarousel_Slides
WHERE [Type] IN ('video', 'location') AND ISNULL([Location], '') = '';
```

---

## Rollback

See script 98. The short version:

- **Nothing here deletes or rewrites existing data.** Script 02 is the only one that modifies
  existing rows, and only fills a column that was NULL.
- **Stopping the service is a complete mitigation** if the sync misbehaves. The application
  tolerates the schema being ahead of it, so the schema can stay.
- Full rollback is only needed if one of the *procedure* changes turns out to be the problem, and
  it depends entirely on the definitions captured in step 2 above.
- Script 02's undo is only valid before the first sync run. Afterwards, a service-written origin
  and a backfilled one are indistinguishable.

---

## Three known issues, none blocking

**Brokerages with no display option row see different settings than the sync uses.** The broker
`GetDisplayOption` falls back to the row at `IdWebsite = 0`; `usp_GetActiveAgentsAndBrokers` does
not, and treats a missing row as everything off. A broker could therefore see "Auto Activate: on"
and get no auto-activation. Safe direction, but confusing if anyone hits it. The two queries at the
foot of script 07 show what row 0 contains and how many brokerages are affected; if it matters, the
same fallback can be added to script 13.


**`usp_CRM_BrokerWebsiteMediaCarousel_GetSlides` marks the trial period as visited.** It sets
`BrokerWebsite_TrialPeriod.IsBrokerWebsiteVisited = 1` as a side effect. The sync calls `GetSlides`
several times per broker per night, so from the first run every brokerage reads as having visited
their website whether or not anyone opened it. If that flag drives onboarding email, trial expiry
or reporting, it needs moving to a UI-only path. Script 06 leaves the behaviour as it is —
changing it is an application decision, not a deployment fix.

**Repeat rows from `usp_GetActiveAgentsAndBrokers`.** It joins `AppUser_Contexts`, so a user with
several contexts is returned once per context. The service skips the repeats and counts them, so
this is not a correctness problem. Script 13 carries a commented `AND b.IsDefault = 1` that would
remove them at source; it is commented because the column was not confirmed. Check 8 in script 00
shows how many users are affected.

---

## Appendix — superseded files

Eighteen scripts from three earlier rounds are replaced by this set. Delete them, or the next
person to open the folder will not know which `03_RecreateSlideTVP` is current.

| Delete | Replaced by |
|---|---|
| `20260901-01 … 001_AlterExistingMediaCarouselObjects` | split across 01, 04, 05, 06 |
| `20260901-02 … 001b_BackfillSlideOrigin` | 02 |
| `20260901-03 … 002_CreateFeedSnapshot` | 09 |
| `20260901-04 … 003_CreateSyncAudit` | 10 |
| `20260902-01 … 03_RecreateSlideTVP` | 04 |
| `20260902-02 … 10_AlterGetActiveAgentsAndBrokers` | 13 |
| `20260902-03 … 11_AddListingSourceToDisplayOption` | split across 03 and 07 |
| `20260903-01 … 10` (all eleven) | 01–13 |
| `RUN-ORDER-20260902-01.md` | this document |
| `RUN-ORDER-20260903-02.md` | this document |
| `RUNBOOK-ORDER-20260907-03.md` | this document |

The `20260907` set is the same content as this one, renamed to a single date so the folder sorts
into run order. If those files are already staged for release, they can be used as they are, with
two exceptions worth taking from here instead:

- **script 05** — a syntax correction, described below
- **script 07** — now contains all four display option procedures in full. The `20260907` copy had
  only one, with instructions for the other three

### The correction in script 05

Both `SaveSlides` procedures update the slide table by name while the `FROM` clause aliases that
same table as `a`:

```sql
UPDATE [AgentWebsiteMediaCarousel_Slides]
SET ...
FROM [AgentWebsiteMediaCarousel_Slides] a
INNER JOIN @Slides b ON a.IdSlide = b.IdSlide
```

That form was harmless while nothing in the `SET` list referenced the alias. The new line does:
`,[SlideOrigin] = ISNULL(b.[SlideOrigin], a.[SlideOrigin])`, so an incoming NULL keeps whatever
origin the slide already had instead of blanking it. The update now targets the alias — `UPDATE a`
— which is the unambiguous form of the same statement. Behaviour is unchanged.

The alternative, `ISNULL(b.[SlideOrigin], 'AgentSelected')`, would relabel a `BrokerFallback` slide
as agent-chosen every time a caller saved without setting the column, and mutual exclusivity would
then never clean it up.

---

## Contacts

Questions on intent, or on any check that fails: Jira **CLM-19493**. Scripts 09–12 create objects
used only by the new service; 01–08 and 13 modify objects the live application uses today.
