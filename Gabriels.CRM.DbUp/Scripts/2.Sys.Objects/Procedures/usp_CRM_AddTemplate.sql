SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddTemplate
GO

CREATE PROCEDURE [dbo].[usp_CRM_AddTemplate] @IdAppUserContext INT
	,@Name VARCHAR(200)
	,@Content VARCHAR(MAX)
	,@DocumentMetaData VARCHAR(MAX)
	,@ForPrint BIT = 0
	,@ForEmail BIT = 0
	,@IdTemplateTags IntTVP READONLY
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdWebsite INT
		,@IdTemplate INT
		,@IsTeamTemplate BIT

	SELECT @IdAppUser = b.IdAppUser
		,@IdWebsite = c.IdWebsite
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IsTeamTemplate = CASE 
			WHEN R.RoleName = 'Team'
				THEN 1
			ELSE 0
			END
	FROM AppUser_Context_Roles ACR
	INNER JOIN Roles R ON ACR.IdRole = R.IdRole
	WHERE ACR.IdAppUserContext = @IdAppUserContext

	INSERT INTO Templates (
		IdWebsite
		,NAME
		,Content
		,DocumentMetaData
		,DateCreated
		,DateUpdated
		,CreatedBy
		,UpdatedBy
		,ForPrint
		,ForEmail
		,ShouldGeneratePreviewImage
		,IsTeamTemplate
		)
	SELECT @IdWebsite
		,ISNULL(@Name, '')
		,@Content
		,@DocumentMetaData
		,Getdate()
		,Getdate()
		,@IdAppUser
		,@IdAppUser
		,@ForPrint
		,@ForEmail
		,1
		,@IsTeamTemplate

	SET @IdTemplate = SCOPE_IDENTITY()

	INSERT INTO Templates_TemplateTags (
		IdTemplate
		,IdTemplateTag
		)
	SELECT @IdTemplate
		,[Value]
	FROM @IdTemplateTags
	WHERE ISNULL([value], '') <> ''
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddTemplate
	TO [crm]