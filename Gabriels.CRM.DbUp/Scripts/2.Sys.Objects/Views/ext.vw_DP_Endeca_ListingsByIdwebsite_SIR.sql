SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_DP_Endeca_ListingsByIdWebsite_SIR') IS NOT NULL
	DROP VIEW [ext].[vw_DP_Endeca_ListingsByIdWebsite_SIR]
GO


CREATE VIEW [ext].[vw_DP_Endeca_ListingsByIdWebsite_SIR]
AS
	SELECT  b.Address as Address,
			b.NameCountryISO3 as NameCountryISO3,
			b.AddrStateAbbr as AddrStateAbbr,
			Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) as city,
			b.AddrZip as AddrZip,
			a.IdListing_web as   IdListing_web,
			a.IdWebsite as IdWebsite
		FROM [$SIREndecaServer$].[$SIREndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) 
		INNER JOIN [$SIREndecaServer$].[$SIREndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK)  
		ON a.IdListing = b.IdListing
GO