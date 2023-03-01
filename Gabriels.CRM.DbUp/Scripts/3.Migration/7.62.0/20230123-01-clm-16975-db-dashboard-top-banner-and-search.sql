UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableTopBannerSearch', 'true')
WHERE IdAccountGroup = 680
GO