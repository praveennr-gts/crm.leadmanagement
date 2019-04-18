SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_SaveDailyQuickLookEmailContent') IS NOT NULL
	DROP PROCEDURE usp_CRM_SaveDailyQuickLookEmailContent
GO

CREATE PROCEDURE usp_CRM_SaveDailyQuickLookEmailContent @IdAccountGroup INT
	,@IdAccount INT
	,@Body VARCHAR(MAX)
AS
BEGIN
	INSERT INTO DailyQuickLookEmailBody (
		IdAccountGroup
		,IdAccount
		,Body
		)
	SELECT @IdAccountGroup
		,@IdAccount
		,@Body

	EXEC usp_CRM_ProcessDailyQuickLookEmail @IdAccountGroup = @IdAccountGroup
		,@IdAccount = @IdAccount
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveDailyQuickLookEmailContent
	TO [crm]