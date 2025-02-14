SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_AddAdminUser] @IdAccountGroup INT
	,@IdAccount INT
	,@Name NVARCHAR(300)
	,@Email NVARCHAR(300)
	,@Active BIT
	,@ProfileImageUrl NVARCHAR(300)
	,@Password VARCHAR(500)
AS
BEGIN
	DECLARE @IdAppuser INT
		,@IdAppuserContext INT
		,@AccountHierarchy NVARCHAR(300)
		,@BW_Roles INT
		,@IdWebsite INT
		,@TemplateHeaderLogo VARCHAR(500)

	SET @AccountHierarchy = (
			SELECT AccountHierarchy
			FROM Cache_ParentAccounts
			WHERE IdAccountgroup = @IdAccountgroup
				AND IdAccount = @IdAccount
			)
	SET @BW_Roles = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'BW Admin'
				AND IdWebsite = 0
			)
	SET @IdWebsite = (
			SELECT IdWebsite
			FROM Cache_ParentAccounts
			WHERE IdAccountGroup = @IdAccountgroup
				AND IdAccount = @IdAccount
			)

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM vw_AppUser_AppUserContexts
			WHERE Email = @Email
				AND IdAccountGroup = @IdAccountgroup
				AND IdAccount = @IdAccount
			)
	BEGIN
		INSERT INTO Appuser (
			Email
			,Firstname
			,Lastname
			,Password
			,DAtecreated
			,AuthenticationToken
			,Active
			,Leadroutingenabled
			,IdnotificationPreference
			,DAteupdated
			,IsPasswordUpdated
			)
		SELECT @Email
			,@Name
			,''
			,@Password
			,GETDATE()
			,NEWID()
			,CASE 
				WHEN (@Active = 1)
					THEN 'Y'
				ELSE 'N'
				END
			,'Y'
			,1
			,GETDATE()
			,0

		SET @IdAppuser = SCOPE_IDENTITY()

		INSERT INTO AppUser_Contexts (
			IdAppuser
			,IdAccountgroup
			,IdAccount
			,IdAgent
			,Name
			,IsDefault
			,IsActive
			,AccountHierarchy
			,RecordType
			)
		SELECT @IdAppuser
			,@IdAccountgroup
			,@IdAccount
			,CAST(@IdAccount AS VARCHAR) + '-admin'
			,'BW Admin'
			,1
			,1
			,@AccountHierarchy
			,3

		SET @IdAppuserContext = SCOPE_IDENTITY()

		INSERT INTO AppUser_Context_Roles (
			IdAppuserContext
			,IdRole
			)
		SELECT @IdAppuserContext
			,@BW_Roles

		INSERT INTO AppUser_ProfileInfo (
			IdAppUser
			,ProfileImageUrl
			,ProfileRoundelImageUrl
			)
		SELECT @IdAppuser
			,@ProfileImageUrl
			,''

		INSERT INTO BrokerWebsite_AdminUsers (
			IdWebsite
			,IdAppuser
			)
		SELECT @IdWebsite
			,@IdAppuser

		SELECT @TemplateHeaderLogo = TemplateHeaderLogo
		FROM Configuration_Feature
		WHERE IdAccountGroup = @IdAccountGroup

		SELECT @TemplateHeaderLogo AS TemplateHeaderLogo
			,'https://www.gabrielstechnology.com/login' AS WebsiteUrl
			,@IdAppuserContext AS IdAppUserContext
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_AddAdminUser
	TO [crm]