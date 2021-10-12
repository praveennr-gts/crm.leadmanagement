UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableListingAlertsEnhancement', 'true')
FROM Configuration_Feature A
WHERE IdAccountgroup = 618 
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableListingAlertsEnhancement', 'false')
FROM Configuration_Feature A
WHERE IdAccountgroup <> 618 
GO