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
			,REPLACE(LEFT(a.[Price],CHARINDEX('.',a.[Price])),'.','') AS [Price]
			,REPLACE(LEFT(a.[RealEstateTaxAnnual],CHARINDEX('.',a.[RealEstateTaxAnnual])),'.','') AS [RealEstateTaxAnnual]
			,REPLACE(LEFT(a.[RealEstateTaxMonthly],CHARINDEX('.',a.[RealEstateTaxMonthly])),'.','') AS [RealEstateTaxMonthly]
			,REPLACE(LEFT(a.[ListedPrice],CHARINDEX('.',a.[ListedPrice])),'.','') AS [ListedPrice]
			,REPLACE(LEFT(a.[SoldPrice],CHARINDEX('.',a.[SoldPrice])),'.','') AS [SoldPrice]
			,CASE WHEN (a.[SoldDate] = '1900-01-01 00:00:00.000') THEN NULL ELSE a.[SoldDate] END AS [SoldDate]
			,a.[Bedroom]
			,a.[BathsFull]
			,a.[BathsPartial]
			,a.[SqFeetInterior]
			,a.[LotAcreage]
			,a.[RoomsTotal]
			,a.[AreaDescription]
			,a.[SchoolDistrictId]
			,a.[SchoolElementary]
			,a.[SchoolHigh]
			,a.[SchoolMiddle]
			,a.[IdFinancialTimePeriod]
			,a.[ProcessStatus]
			,a.[DateCreated]
			,CASE 
			WHEN LEN(ISNULL(c.AccountAddress1, '')) = 0
				THEN ISNULL(c.AccountAddressCity, b.AccountName)
			ELSE ISNULL(c.AccountAddress1 + ', ' + c.AccountAddressCity, b.AccountName)
			END AS [AccountName]
			,a.[AddrStateAbbr]
			,a.[IsFeed]
		FROM dbo.[EnterListings_ManuallyEntered] a WITH (NOLOCK)
		LEFT JOIN Cache_ParentAccounts b WITH (NOLOCK) on a.IdAccountGroup = b.IdAccountGroup AND a.IdAccount = b.IdAccount
		LEFT JOIN [Cache_Accounts_LocationInfo] c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup AND  b.IdAccount = c.IdAccount
		WHERE a.[IdListing] = @IdListing
		AND IsDeleted = 0

		SELECT b.IdNo 
		    ,b.IdAgent 
			,b.[AgentName]
		    ,b.[Email]
			,b.[Phone1]
			,b.[Phone2]
			,b.IdPhone1Type
			,b.IdPhone2Type
			,b.[IdRepresentation]
			,b.[Primary]
		FROM dbo.EnterListings_ManuallyEntered_Agents b WITH (NOLOCK)
		WHERE b.[IdListing] = @IdListing ORDER BY b.[Primary] ASC

		SELECT c.IdNo 
		,c.[OpenHouseDate]
		,C.[IdOpenHouseTime] 
		,C.[IdOpenHouseType]
		,C.[OpenHouseTime]
		,C.[OpenHouseURL]
		FROM dbo.EnterListings_ManuallyEntered_OpenHouses c WITH (NOLOCK)		
		WHERE c.[IdListing] = @IdListing ORDER BY c.IdNo ASC

		SELECT g.[OrderNo] 
			,g.[Path] 
			,g.[Caption] 
			,g.[Type] 
			,g.[UploaderAppUserId] 
			,'Agent Added' AS [UploaderAppUserName] 
			,g.[Title] 
			,g.[UploadedDate]
		FROM dbo.EnterListings_Multimedia_ManuallyEntered g WITH (NOLOCK)
		WHERE g.IdListing = @IdListing ORDER BY g.OrderNo ASC
	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEnterListingsByIdListing
	TO [crm]