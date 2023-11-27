SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetEnterListingsByIdListing] @IdListing [nvarchar] (100)
AS
BEGIN
		SELECT DISTINCT a.[IdAccountGroup]
			,a.[IdAccount]
			,a.[IdListingType]
			,a.[IdListingStatus]
			,a.[IdPropertyType]
			,a.[IdListing]
			,a.[IdMLS]
			,a.[BuiltYear]
			,a.[BuildingName]
			,a.[Address]
			,a.[UnitAptId]
			,a.[AddrDisplay]
			,a.[AddrCountry]
			,a.[AddrCity]
			,a.[AddrState]
			,a.[AddrZip]
			,a.[AddrNeighborhood]
			,a.[Subdivision]
			,a.[Price]
			,a.[RealEstateTaxAnnual]
			,a.[RealEstateTaxMonthly]
			,a.[ListedPrice]
			,a.[SoldPrice]
			,a.[SoldDate]
			,a.[Bedroom]
			,a.[BathsFull]
			,a.[BathsPartial]
			,a.[SqFootAveragePrice]
			,a.[LotAcreage]
			,a.[LotSize]
			,a.[RoomsTotal]
			,a.[AreaDescription]
			,a.[SchoolDistrictId]
			,a.[SchoolElementary]
			,a.[SchoolHigh]
			,a.[SchoolMiddle]
			,a.[IdFinancialTimePeriod]
			,a.[ProcessStatus]
			,a.[DateCreated]
			,a.[IdRepresentation]
		FROM dbo.[EnterListings_ManuallyEntered] a WITH (NOLOCK)
		WHERE a.[IdListing] = @IdListing

		SELECT b.IdNo 
		    ,b.IdAgent 
			,b.[AgentName]
		    ,b.[Email]
			,b.[Phone1]
			,b.[Phone2]
			,b.IdPhone1Type
			,b.IdPhone2Type
		FROM dbo.EnterListings_ManuallyEntered_Agents b WITH (NOLOCK)
		WHERE b.[IdListing] = @IdListing ORDER BY b.IdNo ASC

		SELECT c.IdNo 
		,c.[OpenHouseDate]
		,C.[IdOpenHouseTime] 
		,C.IdOpenHouseType
		FROM dbo.EnterListings_ManuallyEntered_OpenHouses c WITH (NOLOCK)		
		WHERE c.[IdListing] = @IdListing ORDER BY c.IdNo ASC

		EXEC [usp_CRM_GetEnterListings_Amenities] @IdListing = @IdListing

		SELECT g.[OrderNo] 
			,g.[Path] 
			,g.[Caption] 
			,g.[Type] 
			,g.[UploaderAppUserId] 
			,'Agent Added' AS [UploaderAppUserName] 
			,g.[Title] 
			,g.[UploadedDate]
		FROM dbo.EnterListings_Multimedia_ManuallyEntered g WITH (NOLOCK)
		WHERE g.IdListing = @IdListing
	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEnterListingsByIdListing
	TO [crm]