SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_UpdateDripEmailStatus') IS NOT NULL
	DROP PROCEDURE usp_Utility_UpdateDripEmailStatus
GO

CREATE PROCEDURE [dbo].[usp_Utility_UpdateDripEmailStatus] @IdDripEmail INT
	,@ProcessStatus INT
AS
BEGIN

	UPDATE Queue_DripEmail
	SET ProcessStatus =
						CASE
							WHEN ProcessStatus = 100 AND
								@ProcessStatus = 0 AND
								ScheduledDateTime IS NOT NULL THEN 10 -- Scheduled Status  
							ELSE @ProcessStatus
						END
	WHERE IdDripEmail = @IdDripEmail


	--Drip Workflow Email Completed  
	IF (@ProcessStatus = 1)
		AND EXISTS (SELECT *
		FROM dbo.Queue_DripEmail
		WHERE IdDripEmail = @IdDripEmail
			AND ISNULL(IdCampaign, 0) > 0
			AND ISNULL(IdDripMarketingWorkflowTask, 0) > 0)
	BEGIN

		UPDATE a
			SET Sequence = c.Sequence
		FROM dbo.Campaign_DripMarketing a
			INNER JOIN dbo.Queue_DripEmail b
				ON a.IdCampaign = b.IdCampaign
			INNER JOIN dbo.DripMarketingWorkflowTask c
				ON b.IdDripMarketingWorkflowTask = c.IdDripMarketingWorkflowTask
		WHERE b.IdDripEmail = @IdDripEmail
			AND c.Sequence > a.Sequence

	END

END
GO

GRANT EXEC
	ON [dbo].usp_Utility_UpdateDripEmailStatus
	TO [crm]