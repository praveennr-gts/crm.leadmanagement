SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_Malta_GetPropertyOwner]

	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate DATETIME = NULL	,
	@EndDate DATETIME = NULL	,
	@IdAgent VARCHAR(50) = NULL	

AS
BEGIN

	IF @StartDate = @EndDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END
--	If @StartDate is NULL
--		BEGIN
--			select  @StartDate=MIN(ListDate) from crm_listings.dbo.ListingData_RawXML WHERE IdAccountGroup=10 
--AND IdAccount in(2689,2815,3138,3767)
--		END

--		If @EndDate is NULL
--		BEGIN
--			select  @EndDate=MAX(ListDate) from crm_listings.dbo.ListingData_RawXML WHERE IdAccountGroup=10 
--AND IdAccount in(2689,2815,3138,3767)
--		END

SELECT PrimaryMLS AS [MLS ID],
[Sellers].value('(/ArrayOfSeller/Seller/SellerName//FirstName/node())[1]', 'nvarchar(max)') +' '+
ISNULL([Sellers].value('(/ArrayOfSeller/Seller/SellerName//LastName/node())[1]', 'nvarchar(max)'),'') AS [Seller Name],
ISNULL([Sellers].value('(/ArrayOfSeller/Seller//PhoneNumber/node())[1]', 'nvarchar(max)'),'') AS [Seller Phone number],
ISNULL([Sellers].value('(/ArrayOfSeller/Seller/Address//AddressLine1/node())[1]', 'nvarchar(max)'),'') +' '+
ISNULL([Sellers].value('(/ArrayOfSeller/Seller/Address//AddressLine2/node())[1]', 'nvarchar(max)'),'') +' '+
ISNULL([Sellers].value('(/ArrayOfSeller/Seller/Address//AddressLine3/node())[1]', 'nvarchar(max)'),'') +' '+
ISNULL([Sellers].value('(/ArrayOfSeller/Seller/Address//City/node())[1]', 'nvarchar(max)'),'') +', '+
ISNULL([Sellers].value('(/ArrayOfSeller/Seller/Address//StateName/node())[1]', 'nvarchar(max)'),'') +' '+
ISNULL([Sellers].value('(/ArrayOfSeller/Seller/Address//PostalCode/node())[1]', 'nvarchar(max)'),'') +' '+
ISNULL([Sellers].value('(/ArrayOfSeller/Seller/Address//CountryName/node())[1]', 'nvarchar(max)'),'') AS [Seller Address],
ISNULL([Sellers].value('(/ArrayOfSeller/Seller//Email/node())[1]', 'nvarchar(max)'),'') AS [Seller Email],
ListDate 
FROM crm_listings.dbo.ListingData_RawXML WITH (NOLOCK) 
WHERE IdAccountGroup=10 
AND IdAccount in(2689,2815,3138,3767)
--AND ListDate >= @StartDate
--AND ListDate < @EndDate
order by ListDate desc

END
GO

GRANT EXEC
	ON [dbo].usp_Report_Malta_GetPropertyOwner
	TO [crm]
