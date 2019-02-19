SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_AgentBenchmarking_Ranking') IS NOT NULL
	DROP PROCEDURE usp_Report_AgentBenchmarking_Ranking
GO

CREATE PROCEDURE [dbo].[usp_Report_AgentBenchmarking_Ranking] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(50) = NULL
	,@Zip VARCHAR(20) = NULL
	,@Neighborhood VARCHAR(50) = NULL
	,@City VARCHAR(50) = NULL
	,@StateAbbr VARCHAR(20) = NULL
	,@CountryAbbr VARCHAR(20) = NULL
	,@NumberOfResults INT = 50
AS
BEGIN
	SELECT IdAgent
		,COUNT(*) AS count
	INTO #AgentListingCountTotal
	FROM  [$ListingsDatabase$].dbo.DP_DouglasElliman_Listings
	WHERE Idagent = ISNULL(@IdAgent, Idagent)
		AND addrneighborhood = ISNULL(@Neighborhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)
		AND Zip = ISNULL(@Zip, Zip)
		AND StateAbbr = ISNULL(@StateAbbr, StateAbbr)
		AND CountryAbbr = ISNULL(@CountryAbbr, CountryAbbr)
		AND ListingStatus = 'Available'
	GROUP BY IdAgent

	SELECT IdAgent
		,ListingStatus
		,COUNT(*) AS count
	INTO #AgentListingCount
	FROM  [$ListingsDatabase$].dbo.DP_DouglasElliman_Listings
	WHERE Idagent = ISNULL(@IdAgent, Idagent)
		AND addrneighborhood = ISNULL(@Neighborhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)
		AND Zip = ISNULL(@Zip, Zip)
		AND StateAbbr = ISNULL(@StateAbbr, StateAbbr)
		AND CountryAbbr = ISNULL(@CountryAbbr, CountryAbbr)
		AND ListingStatus = 'Sold'
	GROUP BY IdAgent
		,ListingStatus

	SELECT a.IdAgent
		,AgentNameFirst + ' ' + AgentNameLast AS AgentName
		,c.count AS 'SoldListings'
	INTO #AgentListings
	FROM dbo.Cache_Agent a WITH (NOLOCK)
	LEFT JOIN #AgentListingCount c ON a.Idagent = c.Idagent
		AND c.ListingStatus = 'Sold'
	WHERE IdWebsite = 526
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)

	SELECT TOP (@NumberOfResults) a.IdAgent
		,AgentName
		,ISNULL(SoldListings, 0) + (ISNULL(h.count, 0) * 0.75) AS 'ranking score'
	FROM #AgentListings a
	INNER JOIN #AgentListingCountTotal h ON a.IdAgent = h.IdAgent
	INNER JOIN AppUser ap ON a.IdAgent = ap.IdRecord
		AND Active = 'Y'
		AND ap.IdAccountGroup = 526
	ORDER BY ISNULL(SoldListings, 0) + (ISNULL(h.count, 0) * 0.75) DESC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_AgentBenchmarking_Ranking
	TO [crm]