SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTeamMembersByIdAppUserForListings') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTeamMembersByIdAppUserForListings
GO

CREATE PROCEDURE usp_CRM_GetTeamMembersByIdAppUserForListings @IdAppUser INT
AS
BEGIN
	DECLARE @IdRecord VARCHAR(50) = NULL
		,@IdAccountGroup INT
		,@IdWebsite INT
		,@ClientIdWebsite INT
		,@enableViewTeamMembersListings VARCHAR(5)
		,@enableUserViewTeamMembersListings VARCHAR(5)

	SELECT @IdRecord = A.IdRecord
		,@IdAccountGroup = A.IdAccountGroup
		,@IdWebsite = CP.Idwebsite
		,@ClientIdWebsite = CP.ClientIdWebSite
	FROM AppUser A WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON A.IdAccount = CP.IdAccount
		AND A.IdAccountGroup = CP.IdAccountGroup
	WHERE A.IdAppUser = @IdAppUser

	SELECT @enableViewTeamMembersListings = dbo.udf_CRM_GetConfigurationInfoKeyValue(CF.[Configuration], 'enableViewTeamMembersListings')
	FROM Configuration_Feature CF WITH (NOLOCK)
	LEFT JOIN Configuration_WebsitePrimaryAccount CW WITH (NOLOCK) ON IdWebsite = @IdWebsite
	WHERE CF.IdAccountGroup = @IdAccountGroup
		AND CF.IdAccount = CASE 
			WHEN CW.IdWebsite IS NOT NULL
				THEN CW.IdAccountPrimary
			ELSE CF.IdAccount
			END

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
		,CAST(@ClientIdWebsite AS NVARCHAR(5))  + '-a-' + A.IdRecord AS IdAgent
		,A.FirstName + ' ' + A.LastName AS AgentName
	FROM AppUser A WITH (NOLOCK)
	INNER JOIN TeamAgentAssociation TA1 WITH (NOLOCK) ON TA1.IdAgent = @IdRecord
	INNER JOIN TeamAgentAssociation TA2 WITH (NOLOCK) ON TA2.IdTeam = TA1.IdTeam
		AND TA2.IdAgent = A.IdRecord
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