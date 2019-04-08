SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLastActivityInfoByIdContacts') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLastActivityInfoByIdContacts
GO

CREATE PROCEDURE usp_CRM_GetLastActivityInfoByIdContacts @IdContacts [IntTVP] READONLY
AS
BEGIN
	SELECT IdContact = b.IdContact
		,ActivityDescription = c.[Description]
		,Comments = a.Comments
		,a.DateCreated
	FROM dbo.LeadActivity a
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	INNER JOIN dbo.ActivityType c WITH (NOLOCK) ON a.ActivityType = c.ActivityType
	WHERE a.IdLeadActivity IN (
			SELECT MAX(IdLeadActivity)
			FROM LeadActivity
			WHERE IdContact IN (
					SELECT Value
					FROM @IdContacts
					)
			GROUP BY IdContact
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLastActivityInfoByIdContacts
	TO [crm]