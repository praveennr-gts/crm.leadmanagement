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

	SELECT @Idlead = Idlead
	FROM LEAD WITH (NOLOCK)
	WHERE IdContact = @IdContact

	IF @IdAccountGroup = 10
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_SIR] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND b.Idwebsite = CAST(@IdWebsite AS VARCHAR)
			AND ISNULL(c.Address1, '') = ''
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_CIRE] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CW WITH (NOLOCK) ON CW.CorpIdWebsite = @IdWebsite
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND (
				b.IdWebsite = CAST(@IdWebsite AS VARCHAR)
				OR b.IdWebsite = CW.RegionIdWebsite
				)
			AND ISNULL(c.Address1, '') = ''
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_DE] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CW WITH (NOLOCK) ON CW.CorpIdWebsite = @IdWebsite
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND (
				b.IdWebsite = CAST(@IdWebsite AS VARCHAR)
				OR b.IdWebsite = CW.RegionIdWebsite
				)
			AND ISNULL(c.Address1, '') = ''
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_TTRSIR] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND b.Idwebsite = CAST(@IdWebsite AS VARCHAR)
			AND ISNULL(c.Address1, '') = ''
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_IBG3] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND b.Idwebsite = CAST(@IdWebsite AS VARCHAR)
			AND ISNULL(c.Address1, '') = ''
	END
	ELSE
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_IB] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND b.Idwebsite = CAST(@IdWebsite AS VARCHAR)
			AND ISNULL(c.Address1, '') = ''
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ContactListingAddressUpdate
	TO [crm]