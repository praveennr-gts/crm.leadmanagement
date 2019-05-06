SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddRemoveListingForDailyQuickLook') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddRemoveListingForDailyQuickLook
GO

CREATE PROCEDURE [dbo].[usp_CRM_AddRemoveListingForDailyQuickLook] @IdAppUserContext INT
	,@IdListing VARCHAR(50)
	,@RemoveListing BIT = 0
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IncludeMyListingInDailyQuickLook BIT

	SELECT @IdAppUser = a.IdAppUser
		,@IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
		,@IncludeMyListingInDailyQuickLook = b.IncludeMyListingInDailyQuickLook
	FROM AppUser_Contexts a
	INNER JOIN AppUser b ON a.IdAppUser = b.IdAppUser
	WHERE IdAppUserContext = @IdAppUserContext

	IF NOT EXISTS (
			SELECT 1
			FROM DailyQuickLook_Listings
			WHERE IdListing = @IdListing
			)
	BEGIN
		IF @IncludeMyListingInDailyQuickLook = 1
			INSERT INTO DailyQuickLook_Listings (
				DateAdded
				,AddedByIdAppUser
				,IdListing
				,IsRemoved
				,IdAccountGroup
				,IdAccount
				)
			SELECT Getdate()
				,@IdAppUser
				,@IdListing
				,1
				,@IdAccountGroup
				,@IdAccount

		IF @IncludeMyListingInDailyQuickLook = 0
			INSERT INTO DailyQuickLook_Listings (
				DateAdded
				,AddedByIdAppUser
				,IdListing
				,IsRemoved
				,IdAccountGroup
				,IdAccount
				)
			SELECT Getdate()
				,@IdAppUser
				,@IdListing
				,0
				,@IdAccountGroup
				,@IdAccount
	END
	ELSE
		UPDATE DailyQuickLook_Listings
		SET IsRemoved = CASE 
				WHEN IsRemoved = 0
					THEN 1
				ELSE 0
				END
			,DateUpdated = GetDate()
			,UpdatedByIdAppUser = @IdAppUser
		WHERE IdListing = @IdListing
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AddRemoveListingForDailyQuickLook
	TO [crm]