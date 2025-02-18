SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_EnterListing_ListingMultimediaToBeSyncedToAffinity] @IdListing NVARCHAR(300)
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
	DECLARE @hr INT
		,@IdWeb NVARCHAR(300)
		,@Tst_IdListing NVARCHAR(300)
		,@IdListingStatus INT
		,@IdWebsite INT
		,@New_IdAccount INT

	SET @URL = 'https://api-prd.admintool.gabriels.net/api/ListingMultimedia?idAccountGroup={{IdAccountGroup}}&idAccount={{IdAccount}}&idListing={{IdListing}}'

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdListingStatus = IdListingStatus
	FROM [EnterListings_ManuallyEntered]
	WHERE IdListing = @IdListing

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
	SET @URL = REPLACE(@URL, '{{IdListing}}', @Tst_IdListing)

	DECLARE @Switchboard_Multimedia TABLE (
		CODE INT
		,Title NVARCHAR(300)
		)

	INSERT INTO @Switchboard_Multimedia (
		CODE
		,Title
		)
	SELECT Code
		,Title
	FROM CRM_AffinityData.dbo.Switchboard WITH (NOLOCK)
	WHERE IdType IN (
			SELECT Code
			FROM CRM_AffinityData.dbo.Switchboard
			WHERE title = 'Multimedia Type'
			)

	SET @BODY = (
			SELECT DISTINCT CONVERT(BIT, 1) AS supercedeFlag
				,JSON_QUERY('[' + ISNULL((
							SELECT DISTINCT ISNULL(b.Title,'') AS type
								,ISNULL(NULLIF(a.OrderNo, ''), 0) AS orderNo
								,ISNULL(CAST(a.Path AS NVARCHAR(MAX)),'') AS path
								,ISNULL(CAST(a.Caption AS NVARCHAR(MAX)),'') AS caption
								,'' AS description
							FROM [EnterListings_Multimedia_ManuallyEntered] a
							LEFT JOIN @Switchboard_Multimedia b ON a.Type = b.Code
							WHERE IdListing = @IdListing
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '') + ']') media
							,'' AS updatedDate
							,'' AS updatedName
							,'' AS updatedEmail
			FOR JSON PATH
				,WITHOUT_ARRAY_WRAPPER
			)
	SET @BODY = ',"multimedia":' + @Body + '}'

	DECLARE @Multimedia TABLE (Multimedia VARCHAR(MAX))

	INSERT INTO @Multimedia (Multimedia)
	SELECT @BODY

	SELECT Multimedia
	FROM @Multimedia

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnterListing_ListingMultimediaToBeSyncedToAffinity
	TO [crm]