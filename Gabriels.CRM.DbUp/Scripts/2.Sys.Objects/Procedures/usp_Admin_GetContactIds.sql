SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_GetContactIds') IS NOT NULL
	DROP PROCEDURE usp_Admin_GetContactIds
GO

CREATE PROCEDURE [dbo].[usp_Admin_GetContactIds] @PageNumber INT = 1
	,@RecordsPerPage INT = 100
AS
BEGIN
	SELECT IdContact
	FROM (
		SELECT ROW_NUMBER() OVER (
				ORDER BY IdContact DESC
				) AS RowNumber
			,*
		FROM Contact
		WHERE Active = 1
		) AS RowConstrainedResult
	WHERE RowNumber > (@PageNumber - 1) * @RecordsPerPage
		AND RowNumber <= @PageNumber * @RecordsPerPage
	ORDER BY RowNumber
END
GO

GRANT EXEC
	ON [dbo].usp_Admin_GetContactIds
	TO [crm]