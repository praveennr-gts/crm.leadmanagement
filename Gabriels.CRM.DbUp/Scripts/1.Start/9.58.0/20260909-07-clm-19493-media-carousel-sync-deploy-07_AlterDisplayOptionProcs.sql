-- =====================================================================
-- 07 - Display option procedures carry ListingSource
--
-- Four procedures read or write the display option row. All four need the new
-- column; only one of them could be scripted in full here, because the other
-- three definitions were not available when this was written.
--
-- ! SCRIPT THE OTHER THREE FROM THE LIVE DEFINITIONS BEFORE RUNNING.
--   The edits are one line each and are spelled out below.
--
-- No downtime. Safe to re-run.
-- =====================================================================

-- ---------------------------------------------------------------------
-- Run these first: they print the three definitions that have to be edited.
-- Copy each into a new window, apply the change described below, and run it.
-- ---------------------------------------------------------------------

EXEC sp_helptext 'usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption';
EXEC sp_helptext 'usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption';
EXEC sp_helptext 'usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption';
GO

-- ! Do not write these three from a template. The broker procedures in this family
--   carry side effects the agent ones do not - usp_CRM_BrokerWebsiteMediaCarousel_GetSlides
--   updates BrokerWebsite_TrialPeriod, for instance - so a plausible-looking rewrite
--   can silently drop behaviour. Edit the live definition, nothing else.


SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- ---------------------------------------------------------------------
-- 7a. Agent GetDisplayOption - full definition, one column added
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
--     usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption
--
-- Add to the select list:
--
--         ,ListingSource
--
-- ---------------------------------------------------------------------


-- ---------------------------------------------------------------------
-- 7c. Both SetDisplayOption procedures
--
--     usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption
--     usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption
--
-- Add the parameter, defaulted so existing callers keep working:
--
--         ,@ListingSource VARCHAR(20) = NULL
--
-- And in the UPDATE (or MERGE / INSERT, whichever the procedure uses):
--
--         ,ListingSource = ISNULL(@ListingSource, ListingSource)
--
-- ! ISNULL rather than a straight assignment. Any caller still sending the old
--   parameter list would otherwise blank the column - and a blank there quietly
--   repoints a carousel at the other feed, which site visitors would see.
-- ---------------------------------------------------------------------


-- ---------------------------------------------------------------------
-- Verify: all four procedures should reference the column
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
