-- =====================================================================
-- 07 - Display option procedures carry ListingSource
--
-- All four procedures that read or write the display option row, complete. The
-- bodies are the current ones; the only changes are:
--
--   Get procedures  - ListingSource added to the select list
--   Set procedures  - @ListingSource parameter, added to both the UPDATE and the
--                     INSERT branch of the upsert
--
-- No manual work. No downtime. Safe to re-run.
--
-- ! ListingSource uses ISNULL(@ListingSource, ListingSource) in the UPDATE branch,
--   which the other parameters do not do. That is deliberate: the others default to
--   a literal, so a caller that omits @AutoActivate silently sets it to 1. Applying
--   that pattern to ListingSource would let an existing caller repoint a carousel at
--   the other listings feed, which site visitors would see. Omitting the parameter
--   now leaves the stored value alone.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- ---------------------------------------------------------------------
-- 7a. Agent GetDisplayOption
-- ---------------------------------------------------------------------

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption] @IdAppUser INT
AS
BEGIN
	SELECT ActiveMedia
		,Listing
		,Neighborhood
		,[Custom]
		,AutoActivate
		,AutoUpdateListings
		,UseMediaInRandomOrder
		,ListingSource
	FROM [AgentWebsiteMediaCarousel_DisplayOption]
	WHERE IdAppuser = @IdAppUser
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption]
	TO [crm]
GO


-- ---------------------------------------------------------------------
-- 7b. Broker GetDisplayOption
--
-- Note the fallback: a brokerage with no row of its own is served the row at
-- IdWebsite = 0, which holds the system defaults. Both branches need the column.
-- ---------------------------------------------------------------------

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption] @IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM [BrokerWebsiteMediaCarousel_DisplayOption]
			WHERE IdWebsite = @IdWebsite
			)
		SELECT ActiveMedia
			,Listing
			,Neighborhood
			,[Custom]
			,AutoActivate
			,AutoUpdateListings
			,UseMediaInRandomOrder
			,ListingSource
		FROM [BrokerWebsiteMediaCarousel_DisplayOption]
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT ActiveMedia
			,Listing
			,Neighborhood
			,[Custom]
			,AutoActivate
			,AutoUpdateListings
			,UseMediaInRandomOrder
			,ListingSource
		FROM [BrokerWebsiteMediaCarousel_DisplayOption]
		WHERE IdWebsite = 0
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption]
	TO [crm]
GO


-- ---------------------------------------------------------------------
-- 7c. Agent SetDisplayOption
-- ---------------------------------------------------------------------

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption] @IdAppUser INT
	,@ActiveMedia NVARCHAR(50) = NULL
	,@Listing NVARCHAR(50) = NULL
	,@Neighborhood NVARCHAR(50) = NULL
	,@Custom NVARCHAR(50) = NULL
	,@AutoActivate BIT = 1
	,@AutoUpdateListings BIT = 1
	,@UseMediaInRandomOrder BIT = 0
	,@ListingSource VARCHAR(20) = NULL
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM AgentWebsiteMediaCarousel_DisplayOption
			WHERE IdAppuser = @IdAppUser
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_DisplayOption
		SET ActiveMedia = ISNULL(@ActiveMedia, '')
			,Listing = ISNULL(@Listing, '')
			,Neighborhood = ISNULL(@Neighborhood, '')
			,[Custom] = ISNULL(@Custom, '')
			,AutoActivate = @AutoActivate
			,AutoUpdateListings = @AutoUpdateListings
			,UseMediaInRandomOrder = @UseMediaInRandomOrder
			,ListingSource = ISNULL(@ListingSource, ListingSource)
		WHERE IdAppuser = @IdAppUser

		INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
	ELSE
	BEGIN
		INSERT INTO AgentWebsiteMediaCarousel_DisplayOption (
			IdAppuser
			,ActiveMedia
			,Listing
			,Neighborhood
			,[Custom]
			,AutoActivate
			,AutoUpdateListings
			,UseMediaInRandomOrder
			,ListingSource
			)
		SELECT @IdAppUser
			,ISNULL(@ActiveMedia, '')
			,ISNULL(@Listing, '')
			,ISNULL(@Neighborhood, '')
			,ISNULL(@Custom, '')
			,@AutoActivate
			,@AutoUpdateListings
			,@UseMediaInRandomOrder
			,ISNULL(@ListingSource, 'AgentListings')

			INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption]
	TO [crm]
GO


