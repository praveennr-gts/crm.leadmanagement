SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetAgentInfoByIdListingAndIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetAgentInfoByIdListingAndIdAppUser
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetAgentInfoByIdListingAndIdAppUser] ---'258-l-948-7eyryw',3
	@IdListing VARCHAR(30)
	,@Idappuser INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@Agents VARCHAR(200)
		,@IdWebsite INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM appuser
	WHERE IdAppuser = @Idappuser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	CREATE TABLE #Agents (
		IdNo INT Identity(1, 1)
		,IdAgent VARCHAR(MAX)
		)

	IF @IdAccountGroup = 10
	BEGIN
		SELECT @Agents = value
		FROM [$SIREndecaServer$].$SIRENDECADBNAME$.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, '^') a

		UPDATE #Agents
		SET IdAgent = replace(IdAgent, '-a-', '#')

		UPDATE #Agents
		SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)

		SELECT c.IdAppUser
			,b.IdAgent
			,b.AgentEmail
		FROM #Agents a
		INNER JOIN cache_agent b ON a.IdAgent = b.IdAgent
			AND b.IdWebsite = @IdWebsite
		LEFT JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SELECT @Agents = value
		FROM [$CIREEndecaServer$].$CIREENDECADBNAME$.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, '^') a

		UPDATE #Agents
		SET IdAgent = replace(IdAgent, '-a-', '#')

		UPDATE #Agents
		SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)

		SELECT c.IdAppUser
			,b.IdAgent
			,b.AgentEmail
		FROM #Agents a
		INNER JOIN cache_agent b ON a.IdAgent = b.IdAgent
			AND b.IdWebsite = @IdWebsite
		LEFT JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SELECT @Agents = value
		FROM [$DEEndecaServer$].$DEENDECADBNAME$.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, '^') a

		UPDATE #Agents
		SET IdAgent = replace(IdAgent, '-a-', '#')

		UPDATE #Agents
		SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)

		SELECT c.IdAppUser
			,b.IdAgent
			,b.AgentEmail
		FROM #Agents a
		INNER JOIN cache_agent b ON a.IdAgent = b.IdAgent
			AND b.IdWebsite = @IdWebsite
		LEFT JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SELECT @Agents = value
		FROM [$TTREndecaServer$].$TTRENDECADBNAME$.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, '^') a

		UPDATE #Agents
		SET IdAgent = replace(IdAgent, '-a-', '#')

		UPDATE #Agents
		SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)

		SELECT c.IdAppUser
			,b.IdAgent
			,b.AgentEmail
		FROM #Agents a
		INNER JOIN cache_agent b ON a.IdAgent = b.IdAgent
			AND b.IdWebsite = @IdWebsite
		LEFT JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SELECT @Agents = value
		FROM [$TTREndecaServer$].$TTRENDECADBNAME$.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, '^') a

		UPDATE #Agents
		SET IdAgent = replace(IdAgent, '-a-', '#')

		UPDATE #Agents
		SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)

		SELECT c.IdAppUser
			,b.IdAgent
			,b.AgentEmail
		FROM #Agents a
		INNER JOIN cache_agent b ON a.IdAgent = b.IdAgent
			AND b.IdWebsite = @IdWebsite
		LEFT JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		SELECT @Agents = value
		FROM [$IBG3EndecaServer$].$IBG3ENDECADBNAME$.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, '^') a

		UPDATE #Agents
		SET IdAgent = replace(IdAgent, '-a-', '#')

		UPDATE #Agents
		SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)

		SELECT c.IdAppUser
			,b.IdAgent
			,b.AgentEmail
		FROM #Agents a
		INNER JOIN cache_agent b ON a.IdAgent = b.IdAgent
			AND b.IdWebsite = @IdWebsite
		LEFT JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE
	BEGIN
		SELECT @Agents = value
		FROM [$IBEndecaServer$].$IBENDECADBNAME$.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, '^') a

		UPDATE #Agents
		SET IdAgent = replace(IdAgent, '-a-', '#')

		UPDATE #Agents
		SET IdAgent = RIGHT(IdAgent, CHARINDEX('#', REVERSE(IdAgent)) - 1)

		SELECT c.IdAppUser
			,b.IdAgent
			,b.AgentEmail
		FROM #Agents a
		INNER JOIN cache_agent b ON a.IdAgent = b.IdAgent
			AND b.IdWebsite = @IdWebsite
		LEFT JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentInfoByIdListingAndIdAppUser
	TO [crm]