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
		,@SQL NVARCHAR(MAX)

	SELECT @Idlead = Idlead
	FROM LEAD WITH (NOLOCK)
	WHERE IdContact = @IdContact

	IF @IdAccountGroup = 10
	BEGIN
		SET @SQL = 'Update c
		SET c.Address1=b.Address,
		c.Country=b.NameCountryISO3,
		c.STATE=b.AddrStateAbbr,
		c.city=b.city,
		c.Zip=AddrZip from Openquery([$SIREndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip,a.IdListing_web as   IdListing_web,a.IdWebsite as IdWebsite
		FROM $SIREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) 
		INNER JOIN $SIREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing'') b 
INNER JOIN LeadRecordAssociation c WITH(NOLOCK) ON b.IdListing_web = c.IdRecord 
Where c.IdLead=' + convert(VARCHAR, @Idlead) + ' and  b.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and ISNULL(c.Address1,'''')='''''
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SET @SQL = 'Update c
		SET c.Address1=b.Address,
		c.Country=b.NameCountryISO3,
		c.STATE=b.AddrStateAbbr,
		c.city=b.city,
		c.Zip=AddrZip from Openquery([$CIREEndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip,a.IdListing_web as   IdListing_web,a.IdWebsite as IdWebsite
		FROM $CIREEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) 
		INNER JOIN $CIREEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing'') b 
INNER JOIN LeadRecordAssociation c WITH(NOLOCK) ON b.IdListing_web = c.IdRecord 
Where c.IdLead=' + convert(VARCHAR, @Idlead) + ' and  b.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and ISNULL(c.Address1,'''')='''''
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SET @SQL = 'Update c
		SET c.Address1=b.Address,
		c.Country=b.NameCountryISO3,
		c.STATE=b.AddrStateAbbr,
		c.city=b.city,
		c.Zip=AddrZip from Openquery([$DEEndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip,a.IdListing_web as   IdListing_web,a.IdWebsite as IdWebsite
		FROM $DEEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) 
		INNER JOIN $DEEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing'') b 
INNER JOIN LeadRecordAssociation c WITH(NOLOCK) ON b.IdListing_web = c.IdRecord 
Where c.IdLead=' + convert(VARCHAR, @Idlead) + ' and  b.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and ISNULL(c.Address1,'''')='''''
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SET @SQL = 'Update c
		SET c.Address1=b.Address,
		c.Country=b.NameCountryISO3,
		c.STATE=b.AddrStateAbbr,
		c.city=b.city,
		c.Zip=AddrZip from Openquery([$TTREndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip,a.IdListing_web as   IdListing_web,a.IdWebsite as IdWebsite
		FROM $TTREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) 
		INNER JOIN $TTREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing'') b 
INNER JOIN LeadRecordAssociation c WITH(NOLOCK) ON b.IdListing_web = c.IdRecord 
Where c.IdLead=' + convert(VARCHAR, @Idlead) + ' and  b.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and ISNULL(c.Address1,'''')='''''
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		SET @SQL = 'Update c
		SET c.Address1=b.Address,
		c.Country=b.NameCountryISO3,
		c.STATE=b.AddrStateAbbr,
		c.city=b.city,
		c.Zip=AddrZip from Openquery([$IBG3EndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip,a.IdListing_web as   IdListing_web,a.IdWebsite as IdWebsite
		FROM $IBG3EndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) 
		INNER JOIN $IBG3EndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing'') b 
INNER JOIN LeadRecordAssociation c WITH(NOLOCK) ON b.IdListing_web = c.IdRecord 
Where c.IdLead=' + convert(VARCHAR, @Idlead) + ' and  b.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and ISNULL(c.Address1,'''')='''''
	END
	ELSE
	BEGIN
		SET @SQL = 'Update c
		SET c.Address1=b.Address,
		c.Country=b.NameCountryISO3,
		c.STATE=b.AddrStateAbbr,
		c.city=b.city,
		c.Zip=AddrZip from Openquery([$IBEndecaServer$],''SELECT b.Address as Address,b.NameCountryISO3 as NameCountryISO3,b.AddrStateAbbr as AddrStateAbbr,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as city,b.AddrZip as AddrZip,a.IdListing_web as   IdListing_web,a.IdWebsite as IdWebsite
		FROM $IBEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) 
		INNER JOIN $IBEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK)  ON a.IdListing = b.IdListing'') b 
INNER JOIN LeadRecordAssociation c WITH(NOLOCK) ON b.IdListing_web = c.IdRecord 
Where c.IdLead=' + convert(VARCHAR, @Idlead) + ' and  b.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and ISNULL(c.Address1,'''')='''''
	END

	EXECUTE SP_EXECUTESQL @SQL
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ContactListingAddressUpdate
	TO [crm]