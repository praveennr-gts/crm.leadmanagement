SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_RemoveDEMyEllimanTag_FromContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_RemoveDEMyEllimanTag_FromContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_RemoveDEMyEllimanTag_FromContact] @IdDripEmail INT = NULL
AS
BEGIN
	DECLARE @DripIds AS TABLE (IdDripEmail INT)

	INSERT INTO @DripIds
	SELECT IdDripEmail
	FROM Queue_DripEmail
	WHERE ',' + IdTagGroups + ',' LIKE '%,65171,%'
		AND ProcessStatus = 1
		AND (
			(
				(DateCreated > DATEADD(day, - 7, convert(DATE, GETDATE())))
				AND ScheduledDateTime IS NULL
				)
			OR ScheduledDateTime > DATEADD(day, - 7, convert(DATE, GETDATE()))
			)
	
	UNION
	
	SELECT @IdDripEmail

	SELECT a.IdContact
	INTO #MyEllimanTagContacts
	FROM ContactTag a
	INNER JOIN CampaignEmail b ON a.IdContact = b.IdContact
	INNER JOIN @DripIds c ON b.IdDripEmail = c.IdDripEmail

	UPDATE a
	SET a.Active = 0
	FROM ContactTag a
	INNER JOIN #MyEllimanTagContacts b ON a.IdContact = b.IdContact
	WHERE a.IdTag = 65171

	INSERT INTO ContactChangeLogs (
		IdContact
		,Action
		,IsProcessed
		,Source
		,DateCreated
		)
	SELECT IdContact
		,'update'
		,0
		,'usp_CRM_RemoveDEMyEllimanTag_FromContact'
		,GETDATE()
	FROM #MyEllimanTagContacts
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RemoveDEMyEllimanTag_FromContact
	TO [crm]