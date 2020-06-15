SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaignEmailByIdActivity') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaignEmailByIdActivity
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaignEmailByIdActivity] @IdAppUser INT
	,@IdLeadActivity INT
AS
BEGIN
	DECLARE @IdCampaignEmail INT
		,@ActivityType INT

	SELECT @ActivityType = ActivityType
		,@IdCampaignEmail = IdCampaignEmail
	FROM LeadActivity WITH (NOLOCK)
	WHERE IdLeadActivity = @IdLeadActivity

	IF @IdCampaignEmail > 0
		EXEC [usp_CRM_GetCampaignEmailById] @IdCampaignEmail
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignEmailByIdActivity
	TO [crm]