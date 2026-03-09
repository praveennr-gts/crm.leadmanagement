SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_DeleteSlide] @IdAppUser INT
	,@IdSlide BIGINT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	DELETE
	FROM BrokerWebsiteMediaCarousel_Slides
	WHERE IdWebsite = @IdWebsite
		AND IdSlide = @IdSlide

	EXEC [usp_CRM_BrokerWebsiteSorting_SlidesOrderNo] @IdWebsite = @IdWebsite

	INSERT INTO Log_BrokerWebsiteChanges (
		IdWebsite
		,ChangeDate
		,IsChangesPublished
		)
	SELECT @IdWebsite
		,GETDATE()
		,0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_DeleteSlide
	TO [crm]