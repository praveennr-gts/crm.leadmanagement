# Media Carousel — database deployment runbook

For staging, then production. Neither environment has had any part of this applied.

Fifteen scripts, run in numeric order. Everything is idempotent: re-running a script that has
already been applied reports that fact and changes nothing. `00` and `99` are read-only.

**One deployment window is required, for scripts 04 and 05.** Everything else can run against a
live system.

---

## What this deploys

Two features that share a schema:

- the **Media Carousel sync service**, a nightly job reconciling listing slides against the
  listings feed — new tables, and additions to existing carousel objects;
- the **Broker Listings picker**, letting an agent build their carousel from the brokerage's
  listings — one column and four procedure updates.

They ship together because both touch `usp_GetActiveAgentsAndBrokers` and the display option
procedures, and doing them separately means editing the same objects twice.

## Order

| # | Script | What it does | Window | Re-runnable |
|---|---|---|---|---|
| 00 | `PreDeploymentChecks` | read-only survey; **three results gate the deployment** | – | yes |
| 01 | `AddSlideOriginColumns` | `SlideOrigin` on both slide tables | no | yes |
| 02 | `BackfillSlideOrigin` | sets existing slides to `AgentSelected`, batched | no | yes |
| 03 | `AddListingSourceColumns` | `ListingSource` on both display option tables | no | yes |
| 04 | `RecreateSlideTVP` | drops 2 procedures, recreates the type | **opens** | yes |
| 05 | `RecreateSaveSlidesProcs` | recreates both `SaveSlides` | **closes** | yes |
| 06 | `AlterGetSlidesProcs` | `GetSlides` returns `Location` + `SlideOrigin` | no | yes |
| 07 | `AlterDisplayOptionProcs` | display option procedures carry `ListingSource` | no | yes |
| 08 | `CreateSlideIndexes` | one index per slide table | no | yes |
| 09 | `CreateFeedSnapshot` | snapshot table, type, 4 procedures | no | yes |
| 10 | `CreateSyncAudit` | audit table, type, 1 procedure | no | yes |
| 11 | `CreateSyncRunsTable` | run log table | no | yes |
| 12 | `CreateSyncRunProcs` | run log procedures | no | yes |
| 13 | `AlterGetActiveAgentsAndBrokers` | rewrites the sync's driver query | no | yes |
| 99 | `PostDeploymentVerification` | read-only; every check states its expected result | – | yes |

## Why this order

**01 → 02 → 03 first.** Columns must exist before any procedure references them, and the backfill
wants to run while nothing else is touching the tables.

**04 and 05 are one unit.** A table type cannot be altered, so `SlideTVP` is dropped and recreated,
and every procedure taking it as a parameter must be dropped first. Between the two scripts both
`SaveSlides` procedures do not exist and **saving a carousel from the site fails**. Run them back to
back; the pair takes seconds.

**03 before 13.** The driver query reads `ListingSource`. Adding the column first means that
procedure is written once, against a column that already exists.

**08 before 13.** The driver query aggregates slide counts across every active user; the indexes
are what keep that from scanning both slide tables.

**13 last.** It is the query the service depends on, and it returns columns only the new code
consumes. Land it close to the application deploy rather than days earlier.

---

## Three results in script 00 that gate the deployment

**Check 2 — dependencies on `SlideTVP`.** Expect exactly two procedures:
`usp_CRM_AgentWebsiteMediaCarousel_SaveSlides` and `usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides`.
`usp_CRM_AgentWebsiteMediaCarousel_SaveSlides_NewAgentWebsite` should **not** appear — it takes
`SlideTVP_AgentWebsite`, a different type, and the query excludes it. **Anything else in that list
must be scripted for recreation before script 04 runs**, or it will be left broken.

**Check 3 — current `SlideTVP` definition.** Compare against the `CREATE TYPE` in script 04. It
should match column for column, plus `SlideOrigin` at the end. If the live type differs, script 04
must be corrected before it runs — it recreates the type from the definition written into it, and
any column it does not know about would be lost.

