-- =====================================================================
-- ListingSource on the Media Carousel display option
--
-- Records which set of listings a carousel is built from. Three consumers:
--   * the Media Carousel UI, to show and switch the source;
--   * the nightly sync, which skips agents set to BrokerListings;
--   * support, answering "why is this agent showing the brokerage's properties".
--
-- It lives on the DisplayOption tables rather than getting a table of its own:
-- it is carousel configuration, it belongs beside AutoActivate and
-- UseMediaInRandomOrder, and the sync already reads that row.
--
-- Run after the main deployment scripts (01-10). Safe to re-run.
-- =====================================================================


-- ---------------------------------------------------------------------
-- 1. Column
-- ---------------------------------------------------------------------

IF COL_LENGTH('AgentWebsiteMediaCarousel_DisplayOption', 'ListingSource') IS NULL
BEGIN
	ALTER TABLE AgentWebsiteMediaCarousel_DisplayOption
		ADD ListingSource VARCHAR(20) NOT NULL
			CONSTRAINT DF_AWMCDO_ListingSource DEFAULT ('AgentListings');
	PRINT 'Added ListingSource to AgentWebsiteMediaCarousel_DisplayOption.';
END
GO

IF COL_LENGTH('BrokerWebsiteMediaCarousel_DisplayOption', 'ListingSource') IS NULL
BEGIN
	ALTER TABLE BrokerWebsiteMediaCarousel_DisplayOption
		ADD ListingSource VARCHAR(20) NOT NULL
			CONSTRAINT DF_BWMCDO_ListingSource DEFAULT ('AgentListings');
	PRINT 'Added ListingSource to BrokerWebsiteMediaCarousel_DisplayOption.';
END
GO

-- The default covers existing rows, so no backfill is needed. Every carousel that
-- exists today was built from its owner's own listings - there was no other option.
--
-- ? A broker's own carousel is arguably always "AgentListings" in the sense that it
--   shows the listings belonging to that user. The column means the same thing on
--   both sides: the user's own listings versus the brokerage's. Worth agreeing the
--   wording with the front end before it appears in a UI label.


-- ---------------------------------------------------------------------
-- 2. GetDisplayOption - agent
--
-- Full definition; the only change is the extra column in the select list.
-- ---------------------------------------------------------------------

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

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
-- 3. The other three procedures
--
-- Their current definitions were not available, so these are the edits rather
-- than full scripts. Apply the same one-column change to each.
--
--   usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption
--       add to the select list:
--           ,ListingSource
--
--   usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption
--   usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption
--       add the parameter:
--           ,@ListingSource VARCHAR(20) = NULL
--       and to the UPDATE (or the MERGE / INSERT, whichever they use):
--           ,ListingSource = ISNULL(@ListingSource, ListingSource)
--
-- ! ISNULL rather than a plain assignment on the Set procedures. Any caller that
--   still sends the old parameter list would otherwise blank the column, and one
--   of those callers would quietly repoint a carousel at the wrong feed.
-- ---------------------------------------------------------------------


-- ---------------------------------------------------------------------
-- 4. usp_GetActiveAgentsAndBrokers - use the real column
--
-- Deployment script 10 hard-codes the literal, because there was nothing to read:
--
--     CAST('AgentListings' AS VARCHAR(20)) AS ListingSource
--
-- Replace it in BOTH branches with the column from the display option join:
--
--     ISNULL(d.ListingSource, 'AgentListings') AS ListingSource
--
-- ! This is the moment the sync starts skipping agents set to BrokerListings.
--   Until now every agent was processed against their own feed. Worth checking how
--   many that will be before the next run:
--
--     SELECT ListingSource, COUNT(*) AS Carousels
--     FROM AgentWebsiteMediaCarousel_DisplayOption
--     GROUP BY ListingSource;
-- ---------------------------------------------------------------------


-- ---------------------------------------------------------------------
-- 5. Verification
-- ---------------------------------------------------------------------

SELECT t.name AS TableName, c.name AS ColumnName, TYPE_NAME(c.user_type_id) AS DataType,
	c.is_nullable, dc.definition AS DefaultConstraint
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
LEFT JOIN sys.default_constraints dc ON dc.parent_object_id = c.object_id
	AND dc.parent_column_id = c.column_id
WHERE c.name = 'ListingSource'
	AND t.name IN ('AgentWebsiteMediaCarousel_DisplayOption', 'BrokerWebsiteMediaCarousel_DisplayOption');
GO
