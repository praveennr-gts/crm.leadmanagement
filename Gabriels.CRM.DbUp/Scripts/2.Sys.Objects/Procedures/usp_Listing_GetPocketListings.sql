SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Listing_GetPocketListings] @IdAppUserContext INT
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@ShowActive CHAR(1) = NULL
	,@SearchTerm VARCHAR(128) = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
AS
BEGIN
	--06/17/15: CLM-1194 - Mauritius SIR would like Agents to be able to access Pocket Listings created by Brokers also  
	----------------------------------------------------------------  
	-- Get Broker Pocket Listing Access Setting  
	----------------------------------------------------------------  
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@AllowBrokerListingAccess INT = 0
		,@AllowAllListingAccess INT = 0
		,@MaxAllowedRecords INT = 10
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@IdAppUser INT
		,@IdWebsite INT
		,@RecordType INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@RecordType = RecordType
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN (RecordType = 2)
				THEN IdAgent
			ELSE NULL
			END
		,@IdAppUser = IdAppUser
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @AccountHierarchy = AccountHierarchy
		,@IdWebsite = ClientIdWebSite
		,@AllowAllListingAccess = CASE 
			WHEN IdWebsite = 561
				THEN 1
			ELSE 0
			END
		,@AllowBrokerListingAccess = CASE 
			WHEN IdWebsite = 487 --Mauritius SIR 
				THEN 1
			ELSE 0
			END
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @RecordType = 2
	BEGIN
		SET @IdAgent = CONVERT(VARCHAR, @IdWebsite) + '-a-' + @IdAgent
	END
	ELSE
	BEGIN
		SET @IdAgent = ''
	END

	SET @AccountHierarchy = [dbo].[udf_CRM_GetAccountHierarchy](@IdAccountGroup, @IdAccount)
	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1)

	----------------------------------------------------------------  
	-- Return Pocket Listings  
	----------------------------------------------------------------  
	SELECT IdPocketListing
		,AddrCity
		,Price
		,PropertyType AS [DecodePropertyType]
		,Bedroom
		,BathsFull
		,ContactName
	INTO #SortableColumns
	FROM dbo.Listing_PocketListing a WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND (
			IdAgent = ISNULL(@IdAgent, IdAgent) --Brokers access all listings and Agents access their own only  
			OR (
				@AllowBrokerListingAccess = 1
				AND ISNULL(IdAgent, '') = ''
				)
			OR @AllowAllListingAccess = 1
			) --Agents can access Broker listings if setting is enabled  
		AND (
			(
				Active = 1
				AND ISNULL(@ShowActive, 1) = 1
				)
			OR @ShowActive = 0
			)
		AND 1 = CASE 
			WHEN ISNULL(@SearchTerm, '') = ''
				THEN 1
			WHEN (
					AddrCity LIKE '%' + @SearchTerm + '%'
					OR Address LIKE '%' + @SearchTerm + '%'
					OR AddrZip LIKE '%' + @SearchTerm + '%'
					OR AddrDisplay LIKE '%' + @SearchTerm + '%'
					)
				THEN 1
			ELSE 0
			END

	SELECT IdPocketListing
		,ROW_NUMBER() OVER (
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'AddrCity'
									THEN AddrCity
								WHEN @OrderBy = 'Price'
									THEN Price
								WHEN @OrderBy = 'Bedroom'
									THEN Bedroom
								WHEN @OrderBy = 'BathsFull'
									THEN BathsFull
								WHEN @OrderBy = 'ContactName'
									THEN ContactName
								WHEN @OrderBy = 'DecodePropertyType'
									THEN DecodePropertyType
								ELSE CAST(IdPocketListing AS VARCHAR)
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'AddrCity'
									THEN AddrCity
								WHEN @OrderBy = 'Price'
									THEN Price
								WHEN @OrderBy = 'Bedroom'
									THEN Bedroom
								WHEN @OrderBy = 'BathsFull'
									THEN BathsFull
								WHEN @OrderBy = 'ContactName'
									THEN ContactName
								WHEN @OrderBy = 'DecodePropertyType'
									THEN DecodePropertyType
								ELSE CAST(IdPocketListing AS VARCHAR)
								END
					END DESC
			) AS RowNumber
	INTO #ListingPocketListing
	FROM #SortableColumns

	SELECT IdPocketListing
		,RowNumber
	INTO #ListingFilteredPocketListing
	FROM #ListingPocketListing
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo

	SELECT a.IdPocketListing
		,a.IdAccountGroup
		,a.IdAccount
		,a.IdAgent
		,a.AccountHierarchy
		,AllowUpdate = CASE 
			WHEN a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
				OR dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-account-level-pocket-listing') = 1
				THEN 1
			ELSE 0
			END
		,a.Active
		,a.AddrCity
		,a.AddrCountry
		,a.AddrCounty
		,a.AddrDisplay
		,a.Title
		,a.AddrState
		,a.AddrStateAbbr
		,b.IdListing AS 'IdActiveListing'
		,a.AddrZip
		,a.Address
		,a.AddrNeighborhood
		,a.AddrNeighborhoodPrimary
		,a.BathsFull
		,a.BathsPartial
		,a.Bedroom
		,a.Category
		,a.Channel
		,a.CommentsLong
		,a.ContactEmail
		,a.ContactName
		,a.ContactPhone
		,a.LifeStyle
		,a.DataSourceType
		,a.PropertyType
		,a.ExpirationDate
		,0 AS Expired
		,a.IdWeb
		,a.Price
		,a.PricePer
		,a.PropertyThumbnail
		,a.SqFeetInterior
		,a.CommentsAlternative
		,a.AdvertiserName
		,a.LotSize
		,a.OpenHouseDate
		,a.OpenHouseDate2
		,a.UnitAptId
		,ISNULL(a.BuiltYear,'') AS BuiltYear
	FROM dbo.Listing_PocketListing a WITH (NOLOCK)
	INNER JOIN #ListingFilteredPocketListing c ON a.IdPocketListing = c.IdPocketListing
	LEFT JOIN Listing_PocketListingMatch b WITH (NOLOCK) ON a.IdPocketListing = b.IdPocketListing
	ORDER BY c.RowNumber

	SELECT Count(*) AS TotalResults
	FROM #ListingPocketListing
END
GO
GRANT EXEC
	ON [dbo].[usp_Listing_GetPocketListings]
	TO [crm]