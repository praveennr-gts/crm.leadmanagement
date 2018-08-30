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
		,IdAgent VARCHAR(30)
		)

	IF @IdAccountGroup = 10
	BEGIN
		SELECT @Agents = value
		FROM [10.80.0.161].RE_SIR.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, ',') a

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
		INNER JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SELECT @Agents = value
		FROM [10.80.0.126].RE_CIRE.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, ',') a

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
		INNER JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SELECT @Agents = value
		FROM [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, ',') a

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
		INNER JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SELECT @Agents = value
		FROM [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, ',') a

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
		INNER JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SELECT @Agents = value
		FROM [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, ',') a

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
		INNER JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
	ELSE
	BEGIN
		SELECT @Agents = value
		FROM [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_ListingsAgents WITH (NOLOCK)
		WHERE IdListing_Web = @IdListing
			AND fieldname = 'idagents'

		INSERT INTO #Agents (IdAgent)
		SELECT a.Value
		FROM dbo.Split(@Agents, ',') a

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
		INNER JOIN AppUser c ON b.IdAgent = c.IdRecord
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentInfoByIdListingAndIdAppUser
	TO [crm]