-- ---------------------------------------------------------------------
-- 7d. Broker SetDisplayOption
-- ---------------------------------------------------------------------

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption] @IdAppUser INT
	,@ActiveMedia NVARCHAR(50) = NULL
	,@Listing NVARCHAR(50) = NULL
	,@Neighborhood NVARCHAR(50) = NULL
	,@Custom NVARCHAR(50) = NULL
	,@AutoActivate BIT = 1
	,@AutoUpdateListings BIT = 1
	,@UseMediaInRandomOrder BIT = 0
	,@ListingSource VARCHAR(20) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsiteMediaCarousel_DisplayOption
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		UPDATE BrokerWebsiteMediaCarousel_DisplayOption
		SET ActiveMedia = ISNULL(@ActiveMedia, '')
			,Listing = ISNULL(@Listing, '')
			,Neighborhood = ISNULL(@Neighborhood, '')
			,[Custom] = ISNULL(@Custom, '')
			,AutoUpdateListings = @AutoUpdateListings
			,UseMediaInRandomOrder = @UseMediaInRandomOrder
			,AutoActivate = @AutoActivate
			,ListingSource = ISNULL(@ListingSource, ListingSource)
		WHERE IdWebsite = @IdWebsite

		INSERT INTO Log_BrokerWebsiteChanges (
			IdWebsite
			,ChangeDate
			,IsChangesPublished
			)
		SELECT @IdWebsite
			,GETDATE()
			,0
	END
	ELSE
	BEGIN
		INSERT INTO BrokerWebsiteMediaCarousel_DisplayOption (
			IdWebsite
			,ActiveMedia
			,Listing
			,Neighborhood
			,[Custom]
			,AutoUpdateListings
			,UseMediaInRandomOrder
			,AutoActivate
			,ListingSource
			)
		SELECT @IdWebsite
			,ISNULL(@ActiveMedia, '')
			,ISNULL(@Listing, '')
			,ISNULL(@Neighborhood, '')
			,ISNULL(@Custom, '')
			,@AutoUpdateListings
			,@UseMediaInRandomOrder
			,@AutoActivate
			,ISNULL(@ListingSource, 'AgentListings')

		INSERT INTO Log_BrokerWebsiteChanges (
			IdWebsite
			,ChangeDate
			,IsChangesPublished
			)
		SELECT @IdWebsite
			,GETDATE()
			,0
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption]
	TO [crm]
GO


-- ---------------------------------------------------------------------
-- Verify: all four should read 'yes'
-- ---------------------------------------------------------------------

SELECT p.name AS ProcedureName,
	CASE WHEN m.definition LIKE '%ListingSource%' THEN 'yes' ELSE 'NO - not updated' END AS CarriesListingSource
FROM sys.procedures p
INNER JOIN sys.sql_modules m ON m.object_id = p.object_id
WHERE p.name IN (
		'usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption',
		'usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption',
		'usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption',
		'usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption')
ORDER BY p.name;
GO


-- =====================================================================
-- ? RAISED BY THIS SCRIPT, NOT FIXED BY IT
--
-- The broker Get procedure falls back to the row at IdWebsite = 0 when a brokerage
-- has no display option row of its own. usp_GetActiveAgentsAndBrokers (script 13)
-- does not - it LEFT JOINs on IdWebsite and treats a missing row as
-- AutoActivate = 0, UseMediaInRandomOrder = 0, ListingSource = 'AgentListings'.
--
-- So for a brokerage with no row, the UI shows whatever row 0 holds while the sync
-- behaves as though everything were off. Nothing breaks - 0 is the safe direction,
-- and the sync simply does not auto-activate for them. But a broker could see
-- "Auto Activate: on" in the carousel settings and get no auto-activation, with
-- nothing anywhere explaining why.
--
-- What row 0 says, and how many brokerages this affects:
--
--     SELECT ActiveMedia, Listing, Neighborhood, [Custom],
--         AutoActivate, AutoUpdateListings, UseMediaInRandomOrder, ListingSource
--     FROM BrokerWebsiteMediaCarousel_DisplayOption
--     WHERE IdWebsite = 0;
--
--     SELECT COUNT(*) AS BrokeragesWithNoDisplayOptionRow
--     FROM BrokerWebsite_Active bwa
--     WHERE NOT EXISTS (
--         SELECT 1 FROM BrokerWebsiteMediaCarousel_DisplayOption d
--         WHERE d.IdWebsite = bwa.IdWebsite);
--
-- If row 0 has AutoActivate = 1 and that count is non-trivial, script 13 should
-- mirror the fallback so the two agree:
--
--     LEFT JOIN BrokerWebsiteMediaCarousel_DisplayOption dd ON dd.IdWebsite = 0
--     ...
--     ,ISNULL(d.AutoActivate, ISNULL(dd.AutoActivate, 0)) AS AutoActivateEnabled
--
-- Left out deliberately: switching auto-activation on for brokerages that never
-- configured it is a product decision, not a deployment fix.
-- =====================================================================
