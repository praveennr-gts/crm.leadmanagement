UPDATE dbo.Configuration_Feature
SET [Configuration] = REPLACE([Configuration], '"enableMLSReferences":true', '')

UPDATE dbo.Configuration_Feature
SET [Configuration] = REPLACE([Configuration], '"enableMLSReferences":false', '')

UPDATE dbo.Configuration_Feature
SET [Configuration] = REPLACE([Configuration], ',}', '}')

UPDATE dbo.Configuration_Feature
SET [Configuration] = REPLACE([Configuration], ',,', ',')

UPDATE dbo.Configuration_Feature
SET [Configuration] = REPLACE([Configuration], '{,', '{')
GO
