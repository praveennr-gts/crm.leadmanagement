SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AE_ProjectManager_GetUserDetails') IS NOT NULL
	DROP PROCEDURE usp_AE_ProjectManager_GetUserDetails
GO

CREATE PROCEDURE [dbo].[usp_AE_ProjectManager_GetUserDetails] --  @IdAccountGroup=10,@IdAccount=874
	@IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	SELECT ISNULL(a.FirstName, '') AS 'FirstName'
		,ISNULL(a.LastName, '') AS 'LastName'
		,a.Email
		,a.IdAppUser
		,a.IdAgent as IdRecord
		,a.RecordType
		,ISNULL(a.ContactEmail, '') AS 'ContactEmail'
		,ISNULL(a.ContactWebsite, '') AS 'ContactWebsite'
		,ISNULL(a.ContactMobile, '') AS 'ContactMobile'
		,AgentPhoto = ISNULL(c.ProfileImageUrl, ISNULL(b.AgentPhoto, ''))
	FROM dbo.vw_AppUser_AppUserContexts a
	LEFT JOIN dbo.Cache_Agent b ON a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAgent = b.IdAgent
		AND b.IdWebsite = @IdWebsite
	LEFT JOIN AppUser_ProfileInfo c ON a.IdAppUser = c.IdAppUser
	WHERE dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount) = @IdAccount
		AND Active = 'Y'
		AND a.DefaultContext = 1
	ORDER BY a.FirstName
END
GO

GRANT EXEC
	ON [dbo].usp_AE_ProjectManager_GetUserDetails
	TO [crm]