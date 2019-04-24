SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_SaveDailyQuickLookEmailContent') IS NOT NULL
	DROP PROCEDURE usp_CRM_SaveDailyQuickLookEmailContent
GO

CREATE PROCEDURE [dbo].[usp_CRM_SaveDailyQuickLookEmailContent] @IdAccountGroup INT
	,@IdAccount INT
	,@Body VARCHAR(MAX)
AS
BEGIN
	DELETE
	FROM DailyQuickLookEmailBody
	WHERE convert(DATE, Dateadded) = convert(DATE, Getdate())

	INSERT INTO DailyQuickLookEmailBody (
		IdAccountGroup
		,IdAccount
		,Body
		,DateAdded
		)
	SELECT @IdAccountGroup
		,@IdAccount
		,@Body
		,GetDate()

	EXEC usp_CRM_ProcessDailyQuickLookEmail @IdAccountGroup = @IdAccountGroup
		,@IdAccount = @IdAccount
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveDailyQuickLookEmailContent
	TO [crm]