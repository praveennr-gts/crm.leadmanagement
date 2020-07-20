SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAppUsersByIdAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAppUsersByIdAgents
GO

CREATE PROCEDURE usp_CRM_GetAppUsersByIdAgents @IdAgents NVarCharTVP READONLY
AS
BEGIN
	SELECT a.IdAppUser
		,a.IdRecord AS IdAgent
		,a.FirstName + ' ' + a.LastName
	FROM AppUser a
	INNER JOIN @IdAgents b ON a.IdRecord = b.Value
	INNER JOIN Cache_Agent c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
		AND a.IdRecord = c.IdAgent
	WHERE a.Active = 'Y'
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUsersByIdAgents
	TO [crm]