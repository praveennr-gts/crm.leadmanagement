SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_UpdateDripEmailStatus') IS NOT NULL
	DROP PROCEDURE usp_Utility_UpdateDripEmailStatus
GO

CREATE PROCEDURE [dbo].[usp_Utility_UpdateDripEmailStatus] 
	@IdDripEmail INT
	,@ProcessStatus INT
	,@OnlyForStatus INT = NULL
AS
BEGIN

	-- if a status is passed in, then only do the update when the status matches what was requested and throw an error otherwise
	IF (@OnlyForStatus IS NOT NULL 
		AND NOT EXISTS(SELECT 1 FROM Queue_DripEmail WHERE IdDripEmail = @IdDripEmail AND ProcessStatus = @OnlyForStatus))
	BEGIN
		RAISERROR(N'Campaign status doesn''t match', 16, 1);
		RETURN
	END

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