SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_UpdateDripEmailStatus') IS NOT NULL
	DROP PROCEDURE usp_Utility_UpdateDripEmailStatus
GO

CREATE PROCEDURE [dbo].[usp_Utility_UpdateDripEmailStatus] @IdDripEmail INT
	,@ProcessStatus INT
	,@OnlyForStatus INT = NULL
AS
BEGIN
	-- this will store the number of rows affected by the update to the new status
	DECLARE @campaignUpdateRowCount INT

	-- make this serializable to ensure the max level of data access consistency
	SET TRANSACTION ISOLATION LEVEL SERIALIZABLE

	BEGIN TRANSACTION

	UPDATE Queue_DripEmail
	SET ProcessStatus = CASE 
			WHEN ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'PendingApproval'
					)
				AND @ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'ReadyToProcess'
					)
				AND ScheduledDateTime IS NOT NULL
				THEN (
						SELECT IdEmailProcessStatus
						FROM Configuration_EmailProcessStatus
						WHERE [NAME] = 'Scheduled'
						) -- Scheduled Status  
			ELSE @ProcessStatus
			END
	WHERE IdDripEmail = @IdDripEmail
		-- if a status is passed in, then only do the update when the status matches what was requested
		AND (
			@OnlyForStatus IS NULL
			OR ProcessStatus = @OnlyForStatus
			)

	-- get number of rows updated (if any)
	SET @campaignUpdateRowCount = @@ROWCOUNT

	DECLARE @Id INT = SCOPE_IDENTITY();

	EXEC usp_CRM_Redis_AddDripEmail @Id

	COMMIT TRANSACTION

	IF @campaignUpdateRowCount = 0
	BEGIN
		RAISERROR (
				N'Campaign was not updated'
				,16
				,1
				);

		RETURN
	END

	--Drip Workflow Email Completed  
	IF (
			@ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'Sent'
				)
			)
		AND EXISTS (
			SELECT *
			FROM dbo.Queue_DripEmail
			WHERE IdDripEmail = @IdDripEmail
				AND ISNULL(IdCampaign, 0) > 0
				AND ISNULL(IdDripMarketingWorkflowTask, 0) > 0
			)
	BEGIN
		UPDATE a
		SET Sequence = c.Sequence
		FROM dbo.Campaign_DripMarketing a
		INNER JOIN dbo.Queue_DripEmail b ON a.IdCampaign = b.IdCampaign
		INNER JOIN dbo.DripMarketingWorkflowTask c ON b.IdDripMarketingWorkflowTask = c.IdDripMarketingWorkflowTask
		WHERE b.IdDripEmail = @IdDripEmail
			AND c.Sequence > a.Sequence
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_UpdateDripEmailStatus
	TO [crm]