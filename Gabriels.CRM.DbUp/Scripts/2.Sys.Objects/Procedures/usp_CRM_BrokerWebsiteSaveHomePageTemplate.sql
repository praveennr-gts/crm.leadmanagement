SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteSaveHomePageTemplate] @IdAppUser INT
	,@TemplateId INT
	,@IdCategory INT = NULL
	,@Title VARCHAR(500) = NULL
	,@PrimaryColor VARCHAR(100) = NULL
	,@SecondaryColor VARCHAR(100) = NULL
	,@TertiaryColor VARCHAR(100) = NULL
	,@AccentColor VARCHAR(100) = NULL
	,@PrimaryFont VARCHAR(200) = NULL
	,@SecondaryFont VARCHAR(200) = NULL
	,@IsCurrentTemplate BIT = 0
	,@PreviewImage VARCHAR(500) = NULL
	,@Sections VARCHAR(MAX) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	IF @IsCurrentTemplate = 1
	BEGIN
		UPDATE BrokerWebsite_HomePageTemplates
		SET IsCurrentTemplate = 0
			,DateActivated = NULL
		WHERE IdWebsite = @IdWebsite
			AND TemplateId <> @TemplateId
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsite_HomePageTemplates WITH (NOLOCK)
			WHERE TemplateId = @TemplateId
				AND IdWebsite <> 0
			)
	BEGIN
		UPDATE BrokerWebsite_HomePageTemplates
		SET PrimaryColor = ISNULL(@PrimaryColor, PrimaryColor)
			,SecondaryColor = ISNULL(@SecondaryColor, SecondaryColor)
			,TertiaryColor = ISNULL(@TertiaryColor, TertiaryColor)
			,AccentColor = ISNULL(@AccentColor, AccentColor)
			,PrimaryFont = ISNULL(@PrimaryFont, PrimaryFont)
			,SecondaryFont = ISNULL(@SecondaryFont, SecondaryFont)
			,IdCategory = ISNULL(@IdCategory, IdCategory)
			,Title = ISNULL(@Title, Title)
			,IsCurrentTemplate = @IsCurrentTemplate
			,DateUpdated = GETDATE()
			,DateActivated = CASE 
				WHEN @IsCurrentTemplate = 1
					THEN GETDATE()
				ELSE DateActivated
				END
			,Sections = ISNULL(@Sections, Sections)
			,PreviewImage = ISNULL(@PreviewImage, PreviewImage)
		WHERE TemplateId = @TemplateId

	END
	ELSE
	BEGIN
		INSERT INTO BrokerWebsite_HomePageTemplates (
			PrimaryColor
			,SecondaryColor
			,TertiaryColor
			,AccentColor
			,PrimaryFont
			,SecondaryFont
			,IdCategory
			,Title
			,UserTheme
			,IsCurrentTemplate
			,DateCreated
			,DateActivated
			,Sections
			,PreviewImage
			,IdWebsite
			)
		SELECT @PrimaryColor
			,@SecondaryColor
			,@TertiaryColor
			,@AccentColor
			,@PrimaryFont
			,@SecondaryFont
			,@IdCategory
			,@Title
			,1
			,@IsCurrentTemplate
			,GETDATE()
			,CASE 
				WHEN @IsCurrentTemplate = 1
					THEN GETDATE()
				ELSE NULL
				END
			,@Sections
			,@PreviewImage
			,@IdWebsite

		SET @TemplateId = SCOPE_IDENTITY()

		SELECT @TemplateId AS TemplateId
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteSaveHomePageTemplate
	TO [crm]