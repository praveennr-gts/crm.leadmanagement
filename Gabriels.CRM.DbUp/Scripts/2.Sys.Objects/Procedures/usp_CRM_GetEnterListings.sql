SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetEnterListings] @IdListing [nvarchar] (100)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.[EnterListings_ManuallyEntered]
			WHERE IdListing = @IdListing
			)
	BEGIN
		SELECT a.[IdAccountGroup]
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
			,b.[AgentName]
			,b.[Phone1]
			,b.[Phone2]
			,d.[Name] AS PhoneType
			,b.[Email]
			,c.[OpenHouseDate]
			,f.[Name] AS OpenhouseType
			,1 AS IsManual
		FROM [EnterListings_ManuallyEntered] a WITH (NOLOCK)
		LEFT JOIN EnterListings_ManuallyEntered_Agents b WITH (NOLOCK)
		ON a.IdListing = b.IdListing
		LEFT JOIN EnterListings_ManuallyEntered_OpenHouses c WITH (NOLOCK)
		ON b.IdListing = c.IdListing
		LEFT JOIN EL_Specifications_PhoneType d  WITH (NOLOCK)
		ON b.IdPhone1Type = d.IdPhoneType
		LEFT JOIN EL_Specifications_PhoneType e  WITH (NOLOCK)
		ON b.IdPhone2Type = e.IdPhoneType
		LEFT JOIN EL_Specifications_OpenhouseType f  WITH (NOLOCK)
		ON c.IdOpenHouseType = f.IdOpenhouseType
		WHERE a.[IdListing] = @IdListing
	END
	ELSE
	BEGIN
		SELECT a.[IdAccountGroup]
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
			,b.[AgentName]
			,b.[Phone1]
			,b.[Phone2]
			,d.[Name] AS PhoneType
			,b.[Email]
			,c.[OpenHouseDate]
			,f.[Name] AS OpenhouseType
			,0 AS IsManual
		FROM [EnterListings_Edited] a
		LEFT JOIN EnterListings_Edited_Agents b WITH (NOLOCK)
		ON a.IdListing = b.IdListing
		LEFT JOIN EnterListings_Edited_OpenHouses c WITH (NOLOCK)
		ON b.IdListing = c.IdListing
		LEFT JOIN EL_Specifications_PhoneType d  WITH (NOLOCK)
		ON b.IdPhone1Type = d.IdPhoneType
		LEFT JOIN EL_Specifications_PhoneType e  WITH (NOLOCK)
		ON b.IdPhone2Type = e.IdPhoneType
		LEFT JOIN EL_Specifications_OpenhouseType f  WITH (NOLOCK)
		ON c.IdOpenHouseType = f.IdOpenhouseType
		WHERE a.[IdListing] = @IdListing
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEnterListings
	TO [crm]