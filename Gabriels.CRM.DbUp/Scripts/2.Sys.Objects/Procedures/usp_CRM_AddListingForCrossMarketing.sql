SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddListingForCrossMarketing') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddListingForCrossMarketing
GO

CREATE PROCEDURE usp_CRM_AddListingForCrossMarketing @IdAppUserContext INT
	,@IdListing VARCHAR(30)
	,@IsSharedGlobally BIT = 0
	,@IdAppUsers IntTVP READONLY
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdWebsite INT
		,@ExistingIdListingCrossMarketing INT = 0
		,@NewIdListingCrossMarketing INT = 0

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

	DELETE
	FROM CrossMarketing_Listings
	WHERE IdCrossMarketingListing = @ExistingIdListingCrossMarketing

	DELETE
	FROM CrossMarketing_Listings_Users
	WHERE IdCrossMarketingListing = @ExistingIdListingCrossMarketing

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
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddListingForCrossMarketing
	TO [crm]