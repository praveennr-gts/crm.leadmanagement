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

	SELECT @IdAppUser = IdAppUser
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT 1
			FROM RemoveListingForDailyQuickLook
			WHERE IdListing = @IdListing
			)
		DELETE
		FROM RemoveListingForDailyQuickLook
		WHERE IdListing = @IdListing
	ELSE
		INSERT INTO RemoveListingForDailyQuickLook (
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
END

GRANT EXEC
	ON [dbo].usp_CRM_AddRemoveListingForDailyQuickLook
	TO [crm]