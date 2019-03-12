DECLARE @Configuration VARCHAR(MAX)

SELECT @Configuration = [Configuration]
FROM Configuration_Feature
WHERE IdAccountGroup = 524

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration(@Configuration, 'enableMatchingBuyer', 'false')
WHERE IdAccountGroup = 524
GO
