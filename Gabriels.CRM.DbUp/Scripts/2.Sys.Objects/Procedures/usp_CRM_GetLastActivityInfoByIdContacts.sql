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
	WITH activities AS(
		SELECT IdContact = b.IdContact
			,ActivityDescription = c.[Description]
			,Comments = a.Comments
			,a.DateCreated
			,ROW_NUMBER() OVER(PARTITION BY a.IdContact 
                                 ORDER BY DateCreated DESC) AS partitionId
		FROM dbo.LeadActivity a
		INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
		INNER JOIN dbo.ActivityType c WITH (NOLOCK) ON a.ActivityType = c.ActivityType
		WHERE b.IdContact IN (
				SELECT Value
				FROM @IdContacts
				)
	)
	SELECT *
	FROM activities
	WHERE partitionId = 1
	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLastActivityInfoByIdContacts
	TO [crm]