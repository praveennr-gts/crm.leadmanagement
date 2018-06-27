SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_AgentBenchmarking_Ranking') IS NOT NULL
	DROP PROCEDURE usp_Report_AgentBenchmarking_Ranking
GO

CREATE PROCEDURE [dbo].[usp_Report_AgentBenchmarking_Ranking]-- 10,537,1,'2018-06-01','2018-06-14',NULL,'Oceanfront,Miami Beach,asfdfdf,dfdff'
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAgent VARCHAR(50) = NULL,
	@Location VARCHAR(200) = NULL,
	@NumberOfResults INT = 50
AS
BEGIN

	DECLARE	@Neighorhood VARCHAR(50) = NULL,
			@City VARCHAR(50) = NULL,
			@IdCount INT

	CREATE TABLE #CityNeighborhood (
		IdNo INT IDENTITY (1, 1),
		Name VARCHAR(50)
	)

	INSERT INTO #CityNeighborhood (Name)
		SELECT
			[Value]
		FROM dbo.Split(@Location, ',')

	SELECT
		@IdCount = MAX(IdNo)
	FROM #CityNeighborhood

	IF @IdCount = 3
	BEGIN
		SELECT
			@City = Name
		FROM #CityNeighborhood
		WHERE IdNo = 1
	END
	ELSE IF @IdCount = 4
	BEGIN
		SELECT
			@Neighorhood = Name
		FROM #CityNeighborhood
		WHERE IdNo = 1

		SELECT
			@City = Name
		FROM #CityNeighborhood
		WHERE IdNo = 2
	END




	DECLARE	@TotalSold INT,
			@TotalRent INT

	SELECT
		@TotalSold = COUNT(*)
	FROM [172.20.21.21].CRM_Listings.dbo.DP_DouglasElliman_Listings WITH (NOLOCK)
	WHERE ListingStatus = 'Sold'
		AND addrneighborhood = ISNULL(@Neighorhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)

	SELECT
		@TotalRent = COUNT(*)
	FROM [172.20.21.21].CRM_Listings.dbo.DP_DouglasElliman_Listings WITH (NOLOCK)
	WHERE ListingStatus = 'Rent'
		AND addrneighborhood = ISNULL(@Neighorhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)

	SELECT
		IdAgent,
		COUNT(*) AS count
	INTO #AgentListingCountTotal
	FROM [172.20.21.21].crm_listings.dbo.DP_DouglasElliman_Listings
	WHERE Idagent = ISNULL(@IdAgent, Idagent)
		AND addrneighborhood = ISNULL(@Neighorhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)
		AND ListingStatus = 'Available'
	GROUP BY IdAgent


	SELECT
		IdAgent,
		ListingStatus,
		COUNT(*) AS count
	INTO #AgentListingCount
	FROM [172.20.21.21].crm_listings.dbo.DP_DouglasElliman_Listings
	WHERE Idagent = ISNULL(@IdAgent, Idagent)
		AND addrneighborhood = ISNULL(@Neighorhood, addrneighborhood)
		AND addrcity = ISNULL(@city, addrcity)
	GROUP BY	IdAgent,
				ListingStatus



	SELECT
		a.IdAgent,
		AgentNameFirst + ' ' + AgentNameLast AS AgentName,
		b.count AS 'ActiveListings',
		c.count AS 'SoldListings',
		d.count AS 'RentListings' 
	INTO #AgentListings
	FROM [172.20.21.21].crm.dbo.Cache_Agent a WITH (NOLOCK)
		LEFT JOIN #AgentListingCount b
			ON a.Idagent = b.Idagent
			AND b.ListingStatus = 'Available'
		LEFT JOIN #AgentListingCount c
			ON a.Idagent = c.Idagent
			AND c.ListingStatus = 'Sold'
		LEFT JOIN #AgentListingCount d
			ON a.Idagent = d.Idagent
			AND d.ListingStatus = 'Rent'
	WHERE IdWebsite = 526
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)



	SELECT TOP (@NumberOfResults)
		a.IdAgent,
		AgentName,
		SoldListings + (h.count * 0.75) AS 'ranking score'
	FROM #AgentListings a
		LEFT JOIN #AgentListingCountTotal h
			ON a.IdAgent = h.IdAgent
	ORDER BY SoldListings + (h.count * 0.75) DESC


END

GO

GRANT EXEC ON [dbo].usp_Report_AgentBenchmarking_Ranking TO [crm]