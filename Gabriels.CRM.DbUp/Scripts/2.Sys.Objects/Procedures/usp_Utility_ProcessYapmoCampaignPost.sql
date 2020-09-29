SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessYapmoCampaignPost') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessYapmoCampaignPost
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessYapmoCampaignPost]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT ap.IdAppuser
		,cp.IdCampaign
		,qd.Subject AS Title
		,cp.IdPost
		,cy.Host
		,cy.IdLoop
		,cy.IdFolder
		,cy.Token
		,cy.ApiKey
		,cm.PreviewImageUrl
		,cyu.IdUser
	FROM Yapmo_CampaignPost cp
	INNER JOIN Campaign c ON c.IdCampaign = cp.IdCampaign
	INNER JOIN Queue_DripEmail qd ON c.IdCampaign = qd.IdCampaign
	INNER JOIN dbo.vw_AppUser_AppUserContexts ap ON qd.AuthenticationToken = ap.AuthenticationToken
		AND ap.DefaultContext = 1
	INNER JOIN Configuration_YapmoUserId cyu ON ap.IdAppUser = cyu.IdAppUser
	INNER JOIN Configuration_YapmoCredentials cy ON ap.IdAccountGroup = cy.IdAccountGroup
		AND cy.IdAccount = ap.IdAccount
	INNER JOIN Campaign_MassEmail cm ON c.IdCampaign = cm.IdCampaign
	WHERE cp.ProcessStatus = 0
		AND ISNULL(cm.PreviewImageUrl, '') <> ''
		AND qd.ProcessStatus = (
			SELECT IdEmailProcessStatus
			FROM Configuration_EmailProcessStatus
			WHERE [NAME] = 'Sent'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessYapmoCampaignPost
	TO [crm]