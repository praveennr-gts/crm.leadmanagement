-- =====================================================================
-- 22 - GetSlides: the nightly sync no longer marks a brokerage's trial as visited
--
-- usp_CRM_BrokerWebsiteMediaCarousel_GetSlides ends by setting
-- BrokerWebsite_TrialPeriod.IsBrokerWebsiteVisited = 1 for the calling user. The
-- nightly sync reads every brokerage's slides several times per run, so its first
-- run would mark every brokerage it processes as visited, whether or not anyone
-- ever opened the website - and from then on the real value cannot be recovered.
--
-- New parameter @MarkBrokerWebsiteVisited BIT = 1. The UPDATE runs only when it is
-- 1. The default keeps every existing caller exactly as it is - the website, and
-- production's current application. Only the sync's reads pass 0.
--
-- Where the WEBSITE should mark a visit is a separate question and is not changed
-- here: every broker-studio read still does, as today.
--
-- ORDER: before the application build that passes the parameter. That build sends
-- @MarkBrokerWebsiteVisited on every sync read of a brokerage carousel; a procedure
-- without the parameter rejects the call ("too many arguments specified") and the
-- sync fails for every brokerage. This script on its own changes nothing.
--
-- Everything else is the procedure as deployed on staging on 25 Sep - script 06's
-- text.
--
-- No downtime. Safe to re-run.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE OR ALTER   PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetSlides]	@IdAppUser INT
	,@Type NVARCHAR(500) = NULL
	,@MarkBrokerWebsiteVisited BIT = 1

AS

BEGIN

	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A
	INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	IF ISNULL(@Type, '') = ''

	BEGIN

		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[ClickThroughLink]
			,[videoUrl]
			,[IdWebsite]
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
		FROM [BrokerWebsiteMediaCarousel_Slides]
		WHERE IdWebsite = @IdWebsite
		ORDER BY [OrderNo]

	END

	ELSE

	BEGIN

		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[ClickThroughLink]
			,[videoUrl]
			,[IdWebsite]
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
		FROM [BrokerWebsiteMediaCarousel_Slides]
		WHERE IdWebsite = @IdWebsite
			AND [Type] = ISNULL(@Type, [Type])

		ORDER BY [OrderNo]

	END

	-- 22: only a caller that is a person opening the website marks the trial as visited.
	-- The nightly sync passes 0; every other caller keeps the default.
	IF @MarkBrokerWebsiteVisited = 1
	BEGIN
		UPDATE BrokerWebsite_TrialPeriod
		SET IsBrokerWebsiteVisited = 1
		WHERE IdAppUser = @IdAppUser
			AND ISNULL(IsBrokerWebsiteVisited, 0) = 0
	END

END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetSlides]
	TO [crm]
GO


-- Verify on a test brokerage - step 2 writes the flag, exactly as the website does, so
-- set it back to 0 afterwards if the brokerage matters:
--
--   SELECT IdAppUser, IsBrokerWebsiteVisited
--   FROM BrokerWebsite_TrialPeriod
--   WHERE ISNULL(IsBrokerWebsiteVisited, 0) = 0;          -- pick one @IdAppUser
--
--   1. EXEC usp_CRM_BrokerWebsiteMediaCarousel_GetSlides @IdAppUser = <id>, @MarkBrokerWebsiteVisited = 0
--      -> slides returned, IsBrokerWebsiteVisited still 0 (the sync's read)
--   2. EXEC usp_CRM_BrokerWebsiteMediaCarousel_GetSlides @IdAppUser = <id>
--      -> slides returned, IsBrokerWebsiteVisited now 1 (the website's read, unchanged)
