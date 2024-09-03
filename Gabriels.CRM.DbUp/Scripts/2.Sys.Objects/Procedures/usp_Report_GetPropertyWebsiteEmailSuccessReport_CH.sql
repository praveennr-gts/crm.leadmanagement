SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetPropertyWebsiteEmailSuccessReport_CH] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
AS
BEGIN
	IF ISNULL(@EndDate, '') = ''
		OR @StartDate = @EndDate
		SET @EndDate = DATEADD(ms, - 2, DATEADD(dd, 1, DATEDIFF(dd, 0, @StartDate)))
	SET @EndDate = DATEADD(ms, - 2, DATEADD(dd, 1, DATEDIFF(dd, 0, @EndDate)))

	--SELECT DATEADD(ms, -2, DATEADD(dd, 1, DATEDIFF(dd, 0, GetDate())))
	SELECT ProcessedDate
		,IdListing
		,EmailSent
		,FollowUp
		,Idcampaign
		,FollowUpEmailSentTime
		,FollowUpIdCampaign
	INTO #Email1
	FROM (
		SELECT ProcessedDate
			,IdListing
			,EmailSent
			,FollowUp
			,Idcampaign
			,FollowUpEmailSentTime
			,FollowUpIdCampaign
		FROM Archive_CH_AgentsNewListings_Log
		WHERE ProcessedDate > = @StartDate
			AND ProcessedDate < = @EndDate
			AND Idcampaign > 0
		
		UNION ALL
		
		SELECT ProcessedDate
			,IdListing
			,EmailSent
			,0 AS FollowUp
			,Idcampaign
			,NULL AS FollowUpEmailSentTime
			,NULL AS FollowUpIdCampaign
		FROM Cache_CH_AgentsNewListings
		WHERE ProcessedDate > = @StartDate
			AND ProcessedDate < = @EndDate
			AND Idcampaign > 0
		) dd

	DECLARE @Email1TotalSent DECIMAL(10, 2)
		,@Email1OpenRate DECIMAL(10, 2)
		,@Email1OpenRatePercent DECIMAL(5, 2)
		,@Email1ClickRate DECIMAL(10, 2)
		,@Email1ClickRatePercent DECIMAL(5, 2)
		,@Email1Unsubscribe INT
		,@Email1PurchaseRate DECIMAL(10, 2)
		,@Email1PurchaseRatePercent DECIMAL(5, 2)
		,@Email1OnlySentCount DECIMAL(10, 2)

	SELECT @Email1TotalSent = COUNT(1)
	FROM #Email1

	SELECT @Email1OpenRate = COUNT(1)
	FROM #Email1 a
	INNER JOIN CampaignEmail b ON a.IdCampaign = b.IdCampaign
	WHERE b.ValidationStatus <> 0

	IF @Email1TotalSent <> 0
		SET @Email1OpenRatePercent = @Email1OpenRate / @Email1TotalSent * 100
	ELSE
		SET @Email1OpenRatePercent = 0

	SELECT @Email1ClickRate = COUNT(DISTINCT b.IdCampaignEmail)
	FROM #Email1 a
	INNER JOIN CampaignEmailImpressions b ON a.IdCampaign = b.IdCampaign
	WHERE b.ValidationStatus = 10

	IF @Email1TotalSent <> 0
		SET @Email1ClickRatePercent = @Email1ClickRate / @Email1TotalSent * 100
	ELSE
		SET @Email1ClickRatePercent = 0

	SELECT @Email1Unsubscribe = COUNT(1)
	FROM #Email1 a
	INNER JOIN CampaignEmail b ON a.IdCampaign = b.IdCampaign
	WHERE b.ValidationStatus = - 1

	SELECT @Email1PurchaseRate = COUNT(1)
	FROM #Email1 a
	INNER JOIN Listing_PropertyWebsite b ON a.IdListing = b.IdListing
	WHERE ISNULL(a.FollowUpIdCampaign, 0) <= 0
		AND b.ProcessStatus = 1

	SELECT @Email1OnlySentCount = COUNT(1)
	FROM #Email1
	WHERE IdCampaign > 0
		AND ISNULL(FollowUpIdCampaign, 0) <= 0

	IF @Email1OnlySentCount <> 0
		SET @Email1PurchaseRatePercent = @Email1PurchaseRate / @Email1OnlySentCount * 100
	ELSE
		SET @Email1PurchaseRatePercent = 0

	DECLARE @Email2TotalSent DECIMAL(10, 2)
		,@Email2OpenRate DECIMAL(10, 2)
		,@Email2OpenRatePercent DECIMAL(5, 2)
		,@Email2ClickRate DECIMAL(10, 2)
		,@Email2ClickRatePercent DECIMAL(5, 2)
		,@Email2Unsubscribe INT
		,@Email2PurchaseRate DECIMAL(10, 2)
		,@Email2PurchaseRatePercent DECIMAL(5, 2)
		,@Email2OnlySentCount DECIMAL(10, 2)

	SELECT ProcessedDate
		,IdListing
		,EmailSent
		,FollowUp
		,Idcampaign
		,FollowUpEmailSentTime
		,FollowUpIdCampaign
	INTO #Email2
	FROM Archive_CH_AgentsNewListings_Log
	WHERE FollowUpEmailSentTime > = @StartDate
		AND FollowUpEmailSentTime < = @EndDate
		AND FollowUpIdCampaign > 0

	SELECT @Email2TotalSent = COUNT(1)
	FROM #Email2

	SELECT @Email2OpenRate = COUNT(1)
	FROM #Email2 a
	INNER JOIN CampaignEmail b ON a.FollowUpIdCampaign = b.IdCampaign
	WHERE b.ValidationStatus <> 0

	IF @Email2TotalSent <> 0
		SET @Email2OpenRatePercent = @Email2OpenRate / @Email2TotalSent * 100
	ELSE
		SET @Email2OpenRatePercent = 0

	SELECT @Email2ClickRate = COUNT(DISTINCT b.IdCampaignEmail)
	FROM #Email2 a
	INNER JOIN CampaignEmailImpressions b ON a.FollowUpIdCampaign = b.IdCampaign
	WHERE b.ValidationStatus = 10

	IF @Email2TotalSent <> 0
		SET @Email2ClickRatePercent = @Email2ClickRate / @Email2TotalSent * 100
	ELSE
		SET @Email2ClickRatePercent = 0

	SELECT @Email2Unsubscribe = COUNT(1)
	FROM #Email2 a
	INNER JOIN CampaignEmail b ON a.FollowUpIdCampaign = b.IdCampaign
	WHERE b.ValidationStatus = - 1

	SELECT @Email2PurchaseRate = COUNT(1)
	FROM #Email2 a
	INNER JOIN Listing_PropertyWebsite b ON a.IdListing = b.IdListing
	WHERE ISNULL(a.FollowUpIdCampaign, 0) > 0
		AND b.ProcessStatus = 1

	SELECT @Email2OnlySentCount = COUNT(1)
	FROM #Email2
	WHERE FollowUpIdCampaign > 0

	IF @Email2OnlySentCount <> 0
		SET @Email2PurchaseRatePercent = @Email2PurchaseRate / @Email2OnlySentCount * 100
	ELSE
		SET @Email2PurchaseRatePercent = 0

	DECLARE @TotalSent DECIMAL(10, 2)
		,@TotalOpenRate DECIMAL(10, 2)
		,@TotalOpenRatePercent DECIMAL(5, 2)
		,@TotalClickRate DECIMAL(10, 2)
		,@TotalClickRatePercent DECIMAL(5, 2)
		,@TotalUnsubscribe INT
		,@TotalPurchaseRate DECIMAL(10, 2)
		,@TotalPurchaseRatePercent DECIMAL(5, 2)

	SELECT @TotalSent = @Email2TotalSent + @Email1TotalSent

	SELECT @TotalOpenRate = @Email2OpenRate + @Email1OpenRate

	SET @TotalOpenRatePercent = @TotalOpenRate / @TotalSent * 100

	SELECT @TotalClickRate = @Email2ClickRate + @Email1ClickRate

	SET @TotalClickRatePercent = @TotalClickRate / @TotalSent * 100

	SELECT @TotalUnsubscribe = @Email2Unsubscribe + @Email1Unsubscribe

	SELECT @TotalPurchaseRate = @Email2PurchaseRate + @Email1PurchaseRate

	SET @TotalPurchaseRatePercent = @TotalPurchaseRate / @TotalSent * 100

	SELECT Convert(INT, @Email1TotalSent) AS 'Email1 Total Sent'
		,CONVERT(VARCHAR, @Email1OpenRatePercent) + ' %' AS 'Email1 Open Rate'
		,CONVERT(VARCHAR, @Email1ClickRatePercent) + ' %' AS 'Email1 Click Rate'
		,@Email1Unsubscribe AS 'Email1 Unsubscribe'
		,CONVERT(VARCHAR, @Email1PurchaseRatePercent) + ' %' AS 'Email1 Purchase Rate'
		,Convert(INT, @Email2TotalSent) AS 'Email2 Total Sent'
		,CONVERT(VARCHAR, @Email2OpenRatePercent) + ' %' AS 'Email2 Open Rate'
		,CONVERT(VARCHAR, @Email2ClickRatePercent) + ' %' AS 'Email2 Click Rate'
		,@Email2Unsubscribe AS 'Email2 Unsubscribe'
		,CONVERT(VARCHAR, @Email2PurchaseRatePercent) + ' %' AS 'Email2 Purchase Rate'
		,Convert(INT, @TotalSent) AS 'Total Sent'
		,CONVERT(VARCHAR, @TotalOpenRatePercent) + ' %' AS 'Total Open Rate'
		,CONVERT(VARCHAR, @TotalClickRatePercent) + ' %' AS 'Total Click Rate'
		,@TotalUnsubscribe AS 'Total Unsubscribe'
		,CONVERT(VARCHAR, @TotalPurchaseRatePercent) + ' %' AS 'Total Purchase Rate'
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetPropertyWebsiteEmailSuccessReport_CH
	TO [crm]