SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetEnterListingsByIdListingStatus] @IdAppuserContext INT
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@SearchKey VARCHAR(128) = NULL
	,@SearchValue VARCHAR(128) = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
	,@IdListingStatus INT = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAgent VARCHAR(100)
		,@MaxAllowedRecords INT = 100
		,@CountOfRecords INT

	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1);

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType > 2
				THEN ''
			ELSE IdAgent
			END
	FROM dbo.[vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	--- Get All PropertyTypes  
	SELECT Code
		,Title
	INTO #PropertyTypes
	FROM CRM_AffinityData.dbo.Switchboard WITH (NOLOCK)
	WHERE IdType IN (
			SELECT Code
			FROM CRM_AffinityData.dbo.Switchboard
			WHERE title = 'PropertyType'
			)

	---Get All Passing User Listings  
	SELECT DISTINCT a.IdListing
		,b.ListingType
	INTO #TEMP
	FROM dbo.[EnterListings_ManuallyEntered] a WITH (NOLOCK)
	LEFT JOIN [Configuration_EnterListings_ListingTypes] b WITH (NOLOCK) ON a.IdListingType = b.Code
	WHERE a.IdAppuserContext = @IdAppuserContext
		AND a.IsDeleted = 0

	---Get the User Details to show - only primary agent for admin,- Respective agent for Agent account
	DECLARE @tbl TABLE (IdListing NVARCHAR(300), IdAgent NVARCHAR(50),
	AgentName NVARCHAR(300))

	SELECT DISTINCT a.IdListing
		,b.IdAgent
		,b.AgentName
		,b.[Primary]
	INTO #AgentDetails
	FROM dbo.[EnterListings_ManuallyEntered] a WITH (NOLOCK)
	LEFT JOIN [EnterListings_ManuallyEntered_Agents] b WITH (NOLOCK) ON a.IdListing = b.IdListing
	WHERE a.IdAppuserContext = @IdAppuserContext
		AND a.IsDeleted = 0

	IF (ISNULL(@IdAgent,'') = '')
	BEGIN
		INSERT INTO @tbl(IdListing,IdAgent,AgentName)
		SELECT IdListing
			,IdAgent
			,AgentName
		FROM #AgentDetails
		WHERE [Primary] = 1
	END
	ELSE
		BEGIN
		INSERT INTO @tbl(IdListing,IdAgent,AgentName)
		SELECT IdListing
			,IdAgent
			,AgentName
		FROM #AgentDetails
		WHERE IdAgent = @IdAgent
	END

	SET @CountOfRecords = (
			SELECT COUNT(*)
			FROM [EnterListings_ManuallyEntered]
			WHERE IdAppuserContext = @IdAppuserContext
				AND IsDeleted = 0
				AND (
					ISNULL(@IdListingStatus, '') = ''
					OR (
						ISNULL(@IdListingStatus, '') <> ''
						AND IdListingStatus = @IdListingStatus
						)
					)
			)

	---Get SellerName AND PropertyWebsite Available  
	SELECT DISTINCT a.IdListing
		,b.SellerName
	INTO #Seller_Renter_ListingPreference
	FROM #TEMP a
	LEFT JOIN (
		SELECT DISTINCT Y.Idcontact
			,Z.IdListing
			,ISNULL(Y.FirstName, '') + ' ' + ISNULL(Y.LastName, '') AS SellerName
			,ROW_NUMBER() OVER (
				PARTITION BY IdListing ORDER BY IdListingPreference DESC
				) AS RowNo
		FROM SellerListingPreference Z
		INNER JOIN Contact Y ON Z.IdContact = Y.IdContact
		WHERE Y.IdAccountGroup = @IdAccountGroup
			AND Y.Active = 1
			AND 1 = CASE 
				WHEN ISNULL(@IdAgent, '') = ''
					THEN 1
				WHEN ISNULL(@IdAgent, '') <> ''
					AND Y.IdAgent = @IdAgent
					THEN 1
				ELSE 0
				END
		) B ON A.IdListing = B.IdListing
		AND RowNo = 1
	WHERE a.ListingType = 'S'
	
	UNION ALL
	
	SELECT DISTINCT a.IdListing
		,b.SellerName
	FROM #TEMP a
	LEFT JOIN (
		SELECT DISTINCT Y.Idcontact
			,Z.IdListing
			,ISNULL(Y.FirstName, '') + ' ' + ISNULL(Y.LastName, '') AS SellerName
			,ROW_NUMBER() OVER (
				PARTITION BY IdListing ORDER BY IdListingPreference DESC
				) AS RowNo
		FROM RenterListingPreference Z
		INNER JOIN Contact Y ON Z.IdContact = Y.IdContact
		WHERE Y.IdAccountGroup = @IdAccountGroup
			AND Y.Active = 1
			AND 1 = CASE 
				WHEN ISNULL(@IdAgent, '') = ''
					THEN 1
				WHEN ISNULL(@IdAgent, '') <> ''
					AND Y.IdAgent = @IdAgent
					THEN 1
				ELSE 0
				END
		) B ON A.IdListing = B.IdListing
		AND RowNo = 1
	WHERE a.ListingType = 'R'

	---Return the Results set  
	SELECT DISTINCT a.[IdAccountGroup]
		,a.[IdAccount]
		,a.[IdListingType]
		,a.[IdListingStatus]
		,d.[Title] AS DecodeMarketStatus
		,a.[IdPropertyType]
		,c.[Title] AS DecodePropertyType
		,a.[IdListing]
		,a.[Address]
		,ISNULL(NULLIF(a.[AddrDisplay], ''), a.[Address]) AS [AddrDisplay]
		,a.[AddrCountry]
		,a.[AddrCity]
		,a.[AddrState]
		,a.[AddrZip]
		,a.[AddrNeighborhood]
		--,a.[Price]
		,CASE 
			WHEN (a.IdListingType = 3)
				THEN REPLACE(LEFT(CAST(a.SoldPrice AS NVARCHAR),CHARINDEX('.',CAST(a.SoldPrice AS NVARCHAR))),'.','')
			ELSE REPLACE(LEFT(CAST(a.Price AS NVARCHAR),CHARINDEX('.',CAST(a.Price AS NVARCHAR))),'.','')
			END AS [Price]
		--,CASE WHEN a.Price = '0.00' THEN a.[ListedPrice] ELSE a.Price END  AS [Price]
		,a.[RealEstateTaxAnnual]
		,a.[RealEstateTaxMonthly]
		,a.[ListedPrice]
		,a.[SoldPrice]
		,a.[SoldDate]
		,a.[Bedroom]
		,a.[BathsFull]
		,a.[BathsPartial]
		,a.[SqFeetInterior]
		,a.[LotAcreage]
		,a.[ProcessStatus]
		,e.[StatusName] AS ProcessStatusName
		,a.[DateCreated]
		,b.[SellerName]
		,a.IdAppuserContext
		,a.[AddrStateAbbr]
		,a.[IdMLS] AS IdMLS
		,g.[AgentName] AS AgentDirectoryName
		,a.[DateCreated] AS DateAdded
	INTO #Results
	FROM dbo.[EnterListings_ManuallyEntered] a WITH (NOLOCK)
	LEFT JOIN #Seller_Renter_ListingPreference b WITH (NOLOCK) ON a.IdListing = b.IdListing
	LEFT JOIN #PropertyTypes c WITH (NOLOCK) ON a.IdPropertyType = c.Code
	LEFT JOIN Configuration_EnterListings_ListingStatus d WITH (NOLOCK) ON a.IdListingStatus = d.Code
	LEFT JOIN Configuration_EnterListingStatus e WITH (NOLOCK) ON a.ProcessStatus = e.IdStatus
	LEFT JOIN EnterListings_LocationIdRegion f WITH (NOLOCK) ON a.IdListing = f.IdListing
	LEFT JOIN @tbl g ON a.IdListing = g.IdListing
	--LEFT JOIN EnterListings_Multimedia_ManuallyEntered g WITH (NOLOCK) ON a.IdListing = g.IdListing  
	WHERE a.IdAppuserContext = @IdAppuserContext
		AND 1 = CASE 
			WHEN (
					ISNULL(@SearchKey, '') = ''
					AND ISNULL(@SearchValue, '') = ''
					)
				THEN 1
			WHEN (
					@SearchKey = 'Region'
					AND f.IdRegion = @SearchValue
					)
				THEN 1
			ELSE 0
			END
		AND IsDeleted = 0
		AND (
			ISNULL(@IdListingStatus, '') = ''
			OR (
				ISNULL(@IdListingStatus, '') <> ''
				AND a.IdListingStatus = @IdListingStatus
				)
			)

	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'DecodePropertyType'
									THEN DecodePropertyType
								WHEN @OrderBy = 'DecodeMarketStatus'
									THEN ProcessStatusName
								WHEN @OrderBy = 'ListingAgent'
									THEN AgentDirectoryName
								WHEN @OrderBy = 'ListedDate'
									THEN CAST(CONVERT(VARCHAR(22),DateAdded,121) AS VARCHAR)
								ELSE CAST(Price AS VARCHAR)
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'DecodePropertyType'
									THEN DecodePropertyType
								WHEN @OrderBy = 'DecodeMarketStatus'
									THEN ProcessStatusName
								WHEN @OrderBy = 'ListingAgent'
									THEN AgentDirectoryName
								WHEN @OrderBy = 'ListedDate'
									THEN CAST(CONVERT(VARCHAR(22),DateAdded,121) AS VARCHAR)
								ELSE CAST(Price AS VARCHAR)
								END
					END DESC
			) AS RowNumber
	INTO #SortResults
	FROM #Results

	SELECT *
	INTO #FinalResults
	FROM #SortResults
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo

	IF (@RecordsTo > 0)
	BEGIN
		DECLARE @res AS NVARCHAR(max)

		SET @res = (
				SELECT a.*
					,EnterListingsMultimedia.OrderNo
					,EnterListingsMultimedia.[Path]
					,EnterListingsMultimedia.[Caption]
					,EnterListingsMultimedia.[Type]
					,EnterListingsMultimedia.[UploaderAppUserId]
					,EnterListingsMultimedia.[Title]
					,EnterListingsMultimedia.[UploadedDate]
				FROM #FinalResults a
				LEFT JOIN EnterListings_Multimedia_ManuallyEntered EnterListingsMultimedia ON a.IdListing = EnterListingsMultimedia.IdListing
					AND EnterListingsMultimedia.[Type] = 1
					AND EnterListingsMultimedia.[OrderNo] = 1
				FOR JSON AUTO
				)

		SELECT @res

		SELECT @CountOfRecords
	END
	ELSE
	BEGIN
		TRUNCATE TABLE #FinalResults

		SELECT *
		FROM #FinalResults

		SELECT @CountOfRecords
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEnterListingsByIdListingStatus
	TO [crm]