**Check 7 — `IdWebsite` resolution.** Expect no rows. Rows mean two parts of the system resolve a
broker's website differently, and the service would write audit rows against one and snapshots
against another. Worth resolving before go-live, though it does not block the scripts themselves.

---

## Manual work inside script 07

Script 07 contains one complete procedure and instructions for three more, because those three
definitions were not available when it was written:

- `usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption` — add `,ListingSource` to the select list
- `usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption` — add the parameter and the assignment
- `usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption` — same

**Script these from the live definitions before the deployment starts.** Use
`ISNULL(@ListingSource, ListingSource)` in the `Set` procedures, exactly as written: a straight
assignment would let any caller still sending the old parameter list blank the column, and a blank
there quietly points a carousel at the other listings feed, which site visitors see.

The verification query at the end of script 07 reports `NO - not updated` for any of the four that
were missed.

---

## Application deploy

The scripts are backward compatible: the current application keeps working with all of them
applied. New columns are additive, and every procedure keeps its existing output plus extra
columns.

Suggested sequence:

1. Scripts **00–03** — any time
2. **Window:** scripts **04–05**
3. Scripts **06–13**
4. Script **99**, and confirm the results
5. Deploy the CRM application
6. Deploy the sync service, **stopped**
7. Trigger one run manually, read the audit table, then let the schedule take over

Steps 6 and 7 are the application team's, not the DBA team's — noted so the sequencing is visible.

**Script 06 must be applied before the application deploy.** The new code round-trips slides
through `SaveSlides`, and until `GetSlides` returns `Location`, that round trip writes the column
back as an empty string. This is a pre-existing defect in `ReorderSlidesAsync` that script 06 also
fixes; worth checking whether live data has already lost values:

```sql
SELECT COUNT(*) FROM AgentWebsiteMediaCarousel_Slides
WHERE [Type] IN ('video', 'location') AND ISNULL([Location], '') = '';
```

---

## Rollback

| Scripts | How to revert |
|---|---|
| 01, 03 | drop the columns; nothing reads them until the new code deploys |
| 02 | only meaningful before the first sync run — after that, service-written and backfilled origins are indistinguishable. Undo statements are in the script, commented |
| 04, 05 | recreate `SlideTVP` without `SlideOrigin` and restore both `SaveSlides` bodies. **Script the current definitions of both before starting** |
| 06, 07, 13 | restore the previous procedure definitions. **Script them before starting** |
| 08 | drop the two indexes |
| 09–12 | drop the new tables, types and procedures; nothing else references them |

Nothing in this deployment deletes or rewrites existing data. Script 02 is the only one that
modifies existing rows, and it only fills a column that was null.

---

## Two known issues, neither blocking

**`usp_CRM_BrokerWebsiteMediaCarousel_GetSlides` marks the trial period as visited.** It sets
`BrokerWebsite_TrialPeriod.IsBrokerWebsiteVisited = 1` as a side effect. The sync calls `GetSlides`
several times per broker per night, so from the first run every brokerage will read as having
visited their website whether or not anyone opened it. If that flag drives onboarding email, trial
expiry or reporting, it needs moving to a UI-only path. Script 06 leaves the behaviour as it is —
changing it is a decision for the application team, not a deployment fix.

**Repeat rows from `usp_GetActiveAgentsAndBrokers`.** It joins `AppUser_Contexts`, so a user with
several contexts is returned once per context. The service skips the repeats and counts them, so
this is not a correctness problem. Script 13 carries a commented `AND b.IsDefault = 1` that removes
them at source; it is commented because the column was not confirmed. Check 8 in script 00 shows
how many users this affects.

---

## Contacts

Questions on intent or on any check that fails: the Media Carousel sync work (Jira CLM-19303).
Scripts 09–12 create objects that exist only for the new service; 01–08 and 13 modify objects the
live application uses today.
