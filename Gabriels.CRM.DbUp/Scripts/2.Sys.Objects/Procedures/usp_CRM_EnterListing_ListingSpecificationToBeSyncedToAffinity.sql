SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_EnterListing_ListingSpecificationToBeSyncedToAffinity] @IdListing NVARCHAR(300)
	,@Method NVARCHAR(100)
AS
BEGIN
	DECLARE @URL NVARCHAR(MAX)
	DECLARE @Object AS INT;
	DECLARE @ResponseText AS VARCHAR(8000);
	DECLARE @Body AS NVARCHAR(MAX);
	DECLARE @Idstatus AS INT;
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
	DECLARE @OpenHouseTime1 NVARCHAR(MAX) = NULL
		,@OpenHouseTime2 NVARCHAR(MAX) = NULL
		,@OpenHouseTime3 NVARCHAR(MAX) = NULL
		,@OpenHouseTime4 NVARCHAR(MAX) = NULL
		,@OpenHouseTime5 NVARCHAR(MAX) = NULL
		,@OpenHouseTime6 NVARCHAR(MAX) = NULL
		,@OpenHouseTime7 NVARCHAR(MAX) = NULL
		,@OpenHouseTime8 NVARCHAR(MAX) = NULL
	DECLARE @OpenHouseType1 INT = NULL
		,@OpenHouseType2 INT = NULL
		,@OpenHouseType3 INT = NULL
		,@OpenHouseType4 INT = NULL
		,@OpenHouseType5 INT = NULL
		,@OpenHouseType6 INT = NULL
		,@OpenHouseType7 INT = NULL
		,@OpenHouseType8 INT = NULL
	DECLARE @OpenHouseURL1 NVARCHAR(MAX) = NULL
		,@OpenHouseURL2 NVARCHAR(MAX) = NULL
		,@OpenHouseURL3 NVARCHAR(MAX) = NULL
		,@OpenHouseURL4 NVARCHAR(MAX) = NULL
		,@OpenHouseURL5 NVARCHAR(MAX) = NULL
		,@OpenHouseURL6 NVARCHAR(MAX) = NULL
		,@OpenHouseURL7 NVARCHAR(MAX) = NULL
		,@OpenHouseURL8 NVARCHAR(MAX) = NULL
	DECLARE @hr INT
		,@IdWeb NVARCHAR(300)
		,@Tst_IdListing NVARCHAR(300)
		,@IdListingStatus INT
		,@IdWebsite INT
		,@New_IdAccount INT
		,@CheckOffMarketStatus BIT = 0

	--,@CheckIdAccount INT
	IF @Method = 'put'
	BEGIN
		SET @URL = 'https://api-prd.admintool.gabriels.net/api/Listing?idAccountGroup={{IdAccountGroup}}&idAccount={{IdAccount}}&idListing={{IdListing}}'
	END
	ELSE
	BEGIN
		SET @URL = 'https://api-prd.admintool.gabriels.net/api/Listing?idAccountGroup={{IdAccountGroup}}&idAccount={{IdAccount}}'
	END

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdListingStatus = IdListingStatus
	FROM [EnterListings_ManuallyEntered]
	WHERE IdListing = @IdListing

	--SET @CheckIdAccount = (Select REPLACE(LEFT(REPLACE(@IdListing,'756-l-',''),CHARINDEX('-', REPLACE(@IdListing,'756-l-',''))),'-',''))
	--IF(@CheckIdAccount = 774)
	--BEGIN
	--	SET @IdAccount = 774
	--END
	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountgroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Enterlistings_IdAccount
			WHERE IdWebsite = @IdWebsite
				AND ListingStatus_Code = @IdListingStatus
			)
	BEGIN
		SET @New_IdAccount = (
				SELECT IdAccount
				FROM Configuration_Enterlistings_IdAccount
				WHERE IdWebsite = @IdWebsite
					AND ListingStatus_Code = @IdListingStatus
				)
		SET @IdAccount = @New_IdAccount
		SET @CheckOffMarketStatus = 1
	END

	IF (@IdWebsite <> 680)
	BEGIN
		SET @IdWeb = (
				SELECT REPLACE(SUBSTRING(REPLACE(@IdListing, LEFT(@IdListing, CHARINDEX('l', @IdListing) + 1), ''), CHARINDEX('-', REPLACE(@IdListing, LEFT(@IdListing, CHARINDEX('l', @IdListing) + 1), '')), LEN(REPLACE(@IdListing, LEFT(@IdListing, CHARINDEX('l', @IdListing) + 1), ''))), '-', '')
				)
	END
	ELSE
	BEGIN
		SET @IdWeb = (REPLACE(SUBSTRING(@IdListing, CHARINDEX('-', @IdListing), LEN(@IdListing)), '-', ''))
	END

	SET @Tst_IdListing = CAST(@IdAccount AS VARCHAR) + '-' + @IdWeb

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
		,a.OpenHouseTime
		,a.IdOpenHouseType
		,a.OpenHouseURL
		,ROW_NUMBER() OVER (
			ORDER BY a.IdNo
			) AS Rnk
	INTO #Temp
	FROM [EnterListings_ManuallyEntered_OpenHouses] a
	--LEFT JOIN EL_Specifications_OpenhouseTime b ON a.IdOpenHouseTime = b.IdTime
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
	SET @OpenHouseType1 = (
			SELECT IdOpenHouseType
			FROM #Temp
			WHERE Rnk = 1
			)
	SET @OpenHouseType1 = ISNULL(@OpenHouseType1, 1)
	SET @OpenHouseType2 = (
			SELECT IdOpenHouseType
			FROM #Temp
			WHERE Rnk = 2
			)
	SET @OpenHouseType2 = ISNULL(@OpenHouseType2, 1)
	SET @OpenHouseType3 = (
			SELECT IdOpenHouseType
			FROM #Temp
			WHERE Rnk = 3
			)
	SET @OpenHouseType3 = ISNULL(@OpenHouseType3, 1)
	SET @OpenHouseType4 = (
			SELECT IdOpenHouseType
			FROM #Temp
			WHERE Rnk = 4
			)
	SET @OpenHouseType4 = ISNULL(@OpenHouseType4, 1)
	SET @OpenHouseType5 = (
			SELECT IdOpenHouseType
			FROM #Temp
			WHERE Rnk = 5
			)
	SET @OpenHouseType5 = ISNULL(@OpenHouseType5, 1)
	SET @OpenHouseType6 = (
			SELECT IdOpenHouseType
			FROM #Temp
			WHERE Rnk = 6
			)
	SET @OpenHouseType6 = ISNULL(@OpenHouseType6, 1)
	SET @OpenHouseType7 = (
			SELECT IdOpenHouseType
			FROM #Temp
			WHERE Rnk = 7
			)
	SET @OpenHouseType7 = ISNULL(@OpenHouseType7, 1)
	SET @OpenHouseType8 = (
			SELECT IdOpenHouseType
			FROM #Temp
			WHERE Rnk = 8
			)
	SET @OpenHouseType8 = ISNULL(@OpenHouseType8, 1)
	SET @OpenHouseURL1 = (
			SELECT OpenHouseURL
			FROM #Temp
			WHERE Rnk = 1
			)
	SET @OpenHouseURL2 = (
			SELECT OpenHouseURL
			FROM #Temp
			WHERE Rnk = 2
			)
	SET @OpenHouseURL3 = (
			SELECT OpenHouseURL
			FROM #Temp
			WHERE Rnk = 3
			)
	SET @OpenHouseURL4 = (
			SELECT OpenHouseURL
			FROM #Temp
			WHERE Rnk = 4
			)
	SET @OpenHouseURL5 = (
			SELECT OpenHouseURL
			FROM #Temp
			WHERE Rnk = 5
			)
	SET @OpenHouseURL6 = (
			SELECT OpenHouseURL
			FROM #Temp
			WHERE Rnk = 6
			)
	SET @OpenHouseURL7 = (
			SELECT OpenHouseURL
			FROM #Temp
			WHERE Rnk = 7
			)
	SET @OpenHouseURL8 = (
			SELECT OpenHouseURL
			FROM #Temp
			WHERE Rnk = 8
			)
	SET @BODY = (
			SELECT DISTINCT CAST(@IdWeb AS NVARCHAR) AS idWeb
				,CAST(@IdAccount AS NVARCHAR) AS idAccount
				,ISNULL(a.IdMLS, '') AS idListingForeignKey
				,0 AS gtsMlsId
				,ISNULL(c.ListingStatus, 0) AS searchListingStatus
				,ISNULL(b.ListingType, '') AS listingType
				--,CASE WHEN (b.Code IN (1,3) AND c.Code IN(1,3,4)) THEN c.MarketStatus  
				--			WHEN (b.Code IN (2,4)) THEN b.MarketStatus ELSE 0 END AS marketStatus
				,CASE 
					WHEN (
							b.Code IN (
								1
								,2
								)
							AND c.Code IN (
								1
								,3
								,4
								)
							)
						THEN c.MarketStatus
					WHEN (
							b.Code IN (
								3
								,4
								)
							)
						THEN b.MarketStatus
					ELSE 0
					END AS marketStatus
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
							SELECT 'USD' AS priceLocalCurrency
								,CONVERT(BIT, 1) AS flagDisplayPrice
								--,CAST(Price AS NVARCHAR) AS price
								,CASE 
									WHEN (a.IdListingType = 3)
										THEN CAST(a.SoldPrice AS NVARCHAR)
									ELSE CAST(a.Price AS NVARCHAR)
									END AS price
								,CAST(RealEstateTaxAnnual AS NVARCHAR) AS realEstateTaxAnnual
								,'' AS realEstateTaxYear
								,CAST(RealEstateTaxMonthly AS NVARCHAR) AS monthlyCCMaintainence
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
				,0 AS sqMeterLotSize
				,ISNULL(SqFeetInterior, 0) AS sqFeetInterior
				--,0 AS sqFeetInterior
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
				,AreaDescription AS description
				,'' AS shortDescription
				,'' AS alternativeDescription
				--,CAST(AreaDescription AS NVARCHAR) AS areaDescription
				,'' AS areaDescription
				,JSON_QUERY(ISNULL((
							SELECT CONVERT(BIT, 1) AS showOpenHouse
								,REPLACE(CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate1, ''), 121) AS NVARCHAR), '1900-01-01 00:00:00.000', '') AS openHouse1Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime1, ''), 121) AS NVARCHAR) AS openHouse1Time
								,CASE 
									WHEN (
											@IdWebsite = 756
											AND @CheckOffMarketStatus = 1
											)
										OR (@OpenHouseType1 = 1)
										THEN CONVERT(BIT, 0)
									ELSE CONVERT(BIT, 1)
									END AS openHouse1IsVirtual
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseURL1, ''), 121) AS NVARCHAR) AS openHouse1URL
								,REPLACE(CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate2, ''), 121) AS NVARCHAR), '1900-01-01 00:00:00.000', '') AS openHouse2Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime2, ''), 121) AS NVARCHAR) AS openHouse2Time
								,CASE 
									WHEN (
											@IdWebsite = 756
											AND @CheckOffMarketStatus = 1
											)
										OR (@OpenHouseType2 = 1)
										THEN CONVERT(BIT, 0)
									ELSE CONVERT(BIT, 1)
									END AS openHouse2IsVirtual
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseURL2, ''), 121) AS NVARCHAR) AS openHouse2URL
								,REPLACE(CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate3, ''), 121) AS NVARCHAR), '1900-01-01 00:00:00.000', '') AS openHouse3Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime3, ''), 121) AS NVARCHAR) AS openHouse3Time
								,CASE 
									WHEN (
											@IdWebsite = 756
											AND @CheckOffMarketStatus = 1
											)
										OR (@OpenHouseType3 = 1)
										THEN CONVERT(BIT, 0)
									ELSE CONVERT(BIT, 1)
									END AS openHouse3IsVirtual
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseURL3, ''), 121) AS NVARCHAR) AS openHouse3URL
								,REPLACE(CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate4, ''), 121) AS NVARCHAR), '1900-01-01 00:00:00.000', '') AS openHouse4Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime4, ''), 121) AS NVARCHAR) AS openHouse4Time
								,CASE 
									WHEN (
											@IdWebsite = 756
											AND @CheckOffMarketStatus = 1
											)
										OR (@OpenHouseType4 = 1)
										THEN CONVERT(BIT, 0)
									ELSE CONVERT(BIT, 1)
									END AS openHouse4IsVirtual
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseURL4, ''), 121) AS NVARCHAR) AS openHouse4URL
								,REPLACE(CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate5, ''), 121) AS NVARCHAR), '1900-01-01 00:00:00.000', '') AS openHouse5Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime5, ''), 121) AS NVARCHAR) AS openHouse5Time
								,CASE 
									WHEN (
											@IdWebsite = 756
											AND @CheckOffMarketStatus = 1
											)
										OR (@OpenHouseType5 = 1)
										THEN CONVERT(BIT, 0)
									ELSE CONVERT(BIT, 1)
									END AS openHouse5IsVirtual
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseURL5, ''), 121) AS NVARCHAR) AS openHouse5URL
								,REPLACE(CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate6, ''), 121) AS NVARCHAR), '1900-01-01 00:00:00.000', '') AS openHouse6Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime6, ''), 121) AS NVARCHAR) AS openHouse6Time
								,CASE 
									WHEN (
											@IdWebsite = 756
											AND @CheckOffMarketStatus = 1
											)
										OR (@OpenHouseType6 = 1)
										THEN CONVERT(BIT, 0)
									ELSE CONVERT(BIT, 1)
									END AS openHouse6IsVirtual
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseURL6, ''), 121) AS NVARCHAR) AS openHouse6URL
								,REPLACE(CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate7, ''), 121) AS NVARCHAR), '1900-01-01 00:00:00.000', '') AS openHouse7Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime7, ''), 121) AS NVARCHAR) AS openHouse7Time
								,CASE 
									WHEN (
											@IdWebsite = 756
											AND @CheckOffMarketStatus = 1
											)
										OR (@OpenHouseType7 = 1)
										THEN CONVERT(BIT, 0)
									ELSE CONVERT(BIT, 1)
									END AS openHouse7IsVirtual
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseURL7, ''), 121) AS NVARCHAR) AS openHouse7URL
								,REPLACE(CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseDate8, ''), 121) AS NVARCHAR), '1900-01-01 00:00:00.000', '') AS openHouse8Date
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseTime8, ''), 121) AS NVARCHAR) AS openHouse8Time
								,CASE 
									WHEN (
											@IdWebsite = 756
											AND @CheckOffMarketStatus = 1
											)
										OR (@OpenHouseType8 = 1)
										THEN CONVERT(BIT, 0)
									ELSE CONVERT(BIT, 1)
									END AS openHouse8IsVirtual
								,CAST(CONVERT(VARCHAR, ISNULL(@OpenHouseURL8, ''), 121) AS NVARCHAR) AS openHouse8URL
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '')) openHouse
				,'0' AS idDevelopment
				,REPLACE(CAST(CONVERT(VARCHAR, ISNULL(SoldDate, ''), 121) AS NVARCHAR), '1900-01-01 00:00:00.000', '') AS soldOrRentedDate
				,CONVERT(BIT, 1) AS active
				,'' AS updatedDate
				,'' AS updatedName
				,'' AS updatedEmail
				,JSON_QUERY(ISNULL((
							SELECT CONVERT(BIT, 0) AS supercedeListingInfo
								,CONVERT(BIT, 0) AS supercedeDescription
								,CONVERT(BIT, 0) AS supercedeOpenHouses
								,CONVERT(BIT, 0) AS supercedeCNumber
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '')) supercedeFlags
			FROM [EnterListings_ManuallyEntered] a
			INNER JOIN [Configuration_EnterListings_ListingTypes] b ON a.IdListingType = b.Code
			INNER JOIN [Configuration_EnterListings_ListingStatus] c ON a.IdListingStatus = c.Code
			WHERE IdListing = @IdListing
			FOR JSON PATH
				,WITHOUT_ARRAY_WRAPPER
			)

	DECLARE @ListingAgent TABLE (Agent VARCHAR(MAX))
	DECLARE @ListingFeature TABLE (Feature NVARCHAR(MAX))
	DECLARE @ListingMultimedia TABLE (Multimedia NVARCHAR(MAX))

	DECLARE @A NVARCHAR(MAX)
		,@B NVARCHAR(MAX)
		,@C NVARCHAR(MAX)
		,@Spec NVARCHAR(MAX)
		,@Results NVARCHAR(MAX)
	
	SET @Spec = @Body

	INSERT INTO @ListingAgent (Agent)
	EXEC [dbo].[usp_CRM_EnterListing_ListingAgentToBeSyncedToAffinity_combine] @IdListing = @IdListing
		,@Method = @Method

	INSERT INTO @ListingFeature (Feature)
	EXEC [dbo].[usp_CRM_EnterListing_ListingFeatureToBeSyncedToAffinity_Combine] @IdListing = @IdListing
		,@Method = @Method

	INSERT INTO @ListingMultimedia (multimedia)
	EXEC [dbo].[usp_CRM_EnterListing_ListingMultimediaToBeSyncedToAffinity_Combine] @IdListing = @IdListing
		,@Method = @Method

	SET @A = (
			SELECT Agent
			FROM @ListingAgent
			)
	SET @B = (
			SELECT Feature
			FROM @ListingFeature
			)
	SET @C = (
			SELECT Multimedia
			FROM @ListingMultimedia
			)
	SET @Results = @Spec+ @A + @B + @C

	SET @Results =  (SELECT REPLACE(@Results, '},"contact":', ',"contact":') )

	SELECT @Results AS body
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
		,@Results

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	EXEC sp_OAMethod @Object
		,'responseText'
		,@ResponseText OUTPUT

		Exec  sp_OAGetProperty @Object, 'status', @Idstatus OUT

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	DROP TABLE #Temp

	IF (@IdStatus = 200)
	BEGIN
		UPDATE Log_EnterListings
				SET IsChangesPublished = 1
					,PublishDate = GETDATE()
				WHERE IdListing = @IdListing
					AND IsChangesPublished = 0
					AND API_Call = 'Specification'
					AND Method = @Method
	END

	SELECT @ResponseText AS ResponseText,@Idstatus AS Idstatus
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnterListing_ListingSpecificationToBeSyncedToAffinity
	TO [crm]