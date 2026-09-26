# Media Carousel — database deployment runbook

**CLM-19493** · staging first, then production. *Updated 25 Sep for script 22.* **Staging has
the whole set applied** (00–21, the last on 22 Sep) apart from script 16 part B and script 22,
which goes on before the first sync run; **production has none of it.**

Twenty-six files, run in filename order. Everything is idempotent: re-running a script that has
already been applied reports that and changes nothing. `00`, `98` and `99` are read-only, and so is
`16` until its part B is uncommented.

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
| 12b | `CreateActiveWebsiteViews` | `AgentWebsite_Active` and `BrokerWebsite_Active` as **views** | no |
| 13 | `AlterGetActiveAgentsAndBrokers` | creates the sync's driver query | no |
| 14 | `CreateBulkDeleteSlides` | `SlideIdTVP` + bulk `DeleteSlides` procedures (agent and broker) | no |
| 15 | `FixSortingSlidesOrderNo` | agent and broker sorting procedures renumber *active* rows only, inactive to 0 | no |
| 16 | `ApplyOrderNoModel` | **data**: part A counts; part B deletes inactive listing rows and renumbers — *after the code deploy* | no |
| 17 | `FixGetSlidesTemplateTable` | `AgentWebsite…GetSlides`: typed default-agent branch read a dev-only table | no |
| 18 | `FixSortingSlidesOrderNo_ByIdWebsite` | the template's sorting procedure, same rule as 15 | no |
| 19 | `DefaultAgentTemplateDefaults` | three template defaults: `GetDisplayOption`, `SetDisplayOption`, `SaveSlides` | no |
| 20 | `SetSlideSettingsOrderNo` | a new active slide joins at the end | no |
| 21 | `SetSlideSettingsUpdateOrderNo` | editing a slide no longer moves it — *contains 20* | no |
| 22 | `GetSlidesMarkVisitedFlag` | broker `GetSlides`: the sync's reads no longer mark the trial as visited — *before the code* | no |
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

**12b before 13.** The driver query selects from the two `_Active` views. On staging neither
exists; on dev they exist as empty, hand-made tables that nothing populates. 12b replaces both with
views, so 13 has something to read and the set of users is recomputed on every run rather than
frozen at whatever a table held.

**13 close to the code deploy.** It is the query the service depends on and it returns columns
only the new code consumes.

**14 with the code deploy.** The bulk `DeleteSlides` procedures are called by the nightly cleanup,
the listing-source switch and the picker's "deactivate all". Code without the script fails on the
first bulk removal; the script without the code sits unused. It is additive and re-runnable, so
deploying it early is harmless.

**15 any time before the code.** It only tightens what the two sorting procedures do: active rows
1..N, inactive rows 0. The current application is unaffected.

**16 after the code, and in two steps.** Part A only counts; part B — commented out until someone
has read part A — deletes inactive listing rows on all three slide tables and renumbers the rest.
Run before the code deploy and the old application's listing seeding would recreate inactive rows
on the next screen open, undoing it. **This is the one script in the set that changes existing
data**; see Rollback.

**17–21 before the code, and after the DB team's routing.** Each is a DB-team procedure — routed for
the default agent on 16 and 21 Sep — taken verbatim with one fix applied. That makes the order
relative to the DB team's own production scripts the thing that matters, not the order within this
set:

| Script | Procedure(s) it replaces | Fix |
|---|---|---|
| 17 | `usp_CRM_AgentWebsiteMediaCarousel_GetSlides` | typed branch read `…_ByIdWebsite_NewAgentWebsite` |
| 18 | `usp_CRM_Sorting_SlidesOrderNo_ByIdWebsite` | OrderNo model, as 15 |
| 19 | `…_GetDisplayOption`, `…_SetDisplayOption`, `…_SaveSlides` | template defaults: `BrokerListings`, `BrokerSelected` |
| 20 | `…_SetSlideSettings` | new active slide at the end |
| 21 | `…_SetSlideSettings` | edits keep the slide's position; includes 20 |

**If the DB team's production scripts for these procedures run after 17–21, they silently undo
them.** Either the DB team folds the fixes into their own scripts (what the DB ticket asks), or
their routing deploys first and 17–21 run on top. 21 alone is enough where 20 has not run.

**22 before the code — strictly.** It adds `@MarkBrokerWebsiteVisited BIT = 1` to
`usp_CRM_BrokerWebsiteMediaCarousel_GetSlides`, and the `UPDATE` of
`BrokerWebsite_TrialPeriod.IsBrokerWebsiteVisited` runs only when it is 1. The default keeps every
existing caller as it is, so the script on its own changes nothing. The new code's sync reads pass
0 — against a procedure without the parameter that call fails, and the sync fails for every
brokerage. Not a DB-team routed procedure, so it has no ordering against their scripts; any time
after 06.

---

## What the staging run of script 00 showed

Script 00 was run on staging on 2026-09-10. Everything expected was present except the three
objects that scripts 12b and 13 now create. Three findings shaped this version of the set:

- **Both slide tables are heaps** — no indexes, no primary key. Script 08 is therefore not
  optional. Nothing further is done about it in this set; see "Known issues".
- **`AppUser_Contexts` has `IsDefault` and `IsActive`.** Script 13 now picks one context per user
  instead of returning one row per context. Staging has users with four.
- **`SlideTVP` matches script 04 exactly.** `sys.columns.max_length` is in bytes, so the `1000`s in
  the output are `nvarchar(500)` — a reader comparing 1000 to 500 would wrongly conclude they
  differ.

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

