SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetTaskPriority]
AS
BEGIN
	SELECT [IdTaskPriority] AS [Key]
		,[Name] AS [Value]
	FROM Configuration_TaskPriority
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetTaskPriority
	TO [crm]