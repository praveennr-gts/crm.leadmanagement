SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetEmailTemplateGroup') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetEmailTemplateGroup
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetEmailTemplateGroup] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(50) = NULL
AS
BEGIN
	SELECT IdEmailTemplateGroup
		,Name
		,Description
	FROM dbo.EmailTemplateGroup
	WHERE Active = 'Y'
		AND (
			(
				IdAccount = @IdAccount
				AND IdAccountGroup = @IdAccountGroup
				)
			OR (
				IdAccount = 0
				AND IdAccountGroup = 0
				AND IdEmailTemplateGroup <> 200
				)
			OR IdAccountGroup = @IdAccountGroup
			OR (
				IdEmailTemplateGroup = 200
				AND @IdAccountGroup NOT IN (
					514
					,533
					)
				)
			OR (
				@IdAccountGroup = 10
				AND @IdAccount IN (
					517
					,3001
					)
				AND IdAccount = 83246
				)
			)
	ORDER BY Name
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEmailTemplateGroup
	TO [crm]