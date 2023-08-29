SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetTemplateContentPreviewHTML] @PublicAccessToken VARCHAR(500)
AS
BEGIN
	DECLARE @IdCampaign INT
		,@IdWebsite INT
		,@ImageHeight INT
		,@ImageWidth INT
		,@AccessToken NVARCHAR(500)
		,@WebsiteURL NVARCHAR(300)
		,@WebsiteThemeName NVARCHAR(300)
		,@CheckforEnableFlag BIT = 0
		,@IdAccount INT
		,@IdAccountGroup INT
		,@AuthenticationToken VARCHAR(MAX)
		,@SocialMediaShareImageUrl VARCHAR(500)
		,@Disclaimer VARCHAR(1000)
		,@PreviewEmailHTML NVARCHAR(MAX)
		,@PreviewEmailSubject VARCHAR(500)
		,@ClientIdWebsite INT

	IF @PublicAccessToken LIKE 'Print-%'
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM PrintDocuments
				WHERE PublicAccessToken = REPLACE(@PublicAccessToken, 'Print-', '')
				)
		BEGIN
			SELECT @IdAccount = B.IdAccount
				,@IdAccountGroup = B.IdAccountGroup
				,@AuthenticationToken = B.AuthenticationToken
				,@IdWebsite = C.IdWebsite
				,@PreviewEmailHTML = A.DocumentContent
				,@PreviewEmailSubject = A.DocumentName
				,@SocialMediaShareImageUrl = ISNULL(A.SocialMediaShareImageUrl, A.PreviewImageUrl)
			FROM PrintDocuments A
			INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAppuser = B.IdAppuser
				AND B.DefaultContext = 1
			INNER JOIN dbo.Cache_ParentAccounts C ON B.IdAccountGroup = C.IdAccountGroup
				AND B.IdAccount = C.IdAccount
			WHERE PublicAccessToken = REPLACE(@PublicAccessToken, 'Print-', '')
			
			SELECT @ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

			IF EXISTS (
					SELECT 1
					FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @ClientIdWebsite
	WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'hasViewInBrowserResourceOverride') = 'true'
		AND a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			))
			BEGIN
				SET @CheckforEnableFlag = 1
			END

			SET @WebsiteURL = (
					SELECT TOP 1 WebsiteURL
					FROM Configuration_AccountGroupCRMUrlAssociation
					WHERE IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
							OR IdAccount = 0
							)
					)
			SET @WebsiteThemeName = (
					SELECT TOP 1 ThemeName
					FROM Configuration_Website_Settings
					WHERE IdWebsite = @IdWebsite
					)

			SELECT @Disclaimer = '<span style="color:#333333;">This e-mail was sent by <a href="http://www.gabriels.net/" target="_blank" style="text-decoration:none;color:#333333;">Velocity</a> on behalf of ' + a.AccountName + ' located at ' + b.AccountAddress1 + ', ' + b.AccountAddressCity + ', ' + b.AccountAddressState + ' ' + b.AccountAddressZip + '.</span>'
			FROM vw_Admin_Accounts a
			INNER JOIN [dbo].[Cache_Accounts_LocationInfo] b ON a.IdAccount = b.IdAccount
				AND a.IdAccountGroup = b.IdAccountGroup
			WHERE a.IdAccount = @IdAccount
				AND a.IdAccountGroup = @IdAccountGroup

			SELECT TOP 1 @ImageHeight = ImageHeight
				,@ImageWidth = ImageWidth
				,@AccessToken = AccessToken
			FROM dbo.Configuration_Website_EmailSocialMediaShare
			WHERE IdWebsite IN (
					0
					,@IdWebsite
					)
			ORDER BY IdWebsite DESC

			SELECT @PreviewEmailSubject AS PreviewEmailSubject
				,@PreviewEmailHTML AS PreviewEmailHTML
				,@Disclaimer AS Disclaimer
				,@AuthenticationToken AS AuthenticationToken
				,@SocialMediaShareImageUrl AS PreviewImageUrl
				,@ImageHeight AS ImageHeight
				,@ImageWidth AS ImageWidth
				,@AccessToken AS AccessToken
				,@IdWebsite AS IdWebsite
				,ISNULL(@WebsiteURL, '') AS DomainName
				,CASE 
					WHEN (@CheckforEnableFlag = 1)
						THEN ISNULL(@WebsiteThemeName, 'default')
					ELSE 'default'
					END AS ThemeName
		END
	END

	IF @PublicAccessToken LIKE 'Email-%'
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM EmailTemplate
				WHERE PublicAccessToken = REPLACE(@PublicAccessToken, 'Email-', '')
				)
		BEGIN
			SELECT @IdAccount = B.IdAccount
				,@IdAccountGroup = B.IdAccountGroup
				,@AuthenticationToken = B.AuthenticationToken
				,@IdWebsite = C.IdWebsite
				,@SocialMediaShareImageUrl = ISNULL(A.SocialMediaShareImageUrl, A.PreviewImageUrl)
				,@PreviewEmailHTML = A.[Body]
				,@PreviewEmailSubject = A.Subject
			FROM EmailTemplate A
			INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAppuser = B.IdAppuser
				AND B.DefaultContext = 1
			INNER JOIN dbo.Cache_ParentAccounts C ON B.IdAccountGroup = C.IdAccountGroup
				AND B.IdAccount = C.IdAccount
			WHERE PublicAccessToken = REPLACE(@PublicAccessToken, 'Email-', '')
			
			SELECT @ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

			IF EXISTS (
					SELECT 1
					FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @ClientIdWebsite
	WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'hasViewInBrowserResourceOverride') = 'true'
		AND a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			))
			BEGIN
				SET @CheckforEnableFlag = 1
			END

			SET @WebsiteURL = (
					SELECT TOP 1 WebsiteURL
					FROM Configuration_AccountGroupCRMUrlAssociation
					WHERE IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
							OR IdAccount = 0
							)
					)
			SET @WebsiteThemeName = (
					SELECT TOP 1 ThemeName
					FROM Configuration_Website_Settings
					WHERE IdWebsite = @IdWebsite
					)

			SELECT @Disclaimer = '<span style="color:#333333;">This e-mail was sent by <a href="http://www.gabriels.net/" target="_blank" style="text-decoration:none;color:#333333;">Velocity</a> on behalf of ' + a.AccountName + ' located at ' + b.AccountAddress1 + ', ' + b.AccountAddressCity + ', ' + b.AccountAddressState + ' ' + b.AccountAddressZip + '.</span>'
			FROM vw_Admin_Accounts a
			INNER JOIN [dbo].[Cache_Accounts_LocationInfo] b ON a.IdAccount = b.IdAccount
				AND a.IdAccountGroup = b.IdAccountGroup
			WHERE a.IdAccount = @IdAccount
				AND a.IdAccountGroup = @IdAccountGroup

			SELECT TOP 1 @ImageHeight = ImageHeight
				,@ImageWidth = ImageWidth
				,@AccessToken = AccessToken
			FROM dbo.Configuration_Website_EmailSocialMediaShare
			WHERE IdWebsite IN (
					0
					,@IdWebsite
					)
			ORDER BY IdWebsite DESC

			SELECT @PreviewEmailSubject AS PreviewEmailSubject
				,@PreviewEmailHTML AS PreviewEmailHTML
				,@Disclaimer AS Disclaimer
				,@AuthenticationToken AS AuthenticationToken
				,@SocialMediaShareImageUrl AS PreviewImageUrl
				,@ImageHeight AS ImageHeight
				,@ImageWidth AS ImageWidth
				,@AccessToken AS AccessToken
				,@IdWebsite AS IdWebsite
				,ISNULL(@WebsiteURL, '') AS DomainName
				,CASE 
					WHEN (@CheckforEnableFlag = 1)
						THEN ISNULL(@WebsiteThemeName, 'default')
					ELSE 'default'
					END AS ThemeName
		END
	END
END
GO
GRANT EXEC
	ON [dbo].usp_Utility_GetTemplateContentPreviewHTML
	TO [crm]