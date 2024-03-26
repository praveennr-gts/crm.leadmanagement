SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetLastActivityInfoByIdContacts] @IdContacts [IntTVP] READONLY
AS
BEGIN
	SELECT IdContact = a.IdContact
		,ActivityDescription = d.[Description]
		,Comments = C.Comments
		,C.DateCreated
		,DATEDIFF(day, c.DateCreated, GETDATE()) AS [DaysNoAction]
		,ROW_NUMBER() OVER (
			PARTITION BY c.IdLead ORDER BY c.IdLeadActivity DESC
			) AS Row_No
	INTO #Results
	FROM Contact a WITH (NOLOCK)
	INNER JOIN lead b WITH (NOLOCK) ON a.idcontact = b.idcontact
	INNER JOIN LeadActivity c WITH (NOLOCK) ON b.IdLead = c.IdLead
	INNER JOIN dbo.ActivityType D WITH (NOLOCK) ON c.ActivityType = d.ActivityType
	WHERE a.IdContact IN (
			SELECT value
			FROM @IdContacts
			)

	SELECT IdContact
		,ActivityDescription
		,Comments
		,DateCreated
		,[DaysNoAction]
	FROM #Results
	WHERE Row_No = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLastActivityInfoByIdContacts
	TO [crm]