SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Refresh_WFP_OffMarketListings]
AS
BEGIN
	
	DELETE FROM Listing_PocketListing where idaccountgroup = 756

	INSERT INTO Listing_PocketListing
		(
		IdAccountGroup,IdAccount,IdAgent,AccountHierarchy,Active,[Address],AddrCity,AddrState,AddrCounty,
		AddrZip,AddrCountry,AddrDisplay,AddrNeighborhood,AddrNeighborhoodPrimary,AddrStateAbbr,Title,Channel,
		PropertyType,Bedroom,BathsFull,BathsPartial,SqFeetInterior,CommentsLong,Price,PricePer,ExpirationDate,
		Category,ContactName,ContactEmail,ContactPhone,PropertyThumbnail,IdWeb,DataSourceType,LifeStyle,Latitude,
		Longitude,DateCreated,DateLastUpdated,CommentsAlternative,AdvertiserName,LotSize,OpenHouseDate,OpenHouseDate2,
		UnitAptId,BuiltYear,LdpURL,ListingStatus
		)

		SELECT 
		756,1,'','756/756/1',1,[Street Address],AddrCity,AddrState,NULL,AddrZip,AddrCountry,[Display Address]
		,NULL,NULL,AddrStateAbbr,
		'',[Listing Type],[Property Type],Bedroom,BathsFull,BathsPartial,NULL,CommentsLong,REPLACE(Price,'.00',''),NULL,NULL,NULL,
		[Agent Name],[Agent Email],[Agent Phone],PropertyThumbnail,[ListingId],NULL,NULL,NULL,NULL,DateNewGTS,
		NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,[LDP URL],[Listing Status]
		FROM [172.18.1.26].[RE_Independent_Brokers].dbo.DP_WFP_OffmarketListing_PrevModel

		--SELECT 
		--756,1,'','756/756/1',1,[Address],AddrCity,AddrState,NULL,AddrZip,AddrCountry,Addrdisplay,NULL,NULL,AddrStateAbbr,
		--Title,Channel,PropertyType,Bedroom,BathsFull,BathsPartial,NULL,CommentsLong,REPLACE(Price,'.00',''),NULL,NULL,NULL,
		--ContactName,ContactEmail,ContactPhone,PropertyThumbnail,IdWeb,NULL,NULL,NULL,NULL,DateNewGTS,
		--NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,[LDP URL]
		--FROM [172.18.1.26].[RE_Independent_Brokers].dbo.DP_WFP_OffmarketListing_PrevModel

END
GO

GRANT EXEC
	ON [dbo].usp_Refresh_WFP_OffMarketListings
	TO [crm]