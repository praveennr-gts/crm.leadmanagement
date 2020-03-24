SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_Auto_Deactivate_ListingSearch') IS NOT NULL
	DROP PROCEDURE usp_CRM_Auto_Deactivate_ListingSearch
GO

CREATE  PROCEDURE usp_CRM_Auto_Deactivate_ListingSearch
AS
BEGIN
	SELECT a.IdCampaign
	INTO #DeActivateCampaigns
	FROM ListingAlerts a
	LEFT JOIN Campaign_Leads b ON a.IdCampaign = b.IdCampaign
	WHERE b.IdCampaign IS NULL
		AND Active = 1

	UPDATE ListingAlerts
	SET Active = 0
	WHERE IdCampaign IN (
			- SELECT IdCampaign
			FROM #DeActivateCampaigns
			)

	INSERT INTO Log_Auto_Deactivate_ListingSearch (
		IdCampaign
		,DateDeActivated
		)
	SELECT IdCampaign
		,GetDate()
	FROM #DeActivateCampaigns
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_Auto_Deactivate_ListingSearch
	TO [crm]