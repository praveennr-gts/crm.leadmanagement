SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetLeadRoutingConfiguration] 
	@IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	DECLARE @TeamRoutingMode BIT = 0
		,@RoutingAgentList VARCHAR(MAX)
		,@TeamName VARCHAR(MAX)

	IF EXISTS (
			SELECT 1
			FROM Configuration_LeadRouting
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR IdAccount = 0
					)
				AND RoutingMode = 1
			)
	BEGIN
		SET @TeamRoutingMode = 1
		SET @RoutingAgentList = (
				SELECT RoutingAgentList
				FROM Configuration_LeadRouting
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
					AND RoutingMode = 1
				)

		SELECT [Value] AS RoutingAgent
		INTO #RoutingAgentList
		FROM dbo.fn_Split(@RoutingAgentList, ',')

		SELECT 1 AS Id
			,b.RoutingAgent + ':' + REPLACE(a.[Name],',','^') AS TeamAgentList
		INTO #TeamAgentList
		FROM Team a
		INNER JOIN #RoutingAgentList b ON a.IdTeam = b.RoutingAgent

		SET @TeamName = (
				SELECT STUFF((
							SELECT ', ' + CAST(TeamAgentList AS VARCHAR(Max)) [text()]
							FROM #TeamAgentList
							WHERE ID = t.ID
							FOR XML PATH('')
								,TYPE
							).value('.', 'NVARCHAR(MAX)'), 1, 2, ' ') AgentRoutingList
				FROM #TeamAgentList t
				GROUP BY ID
				)
	END

	IF (@TeamRoutingMode = 1)
	BEGIN
		SELECT Active = a.Active
			,RoutingMode = a.RoutingMode
			,RoutingAgentList = LTRIM(RTRIM(@TeamName))
			,RoutingModeName = b.Name
		FROM dbo.Configuration_LeadRouting a
		INNER JOIN dbo.LeadRoutingType b ON a.RoutingMode = b.RoutingMode
		WHERE a.IdAccount = @IdAccount
			AND a.IdAccountGroup = @IdAccountGroup
	END
	ELSE
	BEGIN
		SELECT Active = a.Active
			,RoutingMode = a.RoutingMode
			,RoutingAgentList = a.RoutingAgentList
			,RoutingModeName = b.Name
		FROM dbo.Configuration_LeadRouting a
		INNER JOIN dbo.LeadRoutingType b ON a.RoutingMode = b.RoutingMode
		WHERE a.IdAccount = @IdAccount
			AND a.IdAccountGroup = @IdAccountGroup
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadRoutingConfiguration
	TO [crm]