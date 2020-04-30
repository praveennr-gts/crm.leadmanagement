SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_LogTemplateEvent') IS NOT NULL
	DROP PROCEDURE usp_Report_LogTemplateEvent
GO

CREATE PROCEDURE usp_Report_LogTemplateEvent @IdEventType INT
	,@IdTemplate INT
	,@IdAppUserContext INT
AS
BEGIN
	INSERT INTO Events_Templates (
		IdEventType
		,IdTemplate
		,IdAppUser
		,DateCreated
		)
	SELECT @IdEventType
		,@IdTemplate
		,IdAppUser
		,Getdate()
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext
END

GO

GRANT EXEC
	ON [dbo].usp_Report_LogTemplateEvent
	TO [crm]