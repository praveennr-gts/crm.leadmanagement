SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption] @IdAppUser INT
	,@ActiveMedia NVARCHAR(50) = NULL
	,@Listing NVARCHAR(50) = NULL
	,@Neighborhood NVARCHAR(50) = NULL
	,@Custom NVARCHAR(50) = NULL
	,@AutoActivate BIT = 1
	,@AutoUpdateListings BIT = 1
	,@UseMediaInRandomOrder BIT = 0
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
			)
		SELECT @IdWebsite
			,ISNULL(@ActiveMedia, '')
			,ISNULL(@Listing, '')
			,ISNULL(@Neighborhood, '')
			,ISNULL(@Custom, '')
			,@AutoUpdateListings
			,@UseMediaInRandomOrder

		INSERT INTO Log_BrokerWebsiteChanges (
			IdWebsite
			,ChangeDate
			,IsChangesPublished
			)
		SELECT @IdWebsite
			,GETDATE()
			,0
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsiteMediaCarousel_Settings
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		UPDATE BrokerWebsiteMediaCarousel_Settings
		SET AutoActivate = @AutoActivate
		WHERE IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		INSERT INTO BrokerWebsiteMediaCarousel_Settings (
			IdWebsite
			,AutoActivate
			)
		SELECT @IdWebsite
			,@AutoActivate
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption
	TO [crm]