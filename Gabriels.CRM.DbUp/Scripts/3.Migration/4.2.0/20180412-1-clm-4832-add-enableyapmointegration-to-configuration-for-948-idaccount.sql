
UPDATE Configuration_Feature
SET [Configuration] = REPLACE([Configuration], '"enableYapmoIntegration":true,', '')
WHERE IdAccount = 948 AND IdAccountGroup = 10

UPDATE Configuration_Feature
SET [Configuration] = REPLACE([Configuration], '"enableYapmoIntegration":false,', '')
WHERE IdAccount = 948 AND IdAccountGroup = 10

UPDATE Configuration_Feature
SET [Configuration] = REPLACE([Configuration], '{', '{"enableYapmoIntegration":true,')
WHERE IdAccount = 948 AND IdAccountGroup = 10