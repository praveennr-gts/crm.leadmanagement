SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetTaskStatus]
AS
BEGIN
	SELECT [IdTaskStatus]
		,[Name]
	FROM Configuration_TaskStatus
	WHERE Name <> 'Delete'
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetTaskStatus
	TO [crm]