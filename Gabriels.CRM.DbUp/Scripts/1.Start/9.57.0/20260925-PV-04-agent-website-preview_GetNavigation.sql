-- =====================================================================
-- PV-04 - usp_CRM_AgentWebsiteNavigation_GetNavigation  (LIVE procedure)
--
-- The one script in this set that changes the live studio. Same fix as PV-02: branch on
-- agent (RecordType 2) versus everyone else instead of 3 versus 2. Today an admin opening the
-- agent website studio gets no navigation at all - the procedure returns no result set for
-- anyone who is neither an agent nor a broker. After this, an admin gets what a broker gets:
-- the brokerage's default-agent navigation, or the global default.
--
-- Agents and brokers: no change.
--
-- ! Run together with PV-05: usp_CRM_AgentWebsiteNavigation_SaveNavigation had the same
--   RecordType = 3 test, so without it an admin would SEE the navigation but not save it.
--
-- Everything else is the DB team's procedure as deployed on staging on 25 Sep, verbatim.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_GetNavigation]	@IdAppUser INT

AS

BEGIN

	---RETURN;

	DECLARE @IdWebsite INT, @RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A
	INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	SELECT @RecordType = RecordType FROM AppUser_Contexts WHERE IdAppUser = @IdAppUser

	-- PV-04: every non-agent is a broker - admins included, and a user with no RecordType, as
	--        usp_CRM_AgentWebsiteMediaCarousel_GetSlides already treats them. Was:
	--        IF @RecordType = 3, which returned nothing for anyone neither 2 nor 3.
	IF ISNULL(@RecordType, 0) <> 2

	BEGIN

		IF EXISTS(SELECT TOP 1 1 FROM AgentWebsite_PageManager_ByIdWebsite WHERE IdWebsite = @IdWebsite)
			SELECT CurrentPages
			FROM AgentWebsite_PageManager_ByIdWebsite
			WHERE IdWebsite = @IdWebsite
		ELSE 
			SELECT CurrentPages
			FROM AgentWebsite_PageManager
			WHERE IdAppUser = 0

	END

--	IF @RecordType = 3

--	BEGIN

--		IF EXISTS(SELECT TOP 1 1 FROM [BrokerWebsite_PageManager] WHERE IdWebsite = @IdWebsite)
--			SELECT CurrentPages
--			FROM [BrokerWebsite_PageManager]
--			WHERE IdWebsite = @IdWebsite
--		ELSE 
--			SELECT CurrentPages
--			FROM [BrokerWebsite_PageManager]
--			WHERE IdWebsite = 0 

--	END

	IF @RecordType = 2

	BEGIN

		IF EXISTS(SELECT TOP 1 1 FROM AgentWebsite_PageManager WHERE IdAppUser = @IdAppUser)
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

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_GetNavigation]
	TO [crm]
GO


-- Verify:
--   1. as an agent  -> unchanged
--   2. as a broker  -> unchanged
--   3. as an admin  -> the brokerage's default-agent navigation, or the global default (was: nothing)

-- No downtime. Safe to re-run. Run together with PV-05.
