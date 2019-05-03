SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteContact] @IdContact INT
AS
BEGIN
	--------------------------------------
	-- Deactivate Contact & Lead
	--------------------------------------
	DECLARE @IdLead INT

	SELECT @IdLead = IdLead
	FROM dbo.Lead
	WHERE IdContact = @IdContact

	UPDATE dbo.Lead
	SET IdLeadStatus = - 10
	WHERE IdLead = @IdLead

	UPDATE dbo.Contact
	SET Active = 0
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

	DELETE
	FROM ContactFamilyMembers
	WHERE IdContact = @IdContact

	DELETE
	FROM dbo.ContactSecondaryOwners
	WHERE IdContact = @IdContact

	INSERT INTO ContactChangeLogs (
			IdContact
			,Action
			,IsProcessed
			,Source
			,DateCreated
			)
		SELECT @IdContact
			,'delete'
			,0
			,'Delete Contact'
			,Getdate()
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteContact
	TO [crm]