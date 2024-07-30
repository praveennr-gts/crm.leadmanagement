SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_ProcessPropertyWebsite_CanceledSubscriptions]
AS
BEGIN
		;

	WITH cte
	AS (
		SELECT DISTINCT TOP 5 IdPropertyWebsite
			,IdListing
			,SubscriptionId
			,IdRequest
			,DateCreated
			,ProcessStatus
			,RetryStatus
			,IsCanceled
		FROM PropertyWebsite_CancelSubscription
		WHERE (
				ProcessStatus = 0
				OR (
					ProcessStatus = - 1
					AND RetryStatus <= 5
					)
				OR Iscanceled = 0
				)
		)
	SELECT *
	INTO #temp
	FROM CTE

	UPDATE PropertyWebsite_CancelSubscription
	SET RetryStatus = a.RetryStatus + 1
	FROM PropertyWebsite_CancelSubscription a
	INNER JOIN #temp b ON a.IdListing = b.Idlisting
		AND a.SubscriptionId = b.SubscriptionId
	WHERE a.ProcessStatus = - 1

	UPDATE #temp
	SET RetryStatus = RetryStatus + 1
	WHERE ProcessStatus = - 1

	SELECT *
	FROM #temp
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ProcessPropertyWebsite_CanceledSubscriptions
	TO [crm]