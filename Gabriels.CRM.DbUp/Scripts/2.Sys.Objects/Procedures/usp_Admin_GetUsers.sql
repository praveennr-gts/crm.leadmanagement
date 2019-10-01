SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_GetUsers') IS NOT NULL
	DROP PROCEDURE usp_Admin_GetUsers
GO

CREATE PROCEDURE [dbo].[usp_Admin_GetUsers] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IsPrimaryAccount BIT = 0
		,@ChildRole NVARCHAR(200) = NULL
		,@ViewNonTeamUsers BIT = 1
		,@IdAccountHierarchy NVARCHAR(200)

SELECT @ChildRole = CASE 
			WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1
				THEN 'City Realty Consultant'
			ELSE CASE 
					WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1
						THEN 'Clearing Center Consultant'
					END
			END

	SELECT @ViewNonTeamUsers = dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'view-non-team-users')

	SELECT @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](AUC.IdAccountGroup,AUC.IdAccount)
		,@IdAccountGroup = AUC.IdAccountGroup
		,@IdWebsite = CP.IdWebsite
	FROM AppUser_Contexts AUC WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON AUC.IdAccount = CP.IdAccount
		AND AUC.IdAccountGroup = CP.IdAccountGroup
	WHERE AUC.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_WebsitePrimaryAccount
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @IsPrimaryAccount = 1
	END
	
	SET @IdAccountHierarchy = [dbo].[udf_CRM_GetAccountHierarchy](@IdAccountGroup, @IdAccount)


SELECT DISTINCT AU.IdAppUser
		,AU.Email
		,AU.FirstName
		,AU.LastName
		,AU.IdRecord
		,AU.RecordType
		,AU.ReplyToEmail
		,AU.Active
		,AU.LeadRoutingEnabled
		,AUC.[Name] AS ContextName
	FROM dbo.AppUser AU WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AUC WITH (NOLOCK) ON AUC.IdAppUser = AU.IdAppUser
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON AUC.IdAccount = CP.IdAccount
		AND AUC.IdAccountGroup = CP.IdAccountGroup
	LEFT JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AUC.IdAppUserContext = ACR.IdAppUserContext
	LEFT JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
		AND R.IdWebsite = @IdWebsite
		AND R.RoleName = @ChildRole
	WHERE AU.Active = 'Y'
		AND (
			CP.IdWebsite = @IdWebsite
			AND (
				(
					@IsPrimaryAccount = 1
					AND @ViewNonTeamUsers = 1
					)
				OR @IdAccount = 0
				OR [dbo].[udf_CRM_GetPrimaryAccount](AUC.IdAccountGroup, AUC.IdAccount) = @IdAccount
				OR AU.IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
				)
			)
		AND (
			@ChildRole IS NULL
			OR R.IdRole IS NOT NULL
			)


---To return Not Registered users
	
	UNION ALL
	
	SELECT 0
		,LOWER(CA.AgentEmail)
		,CA.AgentNameFirst
		,CA.AgentNameLast
		,CA.IdAgent
		,2
		,''
		,'N'
		,'N'
		,''
	FROM dbo.AppUser AU WITH (NOLOCK)
	RIGHT JOIN dbo.Cache_Agent CA WITH (NOLOCK) ON AU.IdRecord = CA.Idagent
		AND AU.IdAccountGroup = CA.IdAccountGroup
	WHERE AU.IdRecord IS NULL
		AND (
			CA.IdWebsite = @IdWebsite
			AND (
				(
					@IsPrimaryAccount = 1
					AND @ViewNonTeamUsers = 1
					)
				OR @IdAccount = 0
				OR CA.IdAccount = @IdAccount
				OR CA.IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
				)
			)
		AND @ChildRole IS NULL
END

GO

GRANT EXEC
	ON [dbo].usp_Admin_GetUsers
	TO [crm]