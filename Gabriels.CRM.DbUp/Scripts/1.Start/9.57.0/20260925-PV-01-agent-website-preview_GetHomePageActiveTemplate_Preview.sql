-- =====================================================================
-- PV-01 - usp_CRM_AgentWebsiteGetHomePageActiveTemplate_Preview
--
-- BROKERAGE CHECK. The procedure used to switch to any agent whose IdAgent it was given: a
-- logged-in broker could send another brokerage's IdAgent and read that agent's data. The
-- agent is now honoured only when it resolves to the caller's own IdWebsite; otherwise the
-- caller's id is kept and the brokerage's default agent is returned - the same answer an
-- unknown IdAgent always got.
--
-- Everything else is the procedure as written for the preview, verbatim - itself the live
-- usp_CRM_AgentWebsiteGetHomePageActiveTemplate plus the IdAgent lookup. The fallback when
-- the brokerage has no default template of its own is deliberately unchanged: it is the live
-- behaviour, and the question is with the DB team.
-- =====================================================================

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteGetHomePageActiveTemplate_Preview] @IdAppUser INT,@IdAgent VARCHAR(200) = NULL

AS
BEGIN

-- PV: an IdAgent is honoured only for an agent of the caller's own brokerage. Anything else -
--     none, unknown, or another brokerage's agent - leaves @IdAppUser as the caller's, so the
--     rest of the procedure returns the brokerage's default agent, exactly as it did for an
--     unknown IdAgent before.
	IF ISNULL(@IdAgent, '') <> ''
	BEGIN
		DECLARE @IdWebsiteOfCaller INT, @IdAppUserOfAgent INT

		SELECT @IdWebsiteOfCaller = a.IdWebsite
		FROM Cache_ParentAccounts a WITH (NOLOCK)
		INNER JOIN vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		WHERE b.IdAppUser = @IdAppUser

		SELECT @IdAppUserOfAgent = IdAppUser FROM AppUser_Contexts WHERE IdAgent = @IdAgent

		IF EXISTS (
				SELECT TOP 1 1
				FROM Cache_ParentAccounts a WITH (NOLOCK)
				INNER JOIN vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
					AND a.IdAccount = b.IdAccount
				WHERE b.IdAppUser = @IdAppUserOfAgent
					AND a.IdWebsite = @IdWebsiteOfCaller
				)
			SET @IdAppUser = @IdAppUserOfAgent
	END

	DECLARE @IdWebsite INT,@RecordType INT

	SELECT @IdWebsite = IdWebsite,@RecordType = RecordType
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser


		Declare @AgentTemplates BIT=0

	IF EXISTS(SELECT TOP 1 1 FROM AgentWebsite_HomePageTemplates WHERE IdAppUser=@IdAppUser AND @RecordType=2 AND  IsDeleted = 0 AND IsCurrentTemplate=1)
	SET @AgentTemplates=1

	
	IF @AgentTemplates=1
	Begin
	
	SELECT TemplateId
		,PrimaryColor
		,SecondaryColor
		,TertiaryColor
		,AccentColor
		,PrimaryFont
		,SecondaryFont
		,IdCategory
		,Title
		,UserTheme
		,IsCurrentTemplate
		,DATEDIFF(s, '1970-01-01 00:00:00', DateCreated) AS DateCreated
		,DATEDIFF(s, '1970-01-01 00:00:00', DateUpdated) AS DateUpdated
		,DATEDIFF(s, '1970-01-01 00:00:00', DateActivated) AS DateActivated
		,Sections
		,PreviewImage
	FROM AgentWebsite_HomePageTemplates WITH (NOLOCK)
	WHERE (
			IdWebsite = 0
			OR IdWebsite = @IdWebsite
			)
		AND IsDeleted = 0
		
		AND @RecordType = 2 AND IdAppUser=@IdAppUser
		AND IsCurrentTemplate=1
		END
	ELSE
	Begin

	SELECT TemplateId
		,PrimaryColor
		,SecondaryColor
		,TertiaryColor
		,AccentColor
		,PrimaryFont
		,SecondaryFont
		,IdCategory
		,Title
		,UserTheme
		,IsCurrentTemplate
		,DATEDIFF(s, '1970-01-01 00:00:00', DateCreated) AS DateCreated
		,DATEDIFF(s, '1970-01-01 00:00:00', DateUpdated) AS DateUpdated
		,DATEDIFF(s, '1970-01-01 00:00:00', DateActivated) AS DateActivated
		,Sections
		,PreviewImage
	FROM AgentWebsite_HomePageTemplates WITH (NOLOCK)
	WHERE (
			IdWebsite = 0
			OR IdWebsite = @IdWebsite
			)
		AND IsDeleted = 0
		
		AND IdAppUser=0 
		AND IdWebsite = @IdWebsite 
		AND IsCurrentTemplate=1
		END
	

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteGetHomePageActiveTemplate_Preview
	TO [crm]
GO


-- Verify:
--   Pick a broker/admin (@IdAppUser) and two agents: one of the same brokerage, one of another.
--   1. @IdAgent = the same-brokerage agent   -> that agent's current home page template
--   2. @IdAgent = the other brokerage's agent -> the caller's default agent's current home page template (was: the other agent's)
--   3. @IdAgent = NULL, '' or an unknown id  -> the caller's default agent's current home page template (unchanged)

-- No downtime. Safe to re-run. Only the Agent Website Preview calls this procedure.
