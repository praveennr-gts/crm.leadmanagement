# Step 2 — SQL run order

For an environment where nothing has been run yet. Everything from the earlier bundles is
consolidated here; ignore the `Sql/` folders inside the other two bundles, they're superseded.

Every script is safe to re-run except **02** (see its note) and **04**, which is a straight
`CREATE OR ALTER`.

| # | Script | What it does | Downtime |
|---|---|---|---|
| 01 | `01_AddSlideOriginColumns.sql` | `SlideOrigin` on both slide tables | none |
| 02 | `02_BackfillSlideOrigin.sql` | batched backfill to `AgentSelected` | none |
| 03 | `03_RecreateSlideTVP.sql` | drops 2 procs, recreates `SlideTVP` with `SlideOrigin` | **starts a window** |
| 04 | `04_RecreateSaveSlidesProcs.sql` | recreates both `SaveSlides` procs | **ends the window** |
| 05 | `05_AlterGetSlidesProcs.sql` | `GetSlides` returns `Location` + `SlideOrigin` | none |
| 06 | `06_CreateSlideIndexes.sql` | supporting indexes | none |
| 07 | `07_CreateFeedSnapshot.sql` | snapshot table, TVP, 4 procs | none |
| 08 | `08_CreateSyncAudit.sql` | audit table, TVP, 1 proc | none |
| 09a | `09a_CreateSyncRunsTable.sql` | run log table | none |
| 09b | `09b_CreateSyncRunProcs.sql` | run log procs | none |
| 10 | `10_AlterGetActiveAgentsAndBrokers.sql` | rewrites the driver query | none |

## Why this order

**01 → 02 → 03/04.** The column has to exist before the backfill, and before any procedure
references it. Backfilling before the type is recreated keeps the window in 03/04 short.

**03 and 04 are one unit.** A table type can't be altered, so it's dropped and recreated, and
both `SaveSlides` procedures have to be dropped first. Between the two scripts they don't exist
and carousel saves from the site fail. Run them back to back.

Only two procedures depend on `dbo.SlideTVP`. `usp_CRM_AgentWebsiteMediaCarousel_SaveSlides_NewAgentWebsite`
takes `SlideTVP_AgentWebsite`, a separate type, and is left alone.

**05 before any C# deploys.** `MediaCarouselBL.Sync` and the reordering path in
`CheckNewFeedListings` round-trip existing slides through `SaveSlides`. Until `GetSlides` returns
`Location`, that round trip writes it back as an empty string.

**10 last.** It reads the counts through the indexes from 06, and returns columns the deployed
code expects — so it should land close to the code deploy, not days before.

## Deploy sequence around the code

1. Scripts **01–02** — any time, no code dependency
2. **Deployment window**: scripts **03–04**
3. Scripts **05–09b** — any time after 04
4. Script **10**
5. Deploy the CRM solution with the Step 1 changes
6. Deploy the Windows Service, but **leave it stopped**
7. Run it once manually via `POST /trigger`, then read the audit table before letting the
   scheduler take over

## Verification after each script

01, 03, 04, 10 print or select their own verification at the end. After the full set:

```sql
-- All new objects present?
SELECT 'table' AS Kind, name FROM sys.tables
WHERE name IN ('MediaCarouselFeedSnapshots', 'MediaCarouselSyncAudit', 'MediaCarouselSyncRuns')
UNION ALL
SELECT 'type', name FROM sys.types
WHERE name IN ('SlideTVP', 'FeedSnapshotTVP', 'MediaCarouselSyncAuditTVP') AND is_table_type = 1
UNION ALL
SELECT 'proc', name FROM sys.procedures
WHERE name IN (
	'usp_CRM_MediaCarouselSync_ResolveIdWebsite',
	'usp_CRM_MediaCarouselSync_GetLatestSnapshot',
	'usp_CRM_MediaCarouselSync_SaveSnapshot',
	'usp_CRM_MediaCarouselSync_PurgeSnapshots',
	'usp_CRM_MediaCarouselSync_SaveAuditEntries',
	'usp_CRM_MediaCarouselSync_StartRun',
	'usp_CRM_MediaCarouselSync_CompleteRun',
	'usp_GetActiveAgentsAndBrokers',
	'usp_CRM_AgentWebsiteMediaCarousel_SaveSlides',
	'usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides',
	'usp_CRM_AgentWebsiteMediaCarousel_GetSlides',
	'usp_CRM_BrokerWebsiteMediaCarousel_GetSlides')
ORDER BY Kind, name;
-- Expect 3 tables, 3 types, 12 procedures.
```

```sql
-- No slide left without an origin
SELECT SUM(CASE WHEN SlideOrigin IS NULL THEN 1 ELSE 0 END) AS NullOrigins
FROM AgentWebsiteMediaCarousel_Slides;
SELECT SUM(CASE WHEN SlideOrigin IS NULL THEN 1 ELSE 0 END) AS NullOrigins
FROM BrokerWebsiteMediaCarousel_Slides;
```

## Two things to confirm before the first run

**The two `IdWebsite` resolutions must agree.** `usp_GetActiveAgentsAndBrokers` reads `IdWebsite`
off `BrokerWebsite_Active`; the snapshot procs resolve it through `Cache_ParentAccounts` +
`vw_AppUser_AppUserContexts`, matching the broker slide procs. They should give the same answer
for every broker. If not, the service stamps audit rows with one website and snapshots with
another. Query is in the header of script 07.

**`usp_CRM_BrokerWebsiteMediaCarousel_GetSlides` has a side effect.** It sets
`BrokerWebsite_TrialPeriod.IsBrokerWebsiteVisited = 1`. The sync calls `GetSlides` several times
per broker per night, so from the first run onwards every broker counts as having visited their
website, whether or not anyone opened it. If that flag drives onboarding e-mail, trial expiry or
reporting, it needs moving to a UI-only path before the service goes live. Nothing in the sync
depends on it.

## Rollback

01, 05–10 are additive or replace procedures — reverting means restoring the previous procedure
definitions and dropping the new objects. 02's undo is in the script and is only valid before the
first sync run. 03/04 revert by recreating `SlideTVP` without `SlideOrigin` and restoring both
`SaveSlides` bodies — keep a copy of the current ones before starting.
