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

	DECLARE @EmailSent BIT = 0, @PartialProcessStatus INT 

	SELECT @PartialProcessStatus = IdEmailProcessStatus FROM Configuration_EmailProcessStatus WITH(NOLOCK) WHERE [Name] = 'PartiallySent'

	IF EXISTS(SELECT TOP 1 1 FROM CampaignEmail WITH(NOLOCK) WHERE IdCampaign = @IdCampaign)
	SET @EmailSent = 1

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
		,CASE WHEN ProcessStatus IN(-1,2) AND @EmailSent = 1 THEN @PartialProcessStatus ELSE ProcessStatus END ProcessStatus
		,ISNULL(CONVERT(VARCHAR, ScheduledDateTime, 20), '') AS ScheduledDateTime
		,c.DateCreated
		,c.NAME AS CampaignName
		,cm.PreviewEmailSubject AS CampaignEmailSubject
		,cm.PublicAccessToken AS CampaignPublicAccessToken
	FROM dbo.Queue_DripEmail x WITH(NOLOCK)
	INNER JOIN dbo.Campaign c WITH(NOLOCK) ON x.IdCampaign = c.IdCampaign
	INNER JOIN dbo.Campaign_MassEmail cm WITH(NOLOCK) ON c.IdCampaign = cm.IdCampaign
	WHERE c.IdCampaign = @IdCampaign
		AND c.IdCampaignType = 1000
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignMassEmailById
	TO [crm]