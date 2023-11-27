SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_EnterListing_ListingMultimediaToBeSyncedToAffinity] @IdListing NVARCHAR(300)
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
	DECLARE @hr INT
		,@IdWeb NVARCHAR(300)
		,@Tst_IdListing NVARCHAR(300)

	SET @URL = 'https://api-stg.admintool.gabriels.net/api/ListingMultimedia?idAccountGroup={{IdAccountGroup}}&idAccount={{IdAccount}}&idListing={{IdListing}}'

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

	SET @URL = REPLACE(@URL, '{{IdAccountGroup}}', @IdAccountGroup)
	SET @URL = REPLACE(@URL, '{{IdAccount}}', @IdAccount)
	SET @URL = REPLACE(@URL, '{{IdListing}}', @Tst_IdListing)

	SELECT Code
		,Title
	INTO #TEMP
	FROM CRM_AffinityData.dbo.Switchboard WITH (NOLOCK)
	WHERE IdType IN (
			SELECT Code
			FROM CRM_AffinityData.dbo.Switchboard
			WHERE title = 'Multimedia Type'
			)

	SET @BODY = (
			SELECT CONVERT(BIT, 1) AS supercedeFlag
				,JSON_QUERY('[' + ISNULL((
							SELECT DISTINCT b.Title AS type
								,ISNULL(NULLIF(a.OrderNo, ''), 0) AS orderNo
								,CAST(a.Path AS NVARCHAR(MAX)) AS path
								,CAST(a.Caption AS NVARCHAR(MAX)) AS caption
								,'' AS description
							FROM [EnterListings_Multimedia_ManuallyEntered] a
							LEFT JOIN #TEMP b ON a.Type = b.Code
							WHERE IdListing = @IdListing
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '') + ']') media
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
	DROP TABLE #TEMP

	SELECT @ResponseText AS ResponseText,@Idstatus AS Idstatus
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnterListing_ListingMultimediaToBeSyncedToAffinity
	TO [crm]