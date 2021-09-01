SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetAppUsersByIdAgents]
	@IdAgents NVarCharTVP ReadOnly
AS
BEGIN
	SELECT *,
		Email AS AgentEmail,
		IdAgent AS IdRecord,
		FirstName + ' ' + LastName AS  AgentName,
		DATEPART(YYYY, GETDATE()) AS [Year]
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