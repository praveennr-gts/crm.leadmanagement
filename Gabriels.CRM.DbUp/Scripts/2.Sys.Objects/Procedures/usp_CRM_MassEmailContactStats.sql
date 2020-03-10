SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_MassEmailContactStats') IS NOT NULL
	DROP PROCEDURE usp_CRM_MassEmailContactStats
GO

CREATE PROCEDURE [dbo].[usp_CRM_MassEmailContactStats] @IdCampaign INT
	,@IdAppUser INT
	,@ClickThroughUrl VARCHAR(200) = NULL
	,@ValidationStatus INT = NULL
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
AS
BEGIN
	DECLARE @MaxAllowedRecords INT = 100

	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1);

	SELECT DISTINCT IdContact
	INTO #ClickThroughContacts
	FROM dbo.CampaignEmailImpressions a WITH (NOLOCK)
	INNER JOIN CampaignEmail b WITH (NOLOCK) ON a.IdCampaignEmail = b.IdCampaignEmail
	WHERE a.IdCampaign = @IdCampaign
		AND a.ValidationStatus = 10

	SELECT b.IdContact
		,ISNULL(c.Firstname,'')+' '+ISNULL(c.LastName,'') as Name
		,ce.Email
		,cp.Phone
		,CASE 
			WHEN ci.ValidationStatus = 1
				AND ctc.IdContact IS NOT NULL
				THEN 10
			ELSE ISNULL(ci.ValidationStatus, b.ValidationStatus)
			END AS ValidationStatus
		,b.IdCampaignEmail
		,b.IdCampaign
		,ISNULL(ci.ClickThroughURL, '') AS ClickThroughURL
		,Dense_Rank() OVER (
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN b.IdCampaignEmail
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN b.IdCampaignEmail
					END DESC
			) AS RowNumber
	INTO #Results
	FROM dbo.CampaignEmail b
	LEFT JOIN CampaignEmailImpressions ci ON b.IdCampaignEmail = ci.IdCampaignEmail
	LEFT JOIN dbo.Contact c ON b.IdContact = c.IdContact
	LEFT JOIN ContactEmails ce ON c.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp ON c.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	LEFT JOIN #ClickThroughContacts ctc ON b.IdContact = ctc.IdContact
	WHERE b.IdCampaign = @IdCampaign
		AND 1 = CASE 
			WHEN ISNULL(cast(@ValidationStatus AS VARCHAR), '') = ''
				THEN 1
			WHEN (
					@ValidationStatus IN (
						0
						,- 1
						,-100
						)
					AND b.ValidationStatus = @ValidationStatus
					)
				THEN 1
			WHEN (
					ISNULL(cast(@ValidationStatus AS VARCHAR), '') <> ''
					AND @ValidationStatus <> 0
					AND ci.ValidationStatus = @ValidationStatus
					)
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@ClickThroughUrl, '') = ''
				THEN 1
			WHEN ISNULL(@ClickThroughUrl, '') <> ''
				AND ci.ClickThroughURL = @ClickThroughUrl
				THEN 1
			ELSE 0
			END

	SELECT IdContact
		,Name
		,Email
		,Phone
		,ValidationStatus
		,IdCampaignEmail
		,IdCampaign
		,ClickThroughUrl AS 'ClickThroughUrl_$'
		,RowNumber
	FROM #Results WITH (NOLOCK)
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber;

	SELECT ISNULL(MAX(RowNumber), 0) AS TotalResults
	FROM #Results
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_MassEmailContactStats
	TO [crm]