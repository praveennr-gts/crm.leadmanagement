SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetQueueDripEmailPending') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetQueueDripEmailPending
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetQueueDripEmailPending] @IdCampaign INT
AS
BEGIN
	SELECT IdDripEmail
		,ISNULL([Subject], '') AS 'Subject'
		,ISNULL(Body, '') AS 'Body'
	FROM dbo.Queue_DripEmail
	WHERE IdCampaign = @IdCampaign
		AND ProcessStatus IN (
			SELECT IdEmailProcessStatus
			FROM Configuration_EmailProcessStatus
			WHERE [NAME] = 'PendingApproval'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetQueueDripEmailPending
	TO [crm]