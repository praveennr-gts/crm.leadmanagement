UPDATE Listing_PropertyWebsite
SET IdWebsite = LEFT(IdListing, charindex('-', idlisting) - 1)
WHERE IdListing LIKE '%-%'
	AND ISNULL(IdWebsite, '') = ''
GO

UPDATE PropertyWebsiteRequest
SET IdWebsite = LEFT(IdListing, charindex('-', idlisting) - 1)
WHERE IdListing LIKE '%-%'
	AND ISNULL(IdWebsite, '') = ''