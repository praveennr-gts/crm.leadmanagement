SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateCampaignEmail') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateCampaignEmail
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateCampaignEmail] @IdCampaignEmail INT
	,@IdMessage VARCHAR(200) = NULL
	,@ValidationStatus INT = NULL
AS
BEGIN
	UPDATE dbo.CampaignEmail
	SET IdMessage = ISNULL(@IdMessage, IdMessage)
		,ValidationStatus = ISNULL(@ValidationStatus, ValidationStatus)
		,DateSent = GETDATE()
	WHERE IdCampaignEmail = @IdCampaignEmail
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateCampaignEmail
	TO [crm]