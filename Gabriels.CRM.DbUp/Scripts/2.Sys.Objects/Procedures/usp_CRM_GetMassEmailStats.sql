SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetMassEmailStats] @IdCampaign INT
AS
BEGIN
	SELECT NULL AS ValidationStatus
		,Count(*) AS 'ImpressionCount'
		,Count(*) AS 'Count'
	FROM dbo.CampaignEmail WITH (NOLOCK)
	WHERE IdCampaign = @IdCampaign
	AND ISNULL(DateSent,'') <> ''
	
	UNION
	
	SELECT ValidationStatus AS ValidationStatus
		,Count(*) AS 'ImpressionCount'
		,Count(*) AS 'Count'
	FROM dbo.CampaignEmail WITH (NOLOCK)
	WHERE IdCampaign = @IdCampaign
		AND ValidationStatus <= 0
		AND ISNULL(DateSent,'') <> ''
	GROUP BY ValidationStatus
	
	UNION
	
	SELECT a.IdValidationStatus AS 'ValidationStatus'
		,ISNULL(b.NoOfCount, 0) AS 'ImpressionCount'
		,ISNULL(b.ContactCount, 0) AS 'Count'
	FROM dbo.CampaignEmailStatus a WITH (NOLOCK)
	LEFT JOIN (
		SELECT ValidationStatus
			,Count(*) AS NoOfCount
			,count(DISTINCT IdCampaignEmail) AS 'ContactCount'
		FROM dbo.CampaignEmailImpressions WITH (NOLOCK)
		WHERE IdCampaign = @IdCampaign
		GROUP BY ValidationStatus
		) b ON a.IdValidationStatus = b.ValidationStatus
	WHERE ISNULL(a.IdValidationStatus, 0) > 0
	AND ISNULL(a.IdValidationStatus, 0) <> 2

	UNION

	SELECT 2 AS ValidationStatus
		,Count(*) AS 'ImpressionCount'
		,Count(*) AS 'Count'
	FROM dbo.CampaignEmail WITH (NOLOCK)
	WHERE IdCampaign = @IdCampaign
	AND ISNULL(DateSent,'') = ''

END
GO
GRANT EXEC
	ON [usp_CRM_GetMassEmailStats]
	TO CRM