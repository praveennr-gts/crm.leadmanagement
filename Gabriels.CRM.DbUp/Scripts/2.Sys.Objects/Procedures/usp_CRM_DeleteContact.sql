SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_DeleteContact] @IdContact INT
	,@IdAppUserContext INT = NULL
	,@IsAdminMode BIT = 0
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50)
		,@IdAppUser INT

	SELECT @IdAgent = IdAgent
		,@IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUserContext

	IF EXISTS (
			SELECT 1
			FROM Contact_Users
			WHERE IdContact = @IdContact
				AND SharedIdAppUser = @IdAppUser
			)
		AND NOT EXISTS (
			SELECT 1
			FROM Contact
			WHERE IdContact = @IdContact
				AND IdAgent = @IdAgent
			)
		AND @IsAdminMode = 0
	BEGIN
		DELETE
		FROM Contact_Users
		WHERE IdContact = @IdContact
			AND SharedIdAppUser = @IdAppUser
	END
	ELSE IF (
			@IdAppUserContext IS NOT NULL
			OR @IsAdminMode = 1
			)
	BEGIN
		--------------------------------------
		-- Deactivate Contact & Lead
		--------------------------------------
		DECLARE @IdLead INT

		SELECT @IdLead = IdLead
		FROM dbo.Lead
		WHERE IdContact = @IdContact

		UPDATE dbo.Contact
		SET Active = 0
			,IdContactStatus = - 10
			,DateModified = GETDATE()
		WHERE IdContact = @IdContact

		UPDATE CalendarEvent
		SET IdEventStatus = - 10
		WHERE IdLead = @IdLead

		DELETE
		FROM LeadRecordAssociation
		WHERE IdLead = @IdLead

		DELETE
		FROM ContactPhones
		WHERE IdContact = @IdContact

		DELETE
		FROM ContactEmails
		WHERE IdContact = @IdContact

		DELETE
		FROM ContactAddresses
		WHERE IdContact = @IdContact

		DELETE
		FROM ContactFamilyMembers
		WHERE IdContact = @IdContact

		IF EXISTS (
				SELECT 1
				FROM ContactFamilyMembers
				WHERE IdContactConverted = @IdContact
				)
			UPDATE ContactFamilyMembers
			SET IdContactConverted = NULL
			WHERE IdContactConverted = @IdContact

		DELETE
		FROM dbo.ContactSecondaryOwners
		WHERE IdContact = @IdContact

		DELETE
		FROM dbo.Contact_Users
		WHERE IdContact = @IdContact

		DELETE
		FROM dbo.SellerPreference
		WHERE IdContact = @IdContact

		DELETE
		FROM dbo.SellerListingPreference
		WHERE IdContact = @IdContact

		DELETE
		FROM dbo.RenterPreference
		WHERE IdContact = @IdContact

		DELETE
		FROM dbo.RenterListingPreference
		WHERE IdContact = @IdContact

		DELETE
		FROM dbo.LandlordPreference
		WHERE IdContact = @IdContact

		DELETE
		FROM dbo.LandlordListingPreference
		WHERE IdContact = @IdContact

	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteContact
	TO [crm]