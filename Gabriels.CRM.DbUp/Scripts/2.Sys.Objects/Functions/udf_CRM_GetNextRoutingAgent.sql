SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[udf_CRM_GetNextRoutingAgent] (
	@IdAccountGroup INT
	,@IdAccount INT
	,@ProcessingAgentList VARCHAR(4000)
	,@NotifiedAgentList VARCHAR(4000)
	,@RoutingMode INT = 0 --Default 0 "Round Robin"
	,@NoOfRoutes INT = 0
	)
RETURNS VARCHAR(50)
AS
BEGIN
	----------------------------------------------------------------------------
	-- Temporary Variables & Table
	----------------------------------------------------------------------------
	DECLARE @MinOrderNo INT
		,@Result VARCHAR(50)
		,@ConfigProcessingAgentList NVARCHAR(MAX)
	DECLARE @RoutingAgents AS TABLE (
		OrderNo INT
		,IdAgent VARCHAR(50)
		)
	DECLARE @InactiveAgents AS TABLE (IdAgent VARCHAR(50))

	----------------------------------------------------------------------------
	-- Get Inactive Agents
	----------------------------------------------------------------------------
	--Round Robin or Round Robin Floor Duty (Agent)
	IF @RoutingMode IN (
			0
			,2
			)
	BEGIN
		INSERT INTO @InactiveAgents (IdAgent)
		SELECT IdAgent
		FROM dbo.[vw_AppUser_AppUserContexts]
		WHERE IdAccountGroup = @IdAccountGroup
			AND [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount) = @IdAccount
			AND LeadRoutingEnabled = 'N'
	END
			--Pool Round Robin (Agent Team)
	ELSE IF @RoutingMode = 1
	BEGIN
		INSERT INTO @InactiveAgents (IdAgent)
		SELECT IdTeam
		FROM dbo.Team a
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
			AND (
				Active = 'N' --Inactive Team
				OR NOT EXISTS (
					SELECT *
					FROM dbo.TeamAgentAssociation x
					LEFT JOIN dbo.[vw_AppUser_AppUserContexts] y ON x.IdAgent = y.IdAgent
					WHERE x.IdTeam = a.IdTeam
						AND ISNULL(y.LeadRoutingEnabled, 'Y') = 'Y'
					)
				) --No Lead Routing Agents on Team
	END

	----------------------------------------------------------------------------
	-- Get Unnotified Active Agents
	----------------------------------------------------------------------------
	IF @IdAccountGroup = 10
		AND @IdAccount = 749
		AND @NoOfRoutes >= 1
	BEGIN
		SELECT @ConfigProcessingAgentList = ProcessingAgentList
		FROM Configuration_LeadRouting
		WHERE IdAccountGroup = 10
			AND IdAccount = 749

		INSERT INTO @RoutingAgents (
			OrderNo
			,IdAgent
			)
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@ConfigProcessingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''
			AND ISNULL(a.Value, '') IN (
				SELECT a.Value
				FROM dbo.Split(@ProcessingAgentList, ',') a
				WHERE ISNULL(a.Value, '') <> ''
					AND NOT EXISTS (
						SELECT *
						FROM @InactiveAgents
						WHERE IdAgent = a.Value
						)
					AND NOT EXISTS (
						SELECT *
						FROM dbo.Split(@NotifiedAgentList, ',')
						WHERE Value = a.Value
						)
				)
	END
	ELSE IF @IdAccountGroup = 585
	BEGIN
		SELECT @ConfigProcessingAgentList = ProcessingAgentList
		FROM Configuration_LeadRouting
		WHERE IdAccountGroup = 585
			AND IdAccount = 586

		INSERT INTO @RoutingAgents (
			OrderNo
			,IdAgent
			)
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@ConfigProcessingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''
			AND ISNULL(a.Value, '') IN (
				SELECT a.Value
				FROM dbo.Split(@ProcessingAgentList, ',') a
				WHERE ISNULL(a.Value, '') <> ''
					AND NOT EXISTS (
						SELECT *
						FROM @InactiveAgents
						WHERE IdAgent = a.Value
						)
					AND NOT EXISTS (
						SELECT *
						FROM dbo.Split(@NotifiedAgentList, ',')
						WHERE Value = a.Value
						)
				)
	END
	ELSE IF @IdAccountGroup = 879
	BEGIN
		SELECT @ConfigProcessingAgentList = ProcessingAgentList
		FROM Configuration_LeadRouting
		WHERE IdAccountGroup = 879
			AND IdAccount = 881

		INSERT INTO @RoutingAgents (
			OrderNo
			,IdAgent
			)
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@ConfigProcessingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''
			AND ISNULL(a.Value, '') IN (
				SELECT a.Value
				FROM dbo.Split(@ProcessingAgentList, ',') a
				WHERE ISNULL(a.Value, '') <> ''
					AND NOT EXISTS (
						SELECT *
						FROM @InactiveAgents
						WHERE IdAgent = a.Value
						)
					AND NOT EXISTS (
						SELECT *
						FROM dbo.Split(@NotifiedAgentList, ',')
						WHERE Value = a.Value
						)
				)
	END
	ELSE
	BEGIN
		INSERT INTO @RoutingAgents (
			OrderNo
			,IdAgent
			)
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@ProcessingAgentList, ',') a
		WHERE ISNULL(a.Value, '') <> ''
			AND NOT EXISTS (
				SELECT *
				FROM @InactiveAgents
				WHERE IdAgent = a.Value
				)
			AND NOT EXISTS (
				SELECT *
				FROM dbo.Split(@NotifiedAgentList, ',')
				WHERE Value = a.Value
				)
	END

	----------------------------------------------------------------------------
	-- Get Next Agent
	----------------------------------------------------------------------------
	SELECT @MinOrderNo = MIN(OrderNo)
	FROM @RoutingAgents

	SELECT @Result = IdAgent
	FROM @RoutingAgents
	WHERE OrderNo = @MinOrderNo

	RETURN @Result
END
GO

GRANT EXEC
	ON [dbo].udf_CRM_GetNextRoutingAgent
	TO [crm]


