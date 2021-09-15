SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateEventTemplateAssociation]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdEventType INT,
	@IdEmailTemplate INT
AS
BEGIN	
	DELETE FROM dbo.EventTemplateAssociation 
		WHERE IdAccountGroup = @IdAccountGroup 
			AND IdAccount = @IdAccount
			AND IdEventType = @IdEventType
	
	INSERT INTO dbo.EventTemplateAssociation
		(IdAccount
		,IdAccountGroup
		,IdEventType
		,IdEmailTemplate)
	VALUES  
		(@IdAccount
		,@IdAccountGroup
		,@IdEventType
		,@IdEmailTemplate)
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_CreateEventTemplateAssociation]
	TO [crm]