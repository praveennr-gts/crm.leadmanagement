/****** Object:  StoredProcedure [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetSlides]    Script Date: 25-Sep-26 16:44:56 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE OR ALTER   PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetSlides]	@IdAppUser INT
	,@Type NVARCHAR(500) = NULL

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

	UPDATE BrokerWebsite_TrialPeriod
	SET IsBrokerWebsiteVisited = 1
	WHERE IdAppUser = @IdAppUser
		AND ISNULL(IsBrokerWebsiteVisited, 0) = 0

END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetSlides]
	TO [crm]
GO