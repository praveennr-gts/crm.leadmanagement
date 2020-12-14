SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetAgentInfoByIdListingAndIdAppUser] ---'258-l-948-7eyryw',3
	@IdListing VARCHAR(30)
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@Agents VARCHAR(200)
		,@IdWebsite INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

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
		FROM [ext].[vw_SIR_Endeca_ListingsAgents] WITH (NOLOCK)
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
		LEFT JOIN AppUser_Contexts c ON b.IdAgent = c.IdAgent
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SELECT @Agents = value
		FROM [ext].[vw_CIRE_Endeca_ListingsAgents] WITH (NOLOCK)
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
		LEFT JOIN AppUser_Contexts c ON b.IdAgent = c.IdAgent
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SELECT @Agents = value
		FROM [ext].[vw_IndBrokersG2_Endeca_ListingsAgents] WITH (NOLOCK)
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
		LEFT JOIN AppUser_Contexts c ON b.IdAgent = c.IdAgent
	END
	ELSE IF @IdAccountGroup = 618
	BEGIN
		SELECT @Agents = value
		FROM [ext].[vw_NYPortal_Endeca_ListingsAgents] WITH (NOLOCK)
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
		LEFT JOIN AppUser_Contexts c ON b.IdAgent = c.IdAgent
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SELECT @Agents = value
		FROM [ext].[vw_SIRAffG1_Endeca_ListingsAgents] WITH (NOLOCK)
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
		LEFT JOIN AppUser_Contexts c ON b.IdAgent = c.IdAgent
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SELECT @Agents = value
		FROM [ext].[vw_SIRAffG1_Endeca_ListingsAgents] WITH (NOLOCK)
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
		LEFT JOIN AppUser_Contexts c ON b.IdAgent = c.IdAgent
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		SELECT @Agents = value
		FROM [ext].[vw_IndBrokersG3_Endeca_ListingsAgents] WITH (NOLOCK)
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
		LEFT JOIN AppUser_Contexts c ON b.IdAgent = c.IdAgent
	END
	ELSE
	BEGIN
		SELECT @Agents = value
		FROM [ext].[vw_IndBrokers_Endeca_ListingsAgents] WITH (NOLOCK)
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
		LEFT JOIN AppUser_Contexts c ON b.IdAgent = c.IdAgent
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentInfoByIdListingAndIdAppUser
	TO [crm]
GO
