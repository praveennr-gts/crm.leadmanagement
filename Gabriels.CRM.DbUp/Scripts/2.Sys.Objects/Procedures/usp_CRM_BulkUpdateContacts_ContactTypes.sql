SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_BulkUpdateContacts_ContactTypes') IS NOT NULL
	DROP PROCEDURE usp_CRM_BulkUpdateContacts_ContactTypes
GO

CREATE PROCEDURE [dbo].[usp_CRM_BulkUpdateContacts_ContactTypes] @IdContacts IntTVP ReadOnly
	,@IdAppUser INT
	,@ContactTypes ContactTypeTVP ReadOnly
AS
BEGIN
	DECLARE @ActivityType INT

	SELECT @ActivityType = ActivityType
	FROM ActivityType
	WHERE Description = 'Lead Updated'

	SELECT a.Value AS IdContact
		,b.IdContactType
	INTO #ContactTypes
	FROM @IdContacts a
	CROSS JOIN @ContactTypes b

	INSERT INTO ContactTypes (
		IdContact
		,IdContactType
		)
	SELECT a.IdContact
		,a.IdContactType
	FROM #ContactTypes a
	LEFT JOIN ContactTypes b ON a.IdContact = b.IdContact
		AND a.IdContactType = b.IdContactType
	WHERE b.IdContact IS NULL

	INSERT INTO lead (
		IdWebsite
		,Idcontact
		,Iduser
		,IdleadStatus
		,Idleadtype
		,DateLastActive
		,LeadFlag
		,Referral
		,DateAssigned
		)
	SELECT DISTINCT 0
		,a.Idcontact
		,0
		,NULL
		,40
		,GETDATE()
		,NULL
		,NULL
		,GETDATE()
	FROM #ContactTypes a
	INNER JOIN ContactTypes CT
	ON a.IdContact = CT.Idcontact
	INNER JOIN Contact_ContactTypes CCT
	ON CT.IdContactType = CCT.IdContactType
	LEFT JOIN Lead b
	ON a.Idcontact = b.IdContact
	WHERE b.Idlead IS NULL
	AND ISNULL(CCT.leadtype,'') <> ''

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
		,'Bulk Update Contact Type'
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
		,'usp_CRM_BulkUpdateContacts_ContactTypes'
		,getdate()
	FROM @IdContacts
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BulkUpdateContacts_ContactTypes
	TO [crm]