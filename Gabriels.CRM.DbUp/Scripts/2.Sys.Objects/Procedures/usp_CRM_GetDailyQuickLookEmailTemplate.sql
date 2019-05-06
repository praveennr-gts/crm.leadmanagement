SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDailyQuickLookEmailTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDailyQuickLookEmailTemplate
GO

CREATE PROCEDURE usp_CRM_GetDailyQuickLookEmailTemplate @IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	SELECT IdAccountGroup
		,IdAccount
		,Body
	FROM dbo.EmailTemplate a
	INNER JOIN EmailTemplateType b ON a.IdEmailTemplateType = b.IdEmailTemplateType
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR a.IdAccount = 0
			)
		AND b.NAME = 'Daily Quick Look Template'
		AND a.Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDailyQuickLookEmailTemplate
	TO [crm]