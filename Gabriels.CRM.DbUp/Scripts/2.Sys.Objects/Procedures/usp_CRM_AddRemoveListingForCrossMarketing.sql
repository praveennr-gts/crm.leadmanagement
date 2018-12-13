SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddRemoveListingForCrossMarketing') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddRemoveListingForCrossMarketing
GO

CREATE PROCEDURE usp_CRM_AddRemoveListingForCrossMarketing @IdAppUserContext INT
	,@IdListing VARCHAR(30)
	,@IsSharedGlobally BIT = 0
	,@IdAppUsers IntTVP READONLY
	,@NotificationData VARCHAR(MAX) = NULL
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdWebsite INT
		,@ExistingIdListingCrossMarketing INT = 0
		,@NewIdListingCrossMarketing INT = 0

	DECLARE @NewIdAppUsers IntTVP

	SELECT @IdAppUser = b.IdAppUser
		,@IdWebsite = c.IdWebsite
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @ExistingIdListingCrossMarketing = IdCrossMarketingListing
	FROM CrossMarketing_Listings WITH (NOLOCK)
	WHERE IdListing = @IdListing
	
	IF(@ExistingIdListingCrossMarketing IS NOT NULL)
	BEGIN

		IF(EXISTS(SELECT 1 FROM CrossMarketing_Listings_Users WHERE IdCrossMarketingListing = @ExistingIdListingCrossMarketing))
		BEGIN
			INSERT INTO @NewIdAppUsers
			SELECT [Value] FROM @IdAppUsers
			WHERE [Value] NOT IN (SELECT @IdAppUser FROM CrossMarketing_Listings_Users WHERE IdCrossMarketingListing = @ExistingIdListingCrossMarketing)
		END

		DELETE
		FROM CrossMarketing_Listings_Users
		WHERE IdCrossMarketingListing = @ExistingIdListingCrossMarketing

		DELETE
		FROM CrossMarketing_Listings
		WHERE IdCrossMarketingListing = @ExistingIdListingCrossMarketing
	END
	
	IF(@IsSharedGlobally = 1 OR (EXISTS(SELECT 1 FROM @IdAppUsers)))
	BEGIN
		INSERT INTO CrossMarketing_Listings (
			IdWebsite
			,IdAppUser
			,IdListing
			,IsSharedGlobally
			)
		SELECT @IdWebsite
			,@IdAppUser
			,@IdListing
			,@IsSharedGlobally

		SET @NewIdListingCrossMarketing = SCOPE_IDENTITY()

		INSERT INTO CrossMarketing_Listings_Users (
			IdCrossMarketingListing
			,IdAppUser
			)
		SELECT @NewIdListingCrossMarketing
			,[Value]
		FROM @IdAppUsers
		WHERE [Value] > 0

		EXEC usp_CRM_AddCrossMarketingEmailNotification @IdAppUserContext, @IsSharedGlobally, @NewIdAppUsers, @NotificationData
	END

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddRemoveListingForCrossMarketing
	TO [crm]