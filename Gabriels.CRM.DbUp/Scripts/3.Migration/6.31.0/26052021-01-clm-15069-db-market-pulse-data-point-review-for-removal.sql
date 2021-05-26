


UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'disableCompanyMarketPulseDataPoints', 'true')
FROM Configuration_Feature A
WHERE IdAccountGroup=618

GO

