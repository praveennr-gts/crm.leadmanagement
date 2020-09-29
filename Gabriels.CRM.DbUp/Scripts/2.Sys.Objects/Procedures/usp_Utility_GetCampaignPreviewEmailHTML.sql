SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetCampaignPreviewEmailHTML') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetCampaignPreviewEmailHTML
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetCampaignPreviewEmailHTML] @PublicAccessToken VARCHAR(500)
AS
BEGIN
	DECLARE @IdCampaign INT
		,@IdWebsite INT
		,@ImageHeight INT
		,@ImageWidth INT
		,@AccessToken NVARCHAR(500)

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
		FROM dbo.Campaign_MassEmail
		WHERE PublicAccessToken = @PublicAccessToken
	END
END


GO

GRANT EXEC
	ON [dbo].usp_Utility_GetCampaignPreviewEmailHTML
	TO [crm]
