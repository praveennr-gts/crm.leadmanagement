SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteCrossMarketingTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteCrossMarketingTemplate
GO

CREATE PROCEDURE usp_CRM_DeleteCrossMarketingTemplate @IdAppUserContext INT
	,@IdTemplate INT
AS
BEGIN
	IF dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'set-cross-marketing-templates') = 1
	BEGIN
		DELETE
		FROM Template
		WHERE IdTemplate = @IdTemplate
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteCrossMarketingTemplate
	TO [crm]