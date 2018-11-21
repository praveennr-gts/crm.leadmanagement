SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetConsultants') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetConsultants
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetConsultants] @IdWebsite INT
AS
BEGIN
	SELECT IdAppUser
		,FirstName + ' ' + LastName AS 'Name'
	FROM AppUser a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdWebsite = @IdWebsite
		AND a.RecordType = 5
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetConsultants
	TO [crm]