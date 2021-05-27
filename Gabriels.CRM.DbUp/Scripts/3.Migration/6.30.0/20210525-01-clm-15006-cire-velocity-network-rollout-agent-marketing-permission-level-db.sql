UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableRecentInquiriesWidget', 'true')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableListingMoreButton', 'true')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableListingMatchingBuyer', 'true')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableContactLogActivityButton', 'true')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableContactNotesSection', 'true')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableContactInquiriesSection', 'true')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableContactLandlordNavigation', 'true')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableContactAddDeal', 'true')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableContactAddNote', 'true')
FROM Configuration_Feature A
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableContactAddEvents', 'true')
FROM Configuration_Feature A
GO

