SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetUserTodayEmailSentCount @IdAppUserContext INT
AS
BEGIN
	SELECT SUM(ISNULL(a.TotalRecipientsCount, 0)) AS EmailSentCount
	FROM Queue_DripEmail a
	INNER JOIN Campaign b ON a.IdCampaign = b.IdCampaign
		AND b.IdCampaignType = 1000
	INNER JOIN AppUser c ON a.AuthenticationToken = c.AuthenticationToken
	INNER JOIN AppUser_Contexts d ON c.IdAppUser = d.IdAppUser
	WHERE d.IdAppUserContext = @IdAppUserContext
		AND a.ProcessStatus >= 0
		AND (
			(
				CONVERT(DATE, a.DateCreated) = CONVERT(DATE, GETDATE())
				AND a.ScheduledDateTime IS NULL
				)
			OR CONVERT(DATE, a.ScheduledDateTime) = CONVERT(DATE, GETDATE())
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetUserTodayEmailSentCount
	TO [crm]