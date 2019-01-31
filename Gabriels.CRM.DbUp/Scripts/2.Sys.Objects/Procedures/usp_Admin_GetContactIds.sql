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
	DECLARE @LeadAssignDetails TABLE (
		IdLead INT
		,logdate DATETIME
		)

	INSERT INTO @LeadAssignDetails (
		IdLead
		,logdate
		)
	SELECT IdLead
		,max(DateCreated) AS 'logdate'
	FROM LeadActivity WITH (NOLOCK)
	WHERE ActivityType = 1
	GROUP BY IdLead

	SELECT DISTINCT a.IdContact
	FROM Lead a
	INNER JOIN @LeadAssignDetails b ON a.IdLead = b.IdLead
	WHERE a.IdContact IS NOT NULL
END
GO

GRANT EXEC
	ON [dbo].usp_Admin_GetContactIds
	TO [crm]