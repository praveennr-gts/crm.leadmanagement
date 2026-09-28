-- =====================================================================
-- PV-02 - usp_CRM_AgentWebsiteNavigation_GetNavigation_Preview
--
-- BROKERAGE CHECK. The procedure used to switch to any agent whose IdAgent it was given: a
-- logged-in broker could send another brokerage's IdAgent and read that agent's data. The
-- agent is now honoured only when it resolves to the caller's own IdWebsite; otherwise the
-- caller's id is kept and the brokerage's default agent is returned - the same answer an
-- unknown IdAgent always got.
--
-- NON-AGENTS. Branches on agent (RecordType 2) versus everyone else, like the slides
-- procedure, instead of 3 versus 2: an admin - neither 2 nor 3 - used to get no result set.
--
-- Everything else verbatim. The fallback for an agent with no navigation of their own (the
-- global IdAppUser = 0 row, not the brokerage's default agent) is deliberately unchanged: it is
-- the live behaviour, and the question is with the DB team.
-- =====================================================================

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER
	

 PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_GetNavigation_Preview] @IdAppUser INT,@IdAgent VARCHAR(200)=NULL
AS
BEGIN

---return;

	-- PV: an IdAgent is honoured only for an agent of the caller's own brokerage. Anything else -
--     none, unknown, or another brokerage's agent - leaves @IdAppUser as the caller's, so the
--     rest of the procedure returns the brokerage's default agent, exactly as it did for an
--     unknown IdAgent before.
	IF ISNULL(@IdAgent, '') <> ''
	BEGIN
		DECLARE @IdWebsiteOfCaller INT, @IdAppUserOfAgent INT

		SELECT @IdWebsiteOfCaller = a.IdWebsite
		FROM Cache_ParentAccounts a
		INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		WHERE b.IdAppUser = @IdAppUser

		SELECT @IdAppUserOfAgent = IdAppUser FROM AppUser_Contexts WHERE IdAgent = @IdAgent

		IF EXISTS (
				SELECT TOP 1 1
				FROM Cache_ParentAccounts a
				INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
					AND a.IdAccount = b.IdAccount
				WHERE b.IdAppUser = @IdAppUserOfAgent
					AND a.IdWebsite = @IdWebsiteOfCaller
				)
			SET @IdAppUser = @IdAppUserOfAgent
	END

	DECLARE @IdWebsite INT,@RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @RecordType=RecordType FROM AppUser_Contexts WHERE IdAppUser=@IdAppUser

	-- PV: every non-agent is a broker - admins included, and a user with no RecordType, as the
	--     slides procedure's ELSE already treats them. Was: IF @RecordType=3, which returned
	--     nothing at all for anyone neither 2 nor 3.
	IF ISNULL(@RecordType, 0) <> 2
	BEGIN

	IF EXISTS(SELECT TOP 1 1 FROM AgentWebsite_PageManager_ByIdWebsite WHERE IdWebsite=@IdWebsite)
	SELECT CurrentPages
	FROM AgentWebsite_PageManager_ByIdWebsite
	WHERE IdWebsite=@IdWebsite
	ELSE 
	SELECT CurrentPages
	FROM AgentWebsite_PageManager
	WHERE IdAppUser = 0 
	END


	--IF @RecordType=3
	--BEGIN

	--IF EXISTS(SELECT TOP 1 1 FROM [BrokerWebsite_PageManager] WHERE IdWebsite=@IdWebsite)
	--SELECT CurrentPages
	--FROM [BrokerWebsite_PageManager]
	--WHERE IdWebsite=@IdWebsite
	--ELSE 
	--SELECT CurrentPages
	--FROM [BrokerWebsite_PageManager]
	--WHERE IdWebsite = 0 
	--END

	IF @RecordType=2
	BEGIN
	IF EXISTS(SELECT TOP 1 1 FROM AgentWebsite_PageManager WHERE IdAppUser=@IdAppUser)
	SELECT CurrentPages
	FROM AgentWebsite_PageManager
	WHERE IdAppUser = @IdAppUser 
	ELSE
	SELECT CurrentPages
	FROM AgentWebsite_PageManager
	WHERE IdAppUser = 0 
	END

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteNavigation_GetNavigation_Preview
	TO [crm]
GO


-- Verify:
--   Pick a broker/admin (@IdAppUser) and two agents: one of the same brokerage, one of another.
--   1. @IdAgent = the same-brokerage agent   -> that agent's navigation
--   2. @IdAgent = the other brokerage's agent -> the caller's default agent's navigation (was: the other agent's)
--   3. @IdAgent = NULL, '' or an unknown id  -> the caller's default agent's navigation (unchanged)
--   4. as an admin (RecordType neither 2 nor 3), no @IdAgent -> the brokerage's default-agent
--      navigation, or the global default (was: no result set)

-- No downtime. Safe to re-run. Only the Agent Website Preview calls this procedure.
