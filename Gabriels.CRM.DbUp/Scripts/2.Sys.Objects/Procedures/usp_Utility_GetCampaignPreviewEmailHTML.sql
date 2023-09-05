SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetCampaignPreviewEmailHTML] @PublicAccessToken VARCHAR(500)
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
		,@ClientIdWebsite INT

	SELECT @IdCampaign = IdCampaign
	FROM dbo.Campaign_MassEmail
	WHERE PublicAccessToken = @PublicAccessToken

	IF @IdCampaign IS NOT NULL
	BEGIN
		DECLARE @IdAccount INT
			,@IdAccountGroup INT
			,@AuthenticationToken VARCHAR(MAX)
			,@SocialMediaShareImageUrl VARCHAR(500)

		SELECT @IdAccount = b.IdAccount
			,@IdAccountGroup = b.IdAccountGroup
			,@AuthenticationToken = c.AuthenticationToken
			,@SocialMediaShareImageUrl = d.SocialMediaShareImageUrl
			,@IdWebsite = cp.IdWebsite
		FROM dbo.Campaign a
		INNER JOIN dbo.Queue_DripEmail c ON a.IdCampaign = c.IdCampaign
		INNER JOIN dbo.AppUser_Contexts b ON a.CreatedBy = b.IdAgent
		LEFT JOIN dbo.EmailTemplate d ON c.IdEmailTemplate = d.IdEmailTemplate
		INNER JOIN dbo.Cache_ParentAccounts cp ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
		WHERE b.IdAccountGroup = ISNULL(a.IdAccountGroup, b.IdAccountGroup)
			AND a.IdCampaign = @IdCampaign
			
		SELECT @ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

		IF EXISTS (
			SELECT TOP 1 1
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
			)
				)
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

		DECLARE @Disclaimer VARCHAR(1000)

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

		SELECT PreviewEmailSubject
			,PreviewEmailHTML
			,@Disclaimer AS Disclaimer
			,@AuthenticationToken AS AuthenticationToken
			,ISNULL(@SocialMediaShareImageUrl, PreviewImageUrl) AS PreviewImageUrl
			,@ImageHeight AS ImageHeight
			,@ImageWidth AS ImageWidth
			,@AccessToken AS AccessToken
			,@IdWebsite AS IdWebsite
			,ISNULL(@WebsiteURL,'') AS DomainName
			,CASE WHEN (@CheckforEnableFlag = 1) THEN ISNULL(@WebsiteThemeName,'default') ELSE 'default' END AS ThemeName
		FROM dbo.Campaign_MassEmail
		WHERE PublicAccessToken = @PublicAccessToken
	END
END
GO
GRANT EXEC
	ON [dbo].usp_Utility_GetCampaignPreviewEmailHTML
	TO [crm]