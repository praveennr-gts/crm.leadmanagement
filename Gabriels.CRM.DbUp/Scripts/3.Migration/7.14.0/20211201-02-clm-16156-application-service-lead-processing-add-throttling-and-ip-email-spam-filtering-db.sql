UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableThrottleAndIPFiltering', 'true')
FROM Configuration_Feature A
WHERE IdAccountgroup = 10 AND IdAccount = 83246