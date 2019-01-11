SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentTeams') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentTeams
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentTeams] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(50) = NULL
AS
BEGIN
	SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	SELECT IdTeam
		,Name
		,Description
	FROM Team
	WHERE (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND IdAccountGroup = @IdAccountGroup
		AND (
			IdTeam IN (
				SELECT IdTeam
				FROM dbo.TeamAgentAssociation
				WHERE IdAgent = @IdAgent
				)
			OR ISNULL(@IdAgent, '') = ''
			)
		AND Active = 'Y'
	ORDER BY Name
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentTeams
	TO [crm]