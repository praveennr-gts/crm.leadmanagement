SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetTeamMembersByIdAppUserForListings] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdRecord VARCHAR(50) = NULL
		,@IdAccountGroup INT
		,@IdWebsite INT
		,@ClientIdWebsite INT
		,@enableViewTeamMembersListings VARCHAR(5)
		,@enableUserViewTeamMembersListings VARCHAR(5)
		,@IdAppuser INT
		,@IdAccount INT

	SET @IdAppuser  = (SELECT IdAppuser FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext)

	SELECT @IdRecord = A.IdAgent
		,@IdAccountGroup = A.IdAccountGroup
		,@IdAccount = A.IdAccount
		,@IdWebsite = CP.Idwebsite
		,@ClientIdWebsite = CP.ClientIdWebSite
	FROM [vw_AppUser_AppUserContexts] A WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON A.IdAccount = CP.IdAccount
		AND A.IdAccountGroup = CP.IdAccountGroup
	WHERE A.IdAppUserContext = @IdAppUserContext 

	SELECT @enableViewTeamMembersListings = dbo.udf_CRM_GetConfigurationInfoKeyValue(a.[Configuration], 'enableViewTeamMembersListings')
	FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @ClientIdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)

	SELECT @enableUserViewTeamMembersListings = dbo.udf_CRM_GetConfigurationInfoKeyValue(Features, 'enableViewTeamMembersListings')
	FROM AppUser_Features WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	IF ISNULL(@enableUserViewTeamMembersListings, '') <> ''
	BEGIN
		SET @enableViewTeamMembersListings = @enableUserViewTeamMembersListings
	END

	SELECT DISTINCT A.IdAppUser
		,A.IdAccountGroup
		,A.IdAccount
		,CAST(@ClientIdWebsite AS NVARCHAR(5))  + '-a-' + A.IdAgent AS IdAgent
		,A.FirstName + ' ' + A.LastName AS AgentName
	FROM [vw_AppUser_AppUserContexts] A WITH (NOLOCK)
	INNER JOIN TeamAgentAssociation TA1 WITH (NOLOCK) ON TA1.IdAgent = @IdRecord
	INNER JOIN TeamAgentAssociation TA2 WITH (NOLOCK) ON TA2.IdTeam = TA1.IdTeam
		AND TA2.IdAgent = A.IdAgent
	INNER JOIN Team T WITH (NOLOCK) ON TA2.IdTeam = T.IdTeam
	WHERE T.Active = 'Y'
		AND A.IdAccountGroup = @IdAccountGroup
		AND @enableViewTeamMembersListings = 'true'
		AND ISNULL(@IdRecord, '') <> ''
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetTeamMembersByIdAppUserForListings
	TO [crm]