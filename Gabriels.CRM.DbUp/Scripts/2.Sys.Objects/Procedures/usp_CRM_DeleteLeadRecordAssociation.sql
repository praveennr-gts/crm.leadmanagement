SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteLeadRecordAssociation') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteLeadRecordAssociation
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteLeadRecordAssociation]
	@IdLeadRecordAssociation INT
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAppuser INT
		,@RecordType INT
		,@IdRecord VARCHAR(50)
		,@IdAgent VARCHAR(50)

	SELECT @IdAppuser = IdAppuser
		,@RecordType = RecordType
		,@IdRecord = IdAgent
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdAgent = c.IdAgent
	FROM LeadRecordAssociation a
	INNER JOIN Lead b ON a.IdLead = b.IdLead
	INNER JOIN Contact c ON b.IdContact = c.IdContact
	WHERE IdLeadRecordAssociation = @IdLeadRecordAssociation

	IF (
			@RecordType = 3
			OR @RecordType = 4
			OR @IdRecord = @IdAgent
			)
	BEGIN
		INSERT INTO dbo.Log_LeadRecordAssociationChange (
			IdLeadRecordAssociation
			,IdAppuser
			,DateLogged
			)
		SELECT @IdLeadRecordAssociation
			,@IdAppuser
			,GETDATE()
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteLeadRecordAssociation
	TO [crm]