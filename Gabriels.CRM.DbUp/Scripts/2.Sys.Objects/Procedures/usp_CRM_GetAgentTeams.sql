SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentTeams') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentTeams
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentTeams] @IdAppUser INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50) = NULL
		,@ChildRole NVARCHAR(200) = NULL
		,@IdWebsite INT
		,@AccountHierarchy VARCHAR(400)

		

	SELECT @ChildRole = CASE 
			WHEN dbo.udf_IsUserAuthorized(@IdAppUser, 'has-city-realty-manager-behavior') = 1
				THEN 'City Realty Consultant'
			ELSE CASE 
					WHEN dbo.udf_IsUserAuthorized(@IdAppUser, 'has-clearing-center-manager-behavior') = 1
						THEN 'Clearing Center Consultant'
					END
			END

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdWebsite = cp.IdWebsite
		,@AccountHierarchy = a.AccountHierarchy
	FROM AppUser a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON a.IdAccount = CP.IdAccount
		AND a.IdAccountGroup = CP.IdAccountGroup
	WHERE IdAppUser = @IdAppUser


	SELECT DISTINCT t.IdTeam
		,t.[Name]
		,t.[Description]
	FROM Team t
	INNER JOIN dbo.TeamAgentAssociation a ON t.IdTeam = a.IdTeam
	LEFT JOIN Cache_Agent CA ON a.IdAgent = CA.IdAgent  AND CA.IdWebsite = @IdWebsite
	LEFT JOIN AppUser ap ON a.IdAgent = ap.IdRecord AND ap.IdAccountGroup = @IdAccountGroup
	LEFT JOIN AppUser_Contexts auc ON ap.IdAppUser = auc.IdAppUser
	LEFT JOIN AppUser_Context_Roles aucr ON aucr.IdAppUserContext = auc.IdAppUserContext
	LEFT JOIN Roles r WITH (NOLOCK) ON aucr.IdRole = r.IdRole
		AND r.IdWebsite = @IdWebsite
		AND r.RoleName = @ChildRole
	WHERE a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND (
			t.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR CA.AccountHierarchy LIKE @AccountHierarchy + '%' 
			OR ap.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND t.IdAccountGroup = @IdAccountGroup
		AND (
			@ChildRole IS NULL
			OR R.IdRole IS NOT NULL
			)
		AND t.Active = 'Y'
	ORDER BY t.[Name]
END


GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentTeams
	TO [crm]