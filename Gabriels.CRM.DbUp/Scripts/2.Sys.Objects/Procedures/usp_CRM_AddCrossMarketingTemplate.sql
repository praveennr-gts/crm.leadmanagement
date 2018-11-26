SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF OBJECT_ID('usp_CRM_AddCrossMarketingTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddCrossMarketingTemplate
GO

CREATE PROCEDURE usp_CRM_AddCrossMarketingTemplate @IdAppUserContext INT
	,@Name VARCHAR(200)
	,@TemplatePath VARCHAR(500)
	,@Content VARCHAR(MAX)
	,@PreviewImageUrl VARCHAR(500)
	,@ShouldGeneratePreviewImage BIT = 0
	,@ForPrint BIT = 0
	,@ForEmail BIT = 0
	,@IsPredefined BIT = 0
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdWebsite INT

	SELECT @IdAppUser = b.IdAppUser
		,@IdWebsite = c.IdWebsite
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	INSERT INTO Templates (
		IdWebsite
		,NAME
		,TemplatePath
		,Content
		,PreviewImageUrl
		,ShouldGeneratePreviewImage
		,DateCreated
		,DateUpdated
		,CreatedBy
		,UpdatedBy
		,ForPrint
		,ForEmail
		,IsPredefined
		)
	SELECT @IdWebsite
		,ISNULL(@Name, '')
		,@TemplatePath
		,@Content
		,@PreviewImageUrl
		,@ShouldGeneratePreviewImage
		,Getdate()
		,Getdate()
		,@IdAppUser
		,@IdAppUser
		,@ForPrint
		,@ForEmail
		,@IsPredefined

	SELECT SCOPE_IDENTITY() AS 'IdTemplate'
END

GO

GRANT EXEC
ON [dbo].usp_CRM_AddCrossMarketingTemplate
TO [crm]