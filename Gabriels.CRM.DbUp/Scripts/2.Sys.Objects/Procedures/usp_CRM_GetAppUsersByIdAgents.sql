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
	SELECT *,IdRecord AS IdAgent,FirstName + ' ' + LastName AS  AgentName FROM dbo.AppUser
	WHERE IdRecord IN (
			SELECT [value]
			FROM @IdAgents
			)
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUsersByIdAgents
	TO [crm]