SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BulkUpdateContacts_ContactStatus] @IdContacts IntTVP ReadOnly
	,@IdAppUser INT
	,@IdContactStatus INT
AS
BEGIN
	DECLARE @ActivityDate DATETIME = GETDATE()  
   ,@ActivityType INT  

	SELECT @ActivityType = ActivityType
	FROM ActivityType
	WHERE Description = 'Status Changed'

	UPDATE a
	SET a.IdContactStatus = @IdContactStatus,
	DateModified = Getdate()
	FROM Contact a
	INNER JOIN @IdContacts b ON a.IdContact = b.Value

	UPDATE a  
    SET a.DateLastActive = @ActivityDate  
    FROM Lead a  
    INNER JOIN @IdContacts b ON a.IdContact = b.Value  

	INSERT INTO LeadActivity (
		IdLead
		,ActivityType
		,DateCreated
		,Comments
		,IdContact
		,IdAppUser
		)
	SELECT a.IdLead
		,@ActivityType
		,Getdate()
		,'Bulk Update Contact Status'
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
		,'usp_CRM_BulkUpdateContacts_ContactStatus'
		,Getdate()
	FROM @IdContacts

	SELECT @ActivityDate
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_BulkUpdateContacts_ContactStatus
	TO [crm]