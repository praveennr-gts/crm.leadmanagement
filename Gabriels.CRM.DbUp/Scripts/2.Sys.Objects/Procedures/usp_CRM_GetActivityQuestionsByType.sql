SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetActivityQuestionsByType') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetActivityQuestionsByType
GO

CREATE PROCEDURE usp_CRM_GetActivityQuestionsByType @ActivityType INT
AS
BEGIN
	SELECT *
	FROM ActivityType_Questions
	WHERE ActivityType = @ActivityType
		AND [Enabled] = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetActivityQuestionsByType
	TO [crm]