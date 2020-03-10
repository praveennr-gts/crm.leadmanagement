SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateDripEmail') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateDripEmail
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateDripEmail] @IdDripEmail INT
	,@Subject VARCHAR(200) = NULL
	,@Body VARCHAR(MAX) = NULL
	,@ProcessStatus INT = NULL
AS
BEGIN
	UPDATE dbo.Queue_DripEmail
	SET Subject = ISNULL(@Subject, Subject)
		,Body = ISNULL(@Body, Body)
		,ProcessStatus = ISNULL(@ProcessStatus, ProcessStatus)
	WHERE IdDripEmail = @IdDripEmail
		AND ProcessStatus = (
			SELECT IdEmailProcessStatus
			FROM Configuration_EmailProcessStatus
			WHERE [NAME] = 'ReadyToProcess'
			)
		-- Only allow update scheduled emails
		-- Canceled / Processed Emails are not updatable
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateDripEmail
	TO [crm]