SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetTask] @IdAppUserContext INT
	,@IdTaskStatus INT = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 1
	,@RecordCount INT = 5
AS
BEGIN
	DECLARE @DeletedStatus INT = NULL

	SELECT @DeletedStatus = IdTaskStatus
	FROM Configuration_TaskStatus
	WHERE Name = 'Delete'

	SELECT IdTask
		,A.IdContact
		,Subject
		,Notes
		,ISNULL(B.FirstName, '') + ' ' + ISNULL(B.LastName, '') AS ContactName
		,DueDate
		,IdTaskPriority
		,IdTaskStatus
		,TaskCompletedDate
	INTO #FinalData
	FROM Task A
	LEFT JOIN Contact B ON A.IdContact = B.IdContact
		AND B.Active = 1
	WHERE A.IdAppUserContext = @IdAppUserContext
		AND (
			ISNULL(@IdTaskStatus, '') = ''
			OR (
				ISNULL(@IdTaskStatus, '') <> ''
				AND A.IdTaskStatus = @IdTaskStatus
				)
			)
		AND A.IdTaskStatus <> @DeletedStatus

	SELECT TOP (@RecordCount) *
	FROM #FinalData
	ORDER BY CASE 
			WHEN @OrderAscending = 1
				THEN CASE 
						WHEN @OrderBy = 'DueDate'
							THEN DueDate
						ELSE IdTaskStatus
						END
			END ASC
		,CASE 
			WHEN @OrderAscending = 0
				THEN CASE 
						WHEN @OrderBy = 'DueDate'
							THEN DueDate
						ELSE IdTaskStatus
						END
			END DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTask
	TO [crm]