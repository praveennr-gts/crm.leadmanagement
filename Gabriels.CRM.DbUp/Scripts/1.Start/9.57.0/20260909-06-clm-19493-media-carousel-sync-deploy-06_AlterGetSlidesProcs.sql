-- =====================================================================
-- 06 - GetSlides returns Location and SlideOrigin
--
-- SlideOrigin: the sync reads it to decide which slides are brokerage-sourced.
--
-- Location: only missing from the AGENT procedure. SlideInfo has the property,
-- so it currently hydrates as NULL, and any read-modify-write through SaveSlides
-- then writes it back as ''. ReorderSlidesAsync does exactly that, so reordering
-- a carousel containing video or location slides already blanks their Location
-- today. Worth checking whether live data has lost values:
--
--     SELECT COUNT(*) FROM AgentWebsiteMediaCarousel_Slides
--     WHERE [Type] IN ('video','location') AND ISNULL([Location],'') = '';
--
-- The broker procedure already returned Location; it only needs SlideOrigin.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetSlides] @IdAppUser INT
	,@Type NVARCHAR(500) = NULL
AS
BEGIN
	IF ISNULL(@Type, '') = ''
	BEGIN
		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
		FROM [AgentWebsiteMediaCarousel_Slides]
		WHERE IdAppuser = @IdAppUser
		ORDER BY [OrderNo]
	END
	ELSE
	BEGIN
		SELECT [IdSlide]
			,[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
			,[Location]
			,[SlideOrigin]
		FROM [AgentWebsiteMediaCarousel_Slides]
		WHERE IdAppuser = @IdAppUser
			AND [Type] = ISNULL(@Type, [Type])
		ORDER BY [OrderNo]
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteMediaCarousel_GetSlides]
	TO [crm]
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetSlides] @IdAppUser INT
	,@Type NVARCHAR(500) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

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

	UPDATE BrokerWebsite_TrialPeriod
	SET IsBrokerWebsiteVisited = 1
	WHERE IdAppUser = @IdAppUser
		AND ISNULL(IsBrokerWebsiteVisited, 0) = 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_GetSlides
	TO [crm]
GO

-- ⚠️ Note for whoever owns the broker UI: this procedure has a side effect - it
--    marks the trial period as visited. The sync calls GetSlides several times per
--    broker per night, so from now on every broker carousel counts as "visited"
--    whether or not a human ever opened it. If that flag drives anything
--    (onboarding e-mails, trial reporting), it needs moving to a UI-only path.
GO
