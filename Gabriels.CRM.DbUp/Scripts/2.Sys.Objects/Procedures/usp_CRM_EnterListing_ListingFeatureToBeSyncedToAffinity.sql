SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_EnterListing_ListingFeatureToBeSyncedToAffinity] @IdListing NVARCHAR(300)
	,@Method NVARCHAR(300)
AS
BEGIN
	DECLARE @URL NVARCHAR(MAX)
	DECLARE @Object AS INT;
	DECLARE @ResponseText AS VARCHAR(8000);
	DECLARE @Body AS NVARCHAR(MAX);
	DECLARE @Idstatus AS INT;
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
	DECLARE @hr INT
		,@IdWeb NVARCHAR(300)
		,@Tst_IdListing NVARCHAR(300)
		,@IdWebsite INT
		,@IdLanguage INT = 1
		,@IdListingStatus INT
		,@New_IdAccount INT
		,@IdRepresentation INT

	IF OBJECT_ID('tempdb..#Rep') IS NOT NULL
    DROP TABLE #Rep

	IF OBJECT_ID('tempdb..#Finalresults') IS NOT NULL
    DROP TABLE #Finalresults

	SET @URL = 'https://api-prd.admintool.gabriels.net/api/ListingFeature?idAccountGroup={{IdAccountGroup}}&idAccount={{IdAccount}}&idWebsite={{IdWebsite}}&idListing={{IdListing}}&idLanguage={{IdLanguage}}'

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdListingStatus = IdListingStatus
	FROM [EnterListings_ManuallyEntered]
	WHERE IdListing = @IdListing

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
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
	END

	SET @IdWeb = (
			SELECT REPLACE(SUBSTRING(REPLACE(@IdListing, LEFT(@IdListing, CHARINDEX('l', @IdListing) + 1), ''), CHARINDEX('-', REPLACE(@IdListing, LEFT(@IdListing, CHARINDEX('l', @IdListing) + 1), '')), LEN(REPLACE(@IdListing, LEFT(@IdListing, CHARINDEX('l', @IdListing) + 1), ''))), '-', '')
			)
	SET @Tst_IdListing = CAST(@IdAccount AS VARCHAR) + '-' + @IdWeb
	SET @URL = REPLACE(@URL, '{{IdAccountGroup}}', @IdAccountGroup)
	SET @URL = REPLACE(@URL, '{{IdAccount}}', @IdAccount)
	SET @URL = REPLACE(@URL, '{{IdWebsite}}', @IdWebsite)
	SET @URL = REPLACE(@URL, '{{IdListing}}', @Tst_IdListing)
	SET @URL = REPLACE(@URL, '{{IdLanguage}}', @IdLanguage)

	SELECT @IdRepresentation = IdRepresentation
	FROM [EnterListings_ManuallyEntered_Agents]
	WHERE IdListing = @IdListing

	SELECT Code
		,title
	INTO #TEMP
	FROM CRM_AffinityData.dbo.Switchboard A
	WHERE A.IsAmenity = 1
		AND A.IdType <> 0

	CREATE TABLE #Rep (
		IdCode INT
		,Title NVARCHAR(500)
		)

	CREATE TABLE #Finalresults (
		IdCode INT
		,Title NVARCHAR(500)
		)

	IF (@IdRepresentation = 1)
	BEGIN
		INSERT INTO #Rep (
			IdCode
			,Title
			)
		SELECT 2098
			,'BuyerRepresentedSold'
	END
	ELSE IF (@IdRepresentation = 2)
	BEGIN
		INSERT INTO #Rep (
			IdCode
			,Title
			)
		SELECT 2099
			,'SellerRepresentedSold' 
	END
	ELSE IF (@IdRepresentation = 3)
	BEGIN
		INSERT INTO #Rep (
			IdCode
			,Title
			)
		SELECT 2098
			,'BuyerRepresentedSold' 
		
		UNION ALL
		
		SELECT 2099
			,'SellerRepresentedSold' 
	END

	INSERT INTO #Finalresults(IdCode, Title)
	SELECT a.IdCode
		,b.title
	FROM [EnterListings_ManuallyEntered_Amenities] a
	LEFT JOIN #TEMP b ON a.IdCode = b.Code
	WHERE IdListing = @IdListing
	

	INSERT INTO #Finalresults(IdCode, Title)
	SELECT IdCode
		,title
	FROM #Rep

	SET @BODY = (
			SELECT CONVERT(BIT, 0) AS supercedeFlag
				,JSON_QUERY('[' + ISNULL((
							SELECT ISNULL(NULLIF(IdCode, ''), 0) AS code
								,CAST(title AS NVARCHAR) AS title
								,0 AS value
								,'' AS header
							FROM #Finalresults
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '') + ']') feature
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

	EXEC sp_OAGetProperty @Object
		,'status'
		,@Idstatus OUT

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	DROP TABLE #TEMP

	SELECT @ResponseText AS ResponseText
		,@Idstatus AS Idstatus
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnterListing_ListingFeatureToBeSyncedToAffinity
	TO [crm]