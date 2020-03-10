SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_AgentBenchmarking') IS NOT NULL
	DROP PROCEDURE usp_Report_AgentBenchmarking
GO

CREATE PROCEDURE [dbo].[usp_Report_AgentBenchmarking] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
	,@Location VARCHAR(200) = NULL
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	DECLARE @Neighorhood VARCHAR(50) = NULL
		,@City VARCHAR(50) = NULL
		,@IdCount INT

	CREATE TABLE #CityNeighborhood (
		IdNo INT IDENTITY(1, 1)
		,Name VARCHAR(50)
		)

	INSERT INTO #CityNeighborhood (Name)
	SELECT Value
	FROM dbo.Split(@Location, ',')

	SELECT @IdCount = MAX(IdNo)
	FROM #CityNeighborhood

	IF @IdCount = 3
	BEGIN
		SELECT @City = Name
		FROM #CityNeighborhood
		WHERE IdNo = 1
	END
	ELSE IF @IdCount = 4
	BEGIN
		SELECT @Neighorhood = Name
		FROM #CityNeighborhood
		WHERE IdNo = 1

		SELECT @City = Name
		FROM #CityNeighborhood
		WHERE IdNo = 2
	END

	DECLARE @TotalSold INT
		,@TotalRent INT

	SELECT @TotalSold = COUNT(*)
	FROM [$ListingsLinkedServer$].CRM_Listings.dbo.DP_DouglasElliman_Listings WITH (NOLOCK)
	WHERE ListingStatus = 'Sold'
		AND addrneighborhood = ISNULL(@Neighorhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)

	SELECT @TotalRent = COUNT(*)
	FROM [$ListingsLinkedServer$].CRM_Listings.dbo.DP_DouglasElliman_Listings WITH (NOLOCK)
	WHERE ListingStatus = 'Rent'
		AND addrneighborhood = ISNULL(@Neighorhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)

	SELECT a.IdAgent
		,COUNT(*) AS count
	INTO #AgentListingCountTotal
	FROM [$ListingsLinkedServer$].crm_listings.dbo.DP_DouglasElliman_Listings a
	LEFT JOIN @IdAgent T ON a.IdAgent = T.Value
	WHERE (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND a.addrneighborhood = ISNULL(@Neighorhood, a.addrneighborhood)
		AND a.addrcity = ISNULL(@city, a.addrcity)
		AND a.ListingStatus = 'Available'
	GROUP BY a.IdAgent

	SELECT a.IdAgent
		,a.ListingStatus
		,COUNT(*) AS count
	INTO #AgentListingCount
	FROM [$ListingsLinkedServer$].crm_listings.dbo.DP_DouglasElliman_Listings a
	LEFT JOIN @IdAgent T ON a.IdAgent = T.Value
	WHERE (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND a.addrneighborhood = ISNULL(@Neighorhood, a.addrneighborhood)
		AND a.addrcity = ISNULL(@city, a.addrcity)
	GROUP BY a.IdAgent
		,a.ListingStatus

	SELECT a.IdAgent
		,AgentNameFirst + ' ' + AgentNameLast AS AgentName
		,b.count AS 'ActiveListings'
		,c.count AS 'SoldListings'
		,d.count AS 'RentListings'
	INTO #AgentListings
	FROM [$ListingsLinkedServer$].crm.dbo.Cache_Agent a WITH (NOLOCK)
	LEFT JOIN #AgentListingCount b ON a.Idagent = b.Idagent
		AND b.ListingStatus = 'Available'
	LEFT JOIN #AgentListingCount c ON a.Idagent = c.Idagent
		AND c.ListingStatus = 'Sold'
	LEFT JOIN #AgentListingCount d ON a.Idagent = d.Idagent
		AND d.ListingStatus = 'Rent'
	LEFT JOIN @IdAgent T ON a.IdAgent = T.Value
	WHERE IdWebsite = 526
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)

	SELECT DISTINCT A.IdAgent
		,c.IdRecord
	INTO #AgentInquiryListingCount
	FROM contact a WITH (NOLOCK)
	INNER JOIN lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdLead = c.IdLead
	LEFT JOIN @IdAgent T ON a.IdAgent = T.Value
	WHERE a.IdAccountGroup = 526
		AND ISNULL(a.Idagent, '') <> ''
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND c.DateCreated >= @StartDate
		AND c.DateCreated <= @EndDate

	SELECT A.IdAgent
		,COUNT(*) AS SoldCount
		,COUNT(*) / @TotalSold AS SoldRatio
	INTO #SoldRatio
	FROM #AgentInquiryListingCount a
	INNER JOIN [$ListingsLinkedServer$].crm_listings.dbo.DP_DouglasElliman_Listings b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
		AND b.ListingStatus = 'Sold'
		AND a.IdRecord = b.Idlisting
		AND addrneighborhood = ISNULL(@Neighorhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)
	GROUP BY A.IdAgent

	SELECT A.IdAgent
		,COUNT(*) AS SoldCount
		,COUNT(*) / @TotalRent AS RentRatio
	INTO #RentRatio
	FROM #AgentInquiryListingCount a
	INNER JOIN [$ListingsLinkedServer$].crm_listings.dbo.DP_DouglasElliman_Listings b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
		AND b.ListingStatus = 'Rent'
		AND a.IdRecord = b.Idlisting
		AND addrneighborhood = ISNULL(@Neighorhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)
	GROUP BY A.IdAgent

	SELECT A.IdAgent
		,b.ActivityType
		,COUNT(*) AS Count
	INTO #agentactivitycount
	FROM Cache_Agent a WITH (NOLOCK)
	INNER JOIN LeadActivity b WITH (NOLOCK) ON a.Idagent = b.IdAgent
	LEFT JOIN @IdAgent T ON a.IdAgent = T.Value
	WHERE a.IdWebsite = 526
		AND b.ActivityType IN (
			10
			,20
			,23
			,27
			)
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
	GROUP BY A.IdAgent
		,b.ActivityType

	SELECT a.IdAgent
		,AgentName
		,ActiveListings
		,SoldListings
		,RentListings
		,SoldRatio
		,RentRatio
		,d.Count AS EmailSent
		,e.count AS Called
		,f.count AS SMS
		,f.Count AS Appointment
		,SoldListings + (h.count * 0.75) AS 'ranking score'
	FROM #AgentListings a
	LEFT JOIN #SoldRatio b ON a.IdAgent = b.IdAgent
	LEFT JOIN #RentRatio c ON a.IdAgent = c.IdAgent
	LEFT JOIN #agentactivitycount d ON a.IdAgent = d.IdAgent
		AND d.ActivityType = 10
	LEFT JOIN #agentactivitycount e ON a.IdAgent = d.IdAgent
		AND e.ActivityType = 20
	LEFT JOIN #agentactivitycount f ON a.IdAgent = d.IdAgent
		AND f.ActivityType = 23
	LEFT JOIN #agentactivitycount g ON a.IdAgent = d.IdAgent
		AND g.ActivityType = 27
	LEFT JOIN #AgentListingCountTotal h ON a.IdAgent = h.IdAgent
	ORDER BY SoldListings + (h.count * 0.75) DESC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_AgentBenchmarking
	TO [crm]