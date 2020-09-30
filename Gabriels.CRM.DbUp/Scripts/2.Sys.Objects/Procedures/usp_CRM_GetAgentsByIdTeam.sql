SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByIdTeam') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByIdTeam
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByIdTeam] 
	@IdTeam NVARCHAR(400)
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM dbo.Team
	WHERE IdTeam = @IdTeam

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT DISTINCT b.AdminGroup
		,b.IdAccount
		,b.IdAccountGroup
		,b.IdWebsite
		,b.IdAgent
		,b.AgentNameFirst
		,b.AgentNameLast
		,b.AgentEmail
		,b.AgentPhoto
		,b.AgentPhonePrimary
		,b.AgentPhoneOffice
		,b.AgentPhoneMobile
		,b.AgentUrl
		,b.AgentProfile
		,b.AgentTitle
		,b.AgentDesignation
		,a.IsTeamLeader
		,CASE 
			WHEN ap.IdAppUser IS NULL
				THEN 0
			ELSE 1
			END AS Active
	FROM dbo.TeamAgentAssociation a WITH (NOLOCK)
		INNER JOIN dbo.Cache_Agent b WITH (NOLOCK) 
			ON a.IdAgent = b.IdAgent
		LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CC WITH (NOLOCK) 
			ON CC.CorpIdWebsite = @IdWebsite
		LEFT JOIN dbo.vw_AppUser_AppUserContexts ap
			ON b.IdAgent = ap.IdAgent
			AND b.IdAccountGroup = ap.IdAccountGroup
			AND b.IdAccount = ap.IdAccount
			AND ap.Active = 'Y'			
	WHERE a.IdTeam = @IdTeam
		AND (
			b.IdWebsite = @IdWebsite
			OR b.IdWebsite = CC.RegionIdWebsite
			)
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByIdTeam
	TO [crm]