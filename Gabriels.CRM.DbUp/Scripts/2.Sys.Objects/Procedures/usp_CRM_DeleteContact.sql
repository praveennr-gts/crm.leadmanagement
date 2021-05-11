SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_DeleteContact] @IdContact INT
	,@IdAppUserContext INT = NULL
	,@IsAdminMode BIT = 0
	,@markAsSpam BIT = 0
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50)
		,@IdAppUser INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdCampaign INT
		,@Email VARCHAR(100)

	SELECT @IdAgent = IdAgent
		,@IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@Email = CE.Email
	FROM dbo.Contact C
	INNER JOIN ContactEmails CE ON C.IdContact = CE.IdContact
	WHERE C.IdContact = @IdContact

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

	IF @markAsSpam = 1
		AND NOT EXISTS (
			SELECT 1
			FROM dbo.SpamEmails
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND Email = @Email
			)
	BEGIN
		INSERT INTO dbo.SpamEmails (
			IdAccountGroup
			,IdAccount
			,Email
			,DATETIME
			,IdSpamRule
			,Comments
			)
		SELECT IdAccountGroup
			,IdAccount
			,@Email
			,GETDATE()
			,0
			,'Manual Mark as Spam'
		FROM dbo.Contact
		WHERE IdContact = @IdContact

		--------------------------------------
		-- Deactivate Campaigns & Events
		--------------------------------------
		SELECT IdCampaign
		INTO #ActiveCampaigns
		FROM dbo.Campaign
		WHERE IdLead = @IdLead
			AND Active = 'Y'

		SELECT @IdCampaign = MIN(IdCampaign)
		FROM #ActiveCampaigns

		WHILE @IdCampaign IS NOT NULL
		BEGIN
			EXEC usp_CRM_UpdateCampaign @IdCampaign = @IdCampaign
				,@Active = 'N'

			SELECT @IdCampaign = MIN(IdCampaign)
			FROM #ActiveCampaigns
			WHERE IdCampaign > @IdCampaign
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteContact
	TO [crm]