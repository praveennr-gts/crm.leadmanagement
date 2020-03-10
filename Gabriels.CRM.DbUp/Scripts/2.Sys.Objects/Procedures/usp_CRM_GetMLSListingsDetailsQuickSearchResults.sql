SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMLSListingsDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMLSListingsDetailsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMLSListingsDetailsQuickSearchResults] --- 3,'fort'
	@IdAppUser INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@SQL NVARCHAR(MAX)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdAccountGroup = 10
	BEGIN
		SET @SQL = 'Select *
from Openquery([$SIREndecaServer$],''
SELECT TOP ' + CAST(@ResultCount AS VARCHAR) + ' (CASE WHEN ISNULL(Address, '''''''') = '''''''' THEN '''''''' ELSE Address + '''', '''' END ) + SUBSTRING(AddrCity, 0, CHARINDEX('''':'''', AddrCity)) + '''', '''' + AddrStateAbbr + '''', '''' + AddrZip AS Title,'''''''' AS Subtitle,a.IdListing_Web AS Id
FROM $SIREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
LEFT JOIN $SIREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
AND a.IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '
WHERE b.addrdisplay LIKE ''''%' + @SearchTerm + '%''''
OR b.IdMLS LIKE ''''%' + @SearchTerm + '%''''
AND b.DataSourceType <> 640'')'
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SET @SQL = 'Select *
from Openquery([$CIREEndecaServer$],''
SELECT TOP ' + CAST(@ResultCount AS VARCHAR) + ' (CASE WHEN ISNULL(Address, '''''''') = '''''''' THEN '''''''' ELSE Address + '''', '''' END ) + SUBSTRING(AddrCity, 0, CHARINDEX('''':'''', AddrCity)) + '''', '''' + AddrStateAbbr + '''', '''' + AddrZip AS Title,'''''''' AS Subtitle,a.IdListing_Web AS Id
FROM $CIREEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
LEFT JOIN $CIREEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
AND a.IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '
WHERE b.addrdisplay LIKE ''''%' + @SearchTerm + '%''''
OR b.IdMLS LIKE ''''%' + @SearchTerm + '%''''
AND b.DataSourceType <> 640'')'
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SET @SQL = 'Select *
from Openquery([$DEEndecaServer$],''
SELECT TOP ' + CAST(@ResultCount AS VARCHAR) + ' (CASE WHEN ISNULL(Address, '''''''') = '''''''' THEN '''''''' ELSE Address + '''', '''' END ) + SUBSTRING(AddrCity, 0, CHARINDEX('''':'''', AddrCity)) + '''', '''' + AddrStateAbbr + '''', '''' + AddrZip AS Title,'''''''' AS Subtitle,a.IdListing_Web AS Id
FROM [$DEEndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
LEFT JOIN [$DEEndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
AND a.IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '
WHERE b.addrdisplay LIKE ''''%' + @SearchTerm + '%''''
OR b.IdMLS LIKE ''''%' + @SearchTerm + '%''''
AND b.DataSourceType <> 640'')'
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SET @SQL = 'Select *
from Openquery([$TTREndecaServer$],''
SELECT TOP ' + CAST(@ResultCount AS VARCHAR) + ' (CASE WHEN ISNULL(Address, '''''''') = '''''''' THEN '''''''' ELSE Address + '''', '''' END ) + SUBSTRING(AddrCity, 0, CHARINDEX('''':'''', AddrCity)) + '''', '''' + AddrStateAbbr + '''', '''' + AddrZip AS Title,'''''''' AS Subtitle,a.IdListing_Web AS Id
FROM $TTREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
LEFT JOIN $TTREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
AND a.IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '
WHERE b.addrdisplay LIKE ''''%' + @SearchTerm + '%''''
OR b.IdMLS LIKE ''''%' + @SearchTerm + '%''''
AND b.DataSourceType <> 640'')'
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		SET @SQL = 'Select *
from Openquery([$IBG3EndecaServer$],''
SELECT TOP ' + CAST(@ResultCount AS VARCHAR) + ' (CASE WHEN ISNULL(Address, '''''''') = '''''''' THEN '''''''' ELSE Address + '''', '''' END ) + SUBSTRING(AddrCity, 0, CHARINDEX('''':'''', AddrCity)) + '''', '''' + AddrStateAbbr + '''', '''' + AddrZip AS Title,'''''''' AS Subtitle,a.IdListing_Web AS Id
FROM $IBG3EndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
LEFT JOIN $IBG3EndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
AND a.IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '
WHERE b.addrdisplay LIKE ''''%' + @SearchTerm + '%''''
OR b.IdMLS LIKE ''''%' + @SearchTerm + '%''''
AND b.DataSourceType <> 640'')'
	END
	ELSE
	BEGIN
		SET @SQL = 'Select *
from Openquery([$IBEndecaServer$],''
SELECT TOP ' + CAST(@ResultCount AS VARCHAR) + ' (CASE WHEN ISNULL(Address, '''''''') = '''''''' THEN '''''''' ELSE Address + '''', '''' END ) + SUBSTRING(AddrCity, 0, CHARINDEX('''':'''', AddrCity)) + '''', '''' + AddrStateAbbr + '''', '''' + AddrZip AS Title,'''''''' AS Subtitle,a.IdListing_Web AS Id
FROM $IBEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
LEFT JOIN $IBEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
AND a.IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '
WHERE b.addrdisplay LIKE ''''%' + @SearchTerm + '%''''
OR b.IdMLS LIKE ''''%' + @SearchTerm + '%''''
AND b.DataSourceType <> 640'')'
	END

	EXECUTE SP_EXECUTESQL @SQL
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSListingsDetailsQuickSearchResults
	TO [crm]