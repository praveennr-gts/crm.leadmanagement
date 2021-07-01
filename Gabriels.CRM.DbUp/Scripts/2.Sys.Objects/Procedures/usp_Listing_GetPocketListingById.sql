SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE 	OR ALTER PROCEDURE [dbo].[usp_Listing_GetPocketListingById] @IdAppUserContext INT
	,@IdListing INT
AS
BEGIN
	----------------------------------------------------------------  
	-- Temporary Variables  
	----------------------------------------------------------------  
	DECLARE @IdAppUser INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@AccountHierarchy NVARCHAR(200)
		,@AllowAllListingAccess INT = 0
		,@IdWebsite INT
		,@RecordType INT

	----------------------------------------------------------------  
	-- Get Account Details  
	----------------------------------------------------------------  
	SELECT @IdAppUser = IdAppUser
		,@IdAccountGroup = IdAccountGroup
		,@RecordType = RecordType
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN (RecordType = 2)
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @AccountHierarchy = AccountHierarchy
		,@IdWebsite = ClientIdWebSite
		,@AllowAllListingAccess = CASE 
			WHEN IdWebsite = 561
				THEN 1
			ELSE 0
			END
	FROM Cache_ParentAccounts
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

	----------------------------------------------------------------  
	-- Get Broker Pocket Listing Access Setting  
	----------------------------------------------------------------  
	IF @IdAccount IS NOT NULL
	BEGIN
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
		LEFT JOIN Listing_PocketListingMatch b WITH (NOLOCK) ON a.IdPocketListing = b.IdPocketListing
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = @IdAccount
				OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND (
				a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
				OR @AllowAllListingAccess = 1
				)
			AND a.Active = 1
			AND a.IdPocketListing = @IdListing
		ORDER BY a.IdPocketListing DESC
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_Listing_GetPocketListingById]
	TO [crm]