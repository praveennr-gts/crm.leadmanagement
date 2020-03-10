SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_BulkUpdateContacts_Agent') IS NOT NULL
	DROP PROCEDURE usp_CRM_BulkUpdateContacts_Agent
GO

CREATE PROCEDURE usp_CRM_BulkUpdateContacts_Agent @IdContacts IntTVP READONLY
	,@IdAppUser INT
	,@IdAgent VARCHAR(30)
AS
BEGIN
	DECLARE @ActivityType INT

	SELECT @ActivityType = ActivityType
	FROM ActivityType
	WHERE Description = 'Lead Assigned'

	UPDATE a
	SET a.IdAgent = @IdAgent
	FROM Contact a
	INNER JOIN @IdContacts b ON a.IdContact = b.Value

	INSERT INTO LeadActivity (
		IdLead
		,ActivityType
		,IdAgent
		,DateCreated
		,Comments
		,IdContact
		,IdAppUser
		)
	SELECT a.IdLead
		,@ActivityType
		,@IdAgent
		,Getdate()
		,'Bulk Update Contact Agent'
		,a.IdContact
		,@IdAppUser
	FROM Lead a
	INNER JOIN @IdContacts b ON a.IdContact = b.Value

	INSERT INTO ContactChangeLogs (
		IdContact
		,Action
		,IsProcessed
		,Source
		,DateCreated
		)
	SELECT Value
		,'update'
		,0
		,'usp_CRM_BulkUpdateContacts_Agent'
		,getdate()
	FROM @IdContacts
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_BulkUpdateContacts_Agent
	TO [crm]
