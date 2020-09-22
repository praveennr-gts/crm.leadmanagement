SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaigns_MassEmail') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaigns_MassEmail
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaigns_MassEmail] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,-- IdAgent is uniquely identified under each IdAccountGroup
		@IdAgent NVARCHAR(50) = NULL
		,@IdAccount INT = NULL

	SELECT @IdAccountGroup = @IdAccountGroup
		,@IdAccount = @IdAccount
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT a.IdCampaign
		,a.ValidationStatus
		,COUNT(*) AS CNT
	INTO #T
	FROM dbo.CampaignEmail a
	INNER JOIN dbo.Campaign b ON a.IdCampaign = b.IdCampaign
	GROUP BY a.IdCampaign
		,a.ValidationStatus

	SELECT DISTINCT IdCampaign = a.IdCampaign
		,CampaignName = a.Name
		,DateCreated = a.DateCreated
		,CreatedBy = a.CreatedBy
		,EmailSent = ISNULL(c.CNT, 0) + ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0)
		,EmailOpened = ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0)
		,EmailClicked = ISNULL(e.CNT, 0)
		,EmailUnsubscribed = ISNULL(f.CNT, 0)
		,ScheduleStatus = CASE 
			WHEN q.ScheduledDateTime IS NOT NULL
				THEN 'Scheduled at ' + CONVERT(VARCHAR, q.ScheduledDateTime, 120)
			ELSE ''
			END
		,EmailBounced = ISNULL(g.CNT, 0)
	FROM dbo.Campaign a
	INNER JOIN dbo.AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
		AND b.IsDefault = 1
	LEFT JOIN #T c ON a.IdCampaign = c.IdCampaign
		AND c.ValidationStatus = 0
	LEFT JOIN #T d ON a.IdCampaign = d.IdCampaign
		AND d.ValidationStatus = 1
	LEFT JOIN #T e ON a.IdCampaign = e.IdCampaign
		AND e.ValidationStatus = 10
	LEFT JOIN #T f ON a.IdCampaign = f.IdCampaign
		AND f.ValidationStatus = - 1
	LEFT JOIN #T g ON a.IdCampaign = g.IdCampaign
		AND g.ValidationStatus = - 100
	LEFT JOIN dbo.Queue_DripEmail q ON a.IdCampaign = q.IdCampaign
		AND q.ProcessStatus = (
			SELECT IdEmailProcessStatus
			FROM Configuration_EmailProcessStatus
			WHERE [NAME] = 'Scheduled'
			)
	WHERE a.CreatedBy = ISNULL(@IdAgent, a.CreatedBy)
		AND b.IdAccountGroup = @IdAccountGroup
		AND (
			dbo.udf_CRM_GetPrimaryAccount(b.IdAccountGroup, b.IdAccount) = @IdAccount
			OR @IdAccount = 0
			)
		AND a.IdCampaignType = 1000
	ORDER BY a.DateCreated DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaigns_MassEmail
	TO [crm]