**Check 7 — `IdWebsite` resolution.** Skips with a message until script 12b has run, then expect
no rows. The views derive `IdWebsite` through the same join the check compares against, so it now
passes by construction — kept because it would catch anyone later changing one side and not the
other.

---

## Deploy sequence around the application

The scripts are backward compatible: the current application keeps working with all of them
applied. New columns are additive, and every procedure keeps its existing output plus extra
columns.

1. Script **00**, and act on the three checks
2. Capture the procedure definitions (script 98, top section)
3. Scripts **01–03** — any time
4. **Window:** scripts **04–05**
5. Scripts **06–15**
6. **The DB team's default-agent routing** for production — then scripts **17–21** on top (see
   *Why this order*)
7. Script **22** — must be in place before step 9
8. Script **99**, and confirm the results
9. Deploy the CRM application **and the front end together** — every carousel action was renamed and
   no old name survives
10. Deploy the sync service, **stopped** — it shares the business and data layers that changed, so it
   must be the build that goes with step 9
11. Trigger one run manually, read `MediaCarouselSyncAudit`, then let the schedule take over
12. Script **16 part A**; read the counts; then **part B**

Steps 9–11 belong to the application and front-end teams, listed so the sequencing is visible.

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

- **Only two scripts touch existing rows.** Script 02 fills a column that was NULL. **Script 16
  part B deletes inactive listing rows and rewrites `OrderNo`** — the deleted rows are rebuilt from
  the feed on the next screen open, so nothing a user chose is lost, but there is no script to put
  them back; take a copy of the three slide tables first if production policy requires one. Script
  12b drops two tables on dev, both empty and unscripted; on staging and production they do not
  exist.
- **17–21 roll back to the DB team's versions**, which are the procedures as they stood before each
  script — captured by the DB team, or in step 2 if this set runs after their routing.
- **22 rolls back by re-running the broker half of script 06** — that is the procedure as it stood
  before 22. Only after the code that passes `@MarkBrokerWebsiteVisited` has been rolled back too,
  or the sync fails for every brokerage.
- **Stopping the service is a complete mitigation** if the sync misbehaves. The application
  tolerates the schema being ahead of it, so the schema can stay.
- Full rollback is only needed if one of the *procedure* changes turns out to be the problem, and
  it depends entirely on the definitions captured in step 2 above.
- Script 02's undo is only valid before the first sync run. Afterwards, a service-written origin
  and a backfilled one are indistinguishable.

---

## Re-running script 13 on an environment that already has it

Script 13 changed after the first staging deployment: a missing display option row now reads as the
UI shows it (agents: Auto Activate **on**; brokers: the `IdWebsite = 0` defaults row) instead of as
Auto Activate off. It is a plain `CREATE OR ALTER`, so on staging simply run it again. Production
picks the change up by running the set as written.

Effect on the first run after re-applying it: every agent without a display option row — 75 on
staging — is now opted in to auto-activation. Their first pass records a snapshot baseline and
activates nothing; from the second night they receive new listings like everyone else.

## Known issues, none blocking

**The slide tables are heaps.** No indexes, no primary key. Script 08 adds the nonclustered
indexes the sync's read paths need; the write paths — every `DeleteSlide`, every `SaveSlides`
update — still scan the table. **Deliberately left alone:** adding a clustered index to a table the
live website writes to constantly is not a change to make inside a feature deployment. The effect
on the sync is contention rather than failure, visible in `MediaCarouselSyncRuns.DurationSeconds`.
If the first run is slow, lowering `Sync.MaxDegreeOfParallelism` from 8 to 4 in the service's
`App.config` halves the pressure without touching the schema.

**"Active" is defined by this deployment, not inherited.** Script 12b defines an active user as one
with a Media Carousel — a display option row or at least one slide. That is the conservative
reading: the sync maintains carousels that exist. The broader reading — every user with a website
— would have the fallback build carousels for users who never set one up. Either may be what
product wants; changing it is one predicate in each view. The verification block in 12b reports how
many carousels the definition leaves out.

**`usp_CRM_BrokerWebsiteMediaCarousel_GetSlides` marks the trial period as visited.** It sets
`BrokerWebsite_TrialPeriod.IsBrokerWebsiteVisited = 1` as a side effect. *For the sync this is
fixed by script 22 with the matching code:* the sync's reads pass `@MarkBrokerWebsiteVisited = 0`,
so a nightly run no longer marks every brokerage as visited. *Still open:* the website marks a visit
on every broker-studio read — opening the carousel screen, and each carousel action that reads the
slides. Whether that is the right place depends on what consumes the flag (onboarding email, trial
expiry, reporting); `ISBROKERWEBSITEVISITED-CONSUMERS.sql` answers that. Script 06's closing note
describes the side effect as it stood before 22.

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

### The `_Active` tables on dev

`BrokerWebsite_Active` and `AgentWebsite_Active` exist on dev as two-column tables, created by hand,
empty, referenced only by `usp_GetActiveAgentsAndBrokers`, and populated by nothing. They were
placeholders for a driver query that had not yet been run against data. Script 12b drops them and
creates views of the same name and shape, so the procedure is unchanged and the user set can never
go stale. Nothing is lost — there was nothing in them.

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
used only by the new service; 01–08, 13–15 and 17–22 modify objects the live application uses
today; 16 modifies data. Scripts 17–22 are on the DB team's ticket for review before production.
