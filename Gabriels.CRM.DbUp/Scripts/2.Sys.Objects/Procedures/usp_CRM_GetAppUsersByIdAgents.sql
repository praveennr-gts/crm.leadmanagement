SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAppUsersByIdAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAppUsersByIdAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAppUsersByIdAgents]
	@IdAgents NVarCharTVP ReadOnly
AS
BEGIN
	SELECT *,
		IdAgent IdRecord,
		FirstName + ' ' + LastName AS  AgentName 
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAgent IN (
			SELECT [value]
			FROM @IdAgents
			)
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUsersByIdAgents
	TO [crm]