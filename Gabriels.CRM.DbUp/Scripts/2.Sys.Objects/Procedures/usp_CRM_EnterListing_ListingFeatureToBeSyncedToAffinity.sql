SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_EnterListing_ListingFeatureToBeSyncedToAffinity] @IdListing NVARCHAR(300)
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

	SET @URL = 'https://api-prd.admintool.gabriels.net/api/ListingFeature?idAccountGroup={{IdAccountGroup}}&idAccount={{IdAccount}}&idListing={{IdListing}}'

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
	SET @URL = REPLACE(@URL, '{{IdAccountGroup}}', @IdAccountGroup)
	SET @URL = REPLACE(@URL, '{{IdAccount}}', @IdAccount)
	SET @URL = REPLACE(@URL, '{{IdWebsite}}', @IdWebsite)
	SET @URL = REPLACE(@URL, '{{IdListing}}', @Tst_IdListing)
	SET @URL = REPLACE(@URL, '{{IdLanguage}}', @IdLanguage)

	SELECT @IdRepresentation = IdRepresentation
	FROM [EnterListings_ManuallyEntered_Agents]
	WHERE IdListing = @IdListing

	DECLARE @Switchboard_Amenities TABLE (
		Code INT
		,title NVARCHAR(500)
		)

	INSERT INTO @Switchboard_Amenities (
		Code
		,title
		)
	SELECT Code
		,title
	FROM CRM_AffinityData.dbo.vw_Switchboard_Amenities A
	WHERE A.IsAmenity = 1
		AND A.IdType <> 0

	DECLARE @Representation_Details TABLE (
		IdCode INT
		,Title NVARCHAR(500)
		)
	DECLARE @FinalResults TABLE (
		IdCode INT
		,Title NVARCHAR(500)
		)

	IF (@IdRepresentation = 1)
	BEGIN
		INSERT INTO @Representation_Details (
			IdCode
			,Title
			)
		SELECT 2098
			,'BuyerRepresentedSold'
	END
	ELSE IF (@IdRepresentation = 2)
	BEGIN
		INSERT INTO @Representation_Details (
			IdCode
			,Title
			)
		SELECT 2099
			,'SellerRepresentedSold'
	END
	ELSE IF (@IdRepresentation = 3)
	BEGIN
		INSERT INTO @Representation_Details (
			IdCode
			,Title
			)
		SELECT 2098
			,'BuyerRepresentedSold'
		
		UNION ALL
		
		SELECT 2099
			,'SellerRepresentedSold'
	END

	INSERT INTO @FinalResults (
		IdCode
		,Title
		)
	SELECT a.IdCode
		,b.title
	FROM [EnterListings_ManuallyEntered_Amenities] a
	LEFT JOIN @Switchboard_Amenities b ON a.IdCode = b.Code
	WHERE IdListing = @IdListing

	INSERT INTO @FinalResults (
		IdCode
		,Title
		)
	SELECT IdCode
		,title
	FROM @Representation_Details

	SET @BODY = (
			SELECT DISTINCT CONVERT(BIT, 1) AS supercedeFlag
				,JSON_QUERY('[' + ISNULL((
							SELECT ISNULL(NULLIF(IdCode, ''), 0) AS code
								,CAST(title AS NVARCHAR) AS title
								,0 AS value
								,'' AS header
							FROM @FinalResults
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '') + ']') feature
							,'' AS updatedDate
							,'' AS updatedName
							,'' AS updatedEmail
			FOR JSON PATH
				,WITHOUT_ARRAY_WRAPPER
			)
	SET @Body = ',"feature":' + @Body

	DECLARE @Feature TABLE (Feature VARCHAR(MAX))

	INSERT INTO @Feature (Feature)
	SELECT @BODY

	SELECT Feature
	FROM @Feature

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnterListing_ListingFeatureToBeSyncedToAffinity
	TO [crm]