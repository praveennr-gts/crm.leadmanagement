UPDATE Listing_PocketListing
SET Active = 1
WHERE ACTIVE = 'Y'
GO

UPDATE Listing_PocketListing
SET Active = 0
WHERE ACTIVE = 'N'
GO

ALTER TABLE Listing_PocketListing

ALTER COLUMN [Active] BIT NOT NULL
GO
