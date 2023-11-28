SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_EnterListing_ListingSpecificationToBeSyncedToAffinity] @IdListing NVARCHAR(300)
	,@Method NVARCHAR(100)
AS
BEGIN
	DECLARE @URL NVARCHAR(MAX)
	DECLARE @Object AS INT;
	DECLARE @ResponseText AS VARCHAR(8000);
	DECLARE @Body AS NVARCHAR(MAX);
	DECLARE @Idstatus as Int;
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
	DECLARE @OpenHouseDate1 [datetime] = NULL
		,@OpenHouseDate2 [datetime] = NULL
		,@OpenHouseDate3 [datetime] = NULL
		,@OpenHouseDate4 [datetime] = NULL
		,@OpenHouseDate5 [datetime] = NULL
		,@OpenHouseDate6 [datetime] = NULL
		,@OpenHouseDate7 [datetime] = NULL
		,@OpenHouseDate8 [datetime] = NULL
	DECLARE @OpenHouseTime1 NVARCHAR(200) = NULL
		,@OpenHouseTime2 NVARCHAR(200) = NULL
		,@OpenHouseTime3 NVARCHAR(200) = NULL
		,@OpenHouseTime4 NVARCHAR(200) = NULL
		,@OpenHouseTime5 NVARCHAR(200) = NULL
		,@OpenHouseTime6 NVARCHAR(200) = NULL
		,@OpenHouseTime7 NVARCHAR(200) = NULL
		,@OpenHouseTime8 NVARCHAR(200) = NULL
	DECLARE @hr INT
		,@IdWeb NVARCHAR(300)
		,@Tst_IdListing NVARCHAR(300)

	IF @Method = 'put'
	BEGIN
		SET @URL = 'https://api-stg.admintool.gabriels.net/api/Listing?idAccountGroup={{IdAccountGroup}}&idAccount={{IdAccount}}&idListing={{IdListing}}'
	END
	ELSE
	BEGIN
		SET @URL = 'https://api-stg.admintool.gabriels.net/api/Listing?idAccountGroup={{IdAccountGroup}}&idAccount={{IdAccount}}'
	END

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM [EnterListings_ManuallyEntered]
	WHERE IdListing = @IdListing

	SET @IdWeb = (
			SELECT REPLACE(SUBSTRING(REPLACE(@IdListing,LEFT(@IdListing, CHARINDEX('l', @IdListing)+1),''),
					CHARINDEX('-',REPLACE(@IdListing,LEFT(@IdListing, CHARINDEX('l', @IdListing)+1),'')), 
					LEN(REPLACE(@IdListing,LEFT(@IdListing, CHARINDEX('l', @IdListing)+1),''))),'-','')
			)
	SET @Tst_IdListing = CAST(@IdAccount AS VARCHAR)+'-'+@IdWeb

	IF (@Method = 'post')
	BEGIN
		SET @URL = REPLACE(@URL, '{{IdAccountGroup}}', @IdAccountGroup)
		SET @URL = REPLACE(@URL, '{{IdAccount}}', @IdAccount)
		SET @URL = REPLACE(@URL, '{{IdListing}}', @IdWeb)
	END

	IF (@Method = 'put')
	BEGIN
		SET @URL = REPLACE(@URL, '{{IdAccountGroup}}', @IdAccountGroup)
		SET @URL = REPLACE(@URL, '{{IdAccount}}', @IdAccount)
		SET @URL = REPLACE(@URL, '{{IdListing}}', @Tst_IdListing)
	END

	SELECT a.IdListing
		,a.OpenHouseDate
		,b.Name AS OpenHouseTime
		,ROW_NUMBER() OVER (
			ORDER BY a.IdNo
			) AS Rnk
	INTO #Temp
	FROM [EnterListings_ManuallyEntered_OpenHouses] a
	LEFT JOIN EL_Specifications_OpenhouseTime b ON a.IdOpenHouseTime = b.IdTime
	WHERE a.IdListing = @IdListing

	SET @OpenHouseDate1 = (
			SELECT OpenHouseDate
			FROM #Temp
			WHERE Rnk = 1
			)
	SET @OpenHouseDate2 = (
			SELECT OpenHouseDate
			FROM #Temp
			WHERE Rnk = 2
			)
	SET @OpenHouseDate3 = (
			SELECT OpenHouseDate
			FROM #Temp
			WHERE Rnk = 3
			)
	SET @OpenHouseDate4 = (
			SELECT OpenHouseDate
			FROM #Temp
			WHERE Rnk = 4
			)
	SET @OpenHouseDate5 = (
			SELECT OpenHouseDate
			FROM #Temp
			WHERE Rnk = 5
			)
	SET @OpenHouseDate6 = (
			SELECT OpenHouseDate
			FROM #Temp
			WHERE Rnk = 6
			)
	SET @OpenHouseDate7 = (
			SELECT OpenHouseDate
			FROM #Temp
			WHERE Rnk = 7
			)
	SET @OpenHouseDate8 = (
			SELECT OpenHouseDate
			FROM #Temp
			WHERE Rnk = 8
			)
	SET @OpenHouseTime1 = (
			SELECT OpenHouseTime
			FROM #Temp
			WHERE Rnk = 1
			)
	SET @OpenHouseTime2 = (
			SELECT OpenHouseTime
			FROM #Temp
			WHERE Rnk = 2
			)
	SET @OpenHouseTime3 = (
			SELECT OpenHouseTime
			FROM #Temp
			WHERE Rnk = 3
			)
	SET @OpenHouseTime4 = (
			SELECT OpenHouseTime
			FROM #Temp
			WHERE Rnk = 4
			)
	SET @OpenHouseTime5 = (
			SELECT OpenHouseTime
			FROM #Temp
			WHERE Rnk = 5
			)
	SET @OpenHouseTime6 = (
			SELECT OpenHouseTime
			FROM #Temp
			WHERE Rnk = 6
			)
	SET @OpenHouseTime7 = (
			SELECT OpenHouseTime
			FROM #Temp
			WHERE Rnk = 7
			)
	SET @OpenHouseTime8 = (
			SELECT OpenHouseTime
			FROM #Temp
			WHERE Rnk = 8
			)
	SET @BODY = (
			SELECT DISTINCT CAST(@IdWeb AS NVARCHAR) AS idWeb
				,CAST(@IdAccount AS NVARCHAR) AS idAccount
				,'' AS idListingForeignKey
				,ISNULL(c.ListingStatus, 0) AS searchListingStatus
				,ISNULL(b.ListingType, '') AS listingType
				,CASE WHEN (b.Code IN (1,3) AND c.Code IN(1,3,4)) THEN c.MarketStatus  
							WHEN (b.Code IN (2,4)) THEN b.MarketStatus ELSE 0 END AS marketStatus
				,'' AS dateExpire
				,'' AS cNumber
				,JSON_QUERY(ISNULL((
							SELECT '' AS addrCrossStreet
								,CAST([Address] AS NVARCHAR) AS address
								,CONVERT(BIT, 1) AS flagDisplayAddress
								,CAST(AddrCountry AS NVARCHAR) AS addrCountry
								,CAST(AddrState AS NVARCHAR) AS addrState
								,CAST(AddrCity AS NVARCHAR) AS addrCity
								,CAST(AddrNeighborhood AS NVARCHAR) AS neighborhood
								,CAST(AddrZip AS NVARCHAR) AS addrZip
								,CAST(UnitAptId AS NVARCHAR) AS unitAptId
								,0 AS latitude
								,0 AS longitude
								,CAST(Subdivision AS NVARCHAR) AS subdivision
							FROM [EnterListings_ManuallyEntered] AWCP
							WHERE IdListing = @IdListing
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '')) locationInfo
				,JSON_QUERY(ISNULL((
							SELECT '' AS priceLocalCurrency
								,CONVERT(BIT, 1) AS flagDisplayPrice
								,CAST(Price AS NVARCHAR) AS price
								,CAST(RealEstateTaxAnnual AS NVARCHAR) AS realEstateTaxAnnual
								,'' AS realEstateTaxYear
								,'' AS monthlyCCMaintainence
							FROM [EnterListings_ManuallyEntered] AWCP
							WHERE IdListing = @IdListing
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '')) priceInfo
				,JSON_QUERY(ISNULL((
							SELECT '' AS idCommunity
								,CAST(BuildingName AS NVARCHAR) AS propertyName
								,ISNULL(NULLIF(IdPropertyType, 0), 0) AS propertyType
								,CAST(BuiltYear AS NVARCHAR) AS builtYear
								,CONVERT(BIT, 1) AS newConstruction
								,'' AS remodeledYear
								,0 AS buildingFloorsTotal
								,0 AS buildingUnitsTotal
							FROM [EnterListings_ManuallyEntered] AWCP
							WHERE IdListing = @IdListing
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '')) buildingInfo
				,ISNULL(NULLIF(BathsFull, 0), 0) AS bathsFull
				,ISNULL(NULLIF(BathsPartial, 0), 0) AS bathsPartial
				,ISNULL(NULLIF(Bedroom, 0), 0) AS bedroom
				,ISNULL(NULLIF(RoomsTotal, 0), 0) AS roomsTotal
				,ISNULL(NULLIF(LotAcreage, 0), 0) AS lotAcreage
				,ISNULL(NULLIF(LotSize, 0), 0) AS sqMeterLotSize
				,0 AS sqFeetInterior
				,0 AS sqMeterInterior
				,JSON_QUERY(ISNULL((
							SELECT CAST(SchoolElementary AS NVARCHAR) AS schoolElementary
								,CAST(SchoolHigh AS NVARCHAR) AS schoolHigh
								,CAST(SchoolMiddle AS NVARCHAR) AS schoolMiddle
							FROM [EnterListings_ManuallyEntered] AWCP
							WHERE IdListing = @IdListing
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '')) schoolsInfo
				,'' AS advertiserHomepageURL
				,'' AS advertiserListingURL
				,'' AS description
				,'' AS shortDescription
				,'' AS alternativeDescription
				,CAST(AreaDescription AS NVARCHAR) AS areaDescription
				,JSON_QUERY(ISNULL((
							SELECT CONVERT(BIT, 1) AS showOpenHouse
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate1, ''), 121) AS NVARCHAR) AS openHouse1Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime1, ''), 121) AS NVARCHAR) AS openHouse1Time
								,CONVERT(BIT, 1) AS openHouse1IsVirtual
								,'' AS openHouse1URL
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate2, ''), 121) AS NVARCHAR) AS openHouse2Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime2, ''), 121) AS NVARCHAR) AS openHouse2Time
								,CONVERT(BIT, 1) AS openHouse2IsVirtual
								,'' AS openHouse2URL
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate3, ''), 121) AS NVARCHAR) AS openHouse3Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime3, ''), 121) AS NVARCHAR) AS openHouse3Time
								,CONVERT(BIT, 1) AS openHouse3IsVirtual
								,'' AS openHouse3URL
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate4, ''), 121) AS NVARCHAR) AS openHouse4Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime4, ''), 121) AS NVARCHAR) AS openHouse4Time
								,CONVERT(BIT, 1) AS openHouse4IsVirtual
								,'' AS openHouse4URL
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate5, ''), 121) AS NVARCHAR) AS openHouse5Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime5, ''), 121) AS NVARCHAR) AS openHouse5Time
								,CONVERT(BIT, 1) AS openHouse5IsVirtual
								,'' AS openHouse5URL
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate6, ''), 121) AS NVARCHAR) AS openHouse6Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime6, ''), 121) AS NVARCHAR) AS openHouse6Time
								,CONVERT(BIT, 1) AS openHouse6IsVirtual
								,'' AS openHouse6URL
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate7, ''), 121) AS NVARCHAR) AS openHouse7Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime7, ''), 121) AS NVARCHAR) AS openHouse7Time
								,CONVERT(BIT, 1) AS openHouse7IsVirtual
								,'' AS openHouse7URL
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate8, ''), 121) AS NVARCHAR) AS openHouse8Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime8, ''), 121) AS NVARCHAR) AS openHouse8Time
								,CONVERT(BIT, 1) AS openHouse8IsVirtual
								,'' AS openHouse8URL
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '')) openHouse
				,'' AS idDevelopment
				,CAST(CONVERT(VARCHAR, ISNULL(SoldDate, ''), 121) AS NVARCHAR) AS soldOrRentedDate
				,JSON_QUERY(ISNULL((
							SELECT CONVERT(BIT, 1) AS supercedeListingInfo
								,CONVERT(BIT, 1) AS supercedeDescription
								,CONVERT(BIT, 1) AS supercedeOpenHouses
								,CONVERT(BIT, 1) AS supercedeCNumber
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '')) supercedeFlags
			FROM [EnterListings_ManuallyEntered] a
				INNER JOIN [Configuration_EnterListings_ListingTypes] b
				ON a.IdListingType = b.Code
				INNER JOIN [Configuration_EnterListings_ListingStatus] c
				ON a.IdListingStatus = c.Code
				WHERE IdListing = @IdListing
			FOR JSON PATH
				,WITHOUT_ARRAY_WRAPPER
			)

	SELECT @Body AS body
		,@Object AS OBJECT
		,@Method AS method
		,@URL AS url

	EXEC sp_OACreate 'MSXML2.XMLHTTP'
		,@Object OUT;

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	EXEC sp_OAMethod @Object
		,'open'
		,NULL
		,@Method
		,@URL
		,'false'

	IF @hr <> 0
		EXEC sp_OAGetErrorInfo @Object

	EXEC sp_OAMethod @Object
		,'setRequestHeader'
		,NULL
		,'Content-Type'
		,'application/json'

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	EXEC sp_OAMethod @Object
		,'send'
		,NULL
		,@body

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	EXEC sp_OAMethod @Object
		,'responseText'
		,@ResponseText OUTPUT

		Exec  sp_OAGetProperty @Object, 'status', @Idstatus OUT

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	DROP TABLE #Temp

	SELECT @ResponseText AS ResponseText,@Idstatus AS Idstatus
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnterListing_ListingSpecificationToBeSyncedToAffinity
	TO [crm]