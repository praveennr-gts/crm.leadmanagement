SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_DeletePocketListing] @IdAppUserContext INT
	,@IdListing INT
AS
BEGIN
	INSERT INTO dbo.Archive_Listing_PocketListing (IdPocketListing
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,AccountHierarchy
		,Active
		,Address
		,AddrCity
		,AddrState
		,AddrCounty
		,AddrZip
		,AddrCountry
		,AddrDisplay
		,AddrNeighborhood
		,AddrNeighborhoodPrimary
		,AddrStateAbbr
		,Title
		,Channel
		,PropertyType
		,Bedroom
		,BathsFull
		,BathsPartial
		,SqFeetInterior
		,CommentsLong
		,Price
		,PricePer
		,ExpirationDate
		,Category
		,ContactName
		,ContactEmail
		,ContactPhone
		,PropertyThumbnail
		,IdWeb
		,DataSourceType
		,LifeStyle
		,DateCreated
		,DateLastUpdated
		,CommentsAlternative
		,AdvertiserName
		,LotSize
		,OpenHouseDate  
		,OpenHouseDate2
        ,UnitAptId 
		,DeletedBy
		,DateDeleted
		,BuiltYear
		)
	SELECT IdPocketListing
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,AccountHierarchy
		,Active
		,Address
		,AddrCity
		,AddrState
		,AddrCounty
		,AddrZip
		,AddrCountry
		,AddrDisplay
		,AddrNeighborhood
		,AddrNeighborhoodPrimary
		,AddrStateAbbr
		,Title
		,Channel
		,PropertyType
		,Bedroom
		,BathsFull
		,BathsPartial
		,SqFeetInterior
		,CommentsLong
		,Price
		,PricePer
		,ExpirationDate
		,Category
		,ContactName
		,ContactEmail
		,ContactPhone
		,PropertyThumbnail
		,IdWeb
		,DataSourceType
		,LifeStyle
		,DateCreated
		,DateLastUpdated
		,CommentsAlternative
		,AdvertiserName
		,LotSize
		,OpenHouseDate  
		,OpenHouseDate2
        ,UnitAptId 
		,@IdAppUserContext
		,GETDATE()
		,BuiltYear
	FROM Listing_PocketListing
	WHERE IdPocketListing = @IdListing

	DELETE
	FROM Listing_PocketListing
	WHERE IdPocketListing = @IdListing

END
GO

GRANT EXEC
	ON [dbo].usp_Listing_DeletePocketListing
	TO [crm]