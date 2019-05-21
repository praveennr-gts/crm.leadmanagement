SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaignMassEmailById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaignMassEmailById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaignMassEmailById] @IdCampaign INT
AS
BEGIN
	SELECT c.IdCampaign
		,IdDripEmail
		,IdContacts
		,IdStatusGroups
		,
		--IdTagGroups,
		CASE 
			WHEN (IdTagGroups LIKE '%[A-Z][a-z]%')
				THEN IdTagGroups
			ELSE STUFF((
						SELECT ',' + B.NAME
						FROM dbo.Split(IdTagGroups, ',') A
						INNER JOIN Configuration_Tags B ON A.Value = B.IdTag
						FOR XML PATH('')
						), 1, 1, '')
			END AS IdTagGroups
		,IdLeadTypeGroups
		,ProcessStatus
		,ISNULL(CONVERT(VARCHAR, ScheduledDateTime, 20), '') AS ScheduledDateTime
		,c.DateCreated
		,c.NAME AS CampaignName
		,cm.PreviewEmailSubject AS CampaignEmailSubject
		,cm.PublicAccessToken AS CampaignPublicAccessToken
	FROM dbo.Queue_DripEmail x
	INNER JOIN dbo.Campaign c ON x.IdCampaign = c.IdCampaign
	INNER JOIN dbo.Campaign_MassEmail cm ON c.IdCampaign = cm.IdCampaign
	WHERE c.IdCampaign = @IdCampaign
		AND c.IdCampaignType = 1000
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignMassEmailById
	TO [crm]