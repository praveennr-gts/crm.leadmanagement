SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ContactListingAddressUpdate') IS NOT NULL
	DROP PROCEDURE usp_CRM_ContactListingAddressUpdate
GO

CREATE PROCEDURE [dbo].[usp_CRM_ContactListingAddressUpdate] @IdContact INT
	,@IdAccountGroup INT
	,@IdWebsite INT
AS
BEGIN
	DECLARE @Idlead INT
		,@IdListing VARCHAR(200)
		,@SQL NVARCHAR(MAX)
		,@PARAMDEFINITION NVARCHAR(MAX)
		,@Address VARCHAR(200)
		,@NameCountryISO3 VARCHAR(200)
		,@AddrStateAbbr VARCHAR(200)
		,@city VARCHAR(200)
		,@AddrZip VARCHAR(200);

	SELECT @Idlead = Idlead
	FROM LEAD WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @IdListing = IdRecord
	FROM LeadRecordAssociation WITH (NOLOCK)
	WHERE Idlead = @Idlead
		AND ISNULL(Address1, '') = '';

	IF @IdAccountGroup = 10
	BEGIN
		SET @SQL = 'Select @Address = Address,@NameCountryISO3 = NameCountryISO3,@AddrStateAbbr=AddrStateAbbr,@city=city,@AddrZip=AddrZip from Openquery([$SIREndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip  FROM $SIREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) INNER JOIN 
		$SIREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SET @SQL = 'Select @Address = Address,@NameCountryISO3 = NameCountryISO3,@AddrStateAbbr=AddrStateAbbr,@city=city,@AddrZip=AddrZip from Openquery([$CIREEndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip  FROM $CIREEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) INNER JOIN 
		$CIREEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SET @SQL = 'Select @Address = Address,@NameCountryISO3 = NameCountryISO3,@AddrStateAbbr=AddrStateAbbr,@city=city,@AddrZip=AddrZip from Openquery([$DEEndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip  FROM [$DEEndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) INNER JOIN 
		[$DEEndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + ' and a.IdListing_web=''''' + @IdListing + ''''''')'
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SET @SQL = 'Select @Address = Address,@NameCountryISO3 = NameCountryISO3,@AddrStateAbbr=AddrStateAbbr,@city=city,@AddrZip=AddrZip from Openquery([$TTREndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip  FROM $TTREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) INNER JOIN 
		$TTREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
	END
	ELSE
	BEGIN
		SET @SQL = 'Select @Address = Address,@NameCountryISO3 = NameCountryISO3,@AddrStateAbbr=AddrStateAbbr,@city=city,@AddrZip=AddrZip from Openquery([$IBEndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip  FROM $IBEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) INNER JOIN 
		$IBEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
	END

	SET @PARAMDEFINITION = N'@Address varchar(200) OUTPUT,@NameCountryISO3 varchar(200) OUTPUT,@AddrStateAbbr varchar(200) OUTPUT,@city varchar(200) OUTPUT,@AddrZip varchar(200) OUTPUT';

	EXECUTE SP_EXECUTESQL @SQL
		,@PARAMDEFINITION
		,@Address = @Address OUTPUT
		,@NameCountryISO3 = @NameCountryISO3 OUTPUT
		,@AddrStateAbbr = @AddrStateAbbr OUTPUT
		,@city = @city OUTPUT
		,@AddrZip = @AddrZip OUTPUT

	UPDATE LeadRecordAssociation
	SET Address1 = @Address
		,Country = @NameCountryISO3
		,STATE = @AddrStateAbbr
		,City = @city
		,Zip = @AddrZip
	WHERE Idlead = @Idlead
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ContactListingAddressUpdate
	TO [crm]
