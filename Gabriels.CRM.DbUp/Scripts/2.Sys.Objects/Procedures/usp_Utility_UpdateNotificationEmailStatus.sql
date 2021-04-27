SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_UpdateNotificationEmailStatus] @IdNotificationEmail INT
	,@ProcessStatus INT
AS
BEGIN
	DECLARE @RetryCounter INT = 0

	RETRY:

	BEGIN TRY
		UPDATE Queue_EmailNotification
		SET ProcessStatus = CASE 
				WHEN IdNotificationType = 10
					THEN ProcessStatus + @ProcessStatus --Bitwise Operation for Listing Showing Notifications
				ELSE @ProcessStatus
				END
		WHERE IdNotificationEmail = @IdNotificationEmail
	END TRY

	BEGIN CATCH
		IF ERROR_NUMBER() = 1205
			AND @RetryCounter < 2
		BEGIN
			SET @RetryCounter = @RetryCounter + 1

			WAITFOR DELAY '00:00:02:00'

			GOTO RETRY
		END
		ELSE
		BEGIN
			DECLARE @ErrorMessage VARCHAR(4000)
				,@ErrorSeverity INT
				,@ErrorState INT;

			SELECT @ErrorMessage = ERROR_MESSAGE()
				,@ErrorSeverity = ERROR_SEVERITY()
				,@ErrorState = ERROR_STATE();

			RAISERROR (
					@ErrorMessage
					,@ErrorSeverity
					,@ErrorState
					)
		END
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_UpdateNotificationEmailStatus
	TO [crm]