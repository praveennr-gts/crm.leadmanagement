SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetTaskById] @IdAppUserContext INT
	,@IdTask INT
AS
BEGIN
	SELECT IdTask
		,A.IdContact
		,Subject
		,Notes
		,ISNULL(B.FirstName, '') + ' ' + ISNULL(B.LastName, '') AS ContactName
		,DueDate
		,IdTaskPriority
		,IdTaskStatus
		,TaskCompletedDate
	FROM Task A
	LEFT JOIN Contact B ON A.IdContact = B.IdContact
		AND B.Active = 1
	WHERE A.IdAppUserContext = @IdAppUserContext
		AND A.IdTask = @IdTask
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTaskById
	TO [crm]