SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SetVideoSlideSettings] @IdAppUser INT
	,@IdSlide BIGINT = NULL
	,@Title NVARCHAR(500) = NULL
	,@clickThroughLink NVARCHAR(500) = NULL
	,@ImageURL NVARCHAR(500) = NULL
	,@videoUrl NVARCHAR(500) = NULL
	,@OrderNo INT = NULL
AS
BEGIN

DECLARE @IdWebsite INT

 Select @IdWebsite = IdWebsite 
 FROM Cache_ParentAccounts a
 Inner Join vw_AppUser_AppUserContexts b
 ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
 WHERE b.IdAppUser=@IdAppUser

	--DECLARE @MaxOrderNo INT
	--	,@NewOrderNo INT

	--SET @MaxOrderNo = (
	--		SELECT MAX(OrderNo)
	--		FROM AgentWebsiteMediaCarousel_Slides
	--		WHERE IdAppuser = @IdAppUser
	--		)

	--IF ISNULL(@MaxOrderNo, '') = ''
	--BEGIN
	--	SET @MaxOrderNo = 0
	--END

	--IF (
	--		(ISNULL(@OrderNo, '') = '')
	--		OR EXISTS (
	--			SELECT TOP 1 1
	--			FROM AgentWebsiteMediaCarousel_Slides
	--			WHERE IdAppuser = @IdAppUser
	--				AND OrderNo = @OrderNo
	--			)
	--		)
	--BEGIN
	--	SET @NewOrderNo = @MaxOrderNo + 1
	--END
	--ELSE
	--BEGIN
	--	SET @NewOrderNo = @OrderNo
	--END

	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsiteMediaCarousel_Slides
			WHERE IdWebsite = @IdWebsite
				AND IdSlide = @IdSlide
				AND Active = 'Y'
			)
	BEGIN
		UPDATE BrokerWebsiteMediaCarousel_Slides
		SET [Title] = ISNULL(@Title, Title)
			,[clickThroughLink] = ISNULL(@clickThroughLink, clickThroughLink)
			,[ImageURL] = ISNULL(@ImageURL, ImageURL)
			,[videoUrl] = ISNULL(@videoUrl, videoUrl)
		--	,[OrderNo] = ISNULL(@NewOrderNo, OrderNo)
		WHERE IdWebsite = @IdWebsite
			AND IdSlide = @IdSlide
			AND Active = 'Y'

	INSERT INTO Log_BrokerWebsiteChanges(IdWebsite,ChangeDate,IsChangesPublished)
	SELECT @IdWebsite,GETDATE(),0
	END
	ELSE
	BEGIN
		INSERT INTO BrokerWebsiteMediaCarousel_Slides (
			[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,IdWebsite
			,[Active]
		--	,[OrderNo]
			)
		SELECT ''
			,ISNULL(@Title, '')
			,'custom'
			,ISNULL(@ImageURL, '')
			,ISNULL(@clickThroughLink, '')
			,ISNULL(@videoUrl, '')
			,@IdWebsite
			,'Y'
		--	,@NewOrderNo


		
	INSERT INTO Log_BrokerWebsiteChanges(IdWebsite,ChangeDate,IsChangesPublished)
	SELECT @IdWebsite,GETDATE(),0
	END

	EXEC [usp_CRM_BrokerWebsiteSorting_SlidesOrderNo] @IdWebsite = IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_SetVideoSlideSettings
	TO [crm]
