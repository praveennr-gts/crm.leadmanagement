SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetSlides] @IdAppUser INT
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