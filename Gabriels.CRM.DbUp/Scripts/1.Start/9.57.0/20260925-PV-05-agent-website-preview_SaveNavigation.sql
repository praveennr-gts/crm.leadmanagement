-- =====================================================================
-- PV-05 - usp_CRM_AgentWebsiteNavigation_SaveNavigation  (LIVE procedure)
--
-- The save that goes with PV-04. Both tested IF @RecordType = 3 for the non-agent branch, so an
-- admin - neither 2 nor 3 - could neither read nor save the navigation. PV-04 fixes the read;
-- on its own it would leave an admin seeing the default-agent navigation and every save
-- updating no row (the application reports it as not saved).
--
-- The non-agent branch now runs for anyone who is not an agent, provided their website
-- resolved: IF @RecordType <> 2 AND @IdWebsite IS NOT NULL. Deliberately stricter than PV-04's
-- ISNULL(@RecordType, 0) <> 2 - a read with no RecordType harmlessly falls back to the global
-- default, but a save would INSERT an AgentWebsite_PageManager_ByIdWebsite row with a NULL
-- IdWebsite. A user with no RecordType or no website still saves nothing, as before.
--
-- Agents and brokers: no change. An admin's save, like a broker's, writes no
-- Log_AgentWebsiteChanges row - the default-agent template is not a published website.
--
-- Everything else is the DB team's procedure as deployed on staging on 25 Sep, verbatim.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_SaveNavigation]	@IdAppUser INT
	,@CurrentPages NVARCHAR(MAX)

AS

BEGIN

	DECLARE @IdWebsite INT, @RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A
	INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	SELECT @RecordType = RecordType FROM AppUser_Contexts WHERE IdAppUser = @IdAppUser

	-- PV-05: every non-agent is a broker - admins included - as PV-04 now reads it. Stricter than
	--        the read on purpose: without a RecordType or a resolved website there is no one to
	--        save for, and the INSERT below would create a row with a NULL IdWebsite.
	--        Was: IF @RecordType = 3, which saved nothing for anyone neither 2 nor 3.
	IF @RecordType <> 2 AND @IdWebsite IS NOT NULL

	BEGIN

		UPDATE AgentWebsite_PageManager_ByIdWebsite
		SET CurrentPages = @CurrentPages
		WHERE IdWebsite = @IdWebsite 

		IF @@ROWCOUNT < 1
			INSERT INTO AgentWebsite_PageManager_ByIdWebsite (
				IdWebsite
				,CurrentPages
				)
			SELECT @IdWebsite ,@CurrentPages
	END

	IF @RecordType = 2
	BEGIN

		UPDATE AgentWebsite_PageManager
			SET CurrentPages = @CurrentPages,
				AreServiceAreaNodesValid = 1
			WHERE IdAppUser = @IdAppUser 

		IF @@ROWCOUNT < 1
			INSERT INTO AgentWebsite_PageManager (
				IdAppUser
				,CurrentPages
				,AreServiceAreaNodesValid
				)
			SELECT @IdAppUser
				,@CurrentPages
				,1

		INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
			SELECT @IdAppUser, GETDATE(), 0

	END

END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_SaveNavigation]
	TO [crm]
GO


-- Verify - use a test brokerage, these write the default-agent navigation:
--   1. as an agent  -> unchanged: the agent's row, plus a Log_AgentWebsiteChanges row
--   2. as a broker  -> unchanged: the brokerage's AgentWebsite_PageManager_ByIdWebsite row
--   3. as an admin  -> the same ByIdWebsite row as a broker (was: nothing saved)
--   Afterwards: no AgentWebsite_PageManager_ByIdWebsite row with IdWebsite NULL
--      SELECT COUNT(*) FROM AgentWebsite_PageManager_ByIdWebsite WHERE IdWebsite IS NULL;

-- No downtime. Safe to re-run. Run together with PV-04.
