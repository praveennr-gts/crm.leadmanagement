IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_AgentData'
		)
BEGIN
	CREATE TABLE Configuration_AgentData (
		IdWebsite INT
		,AgentPhotoTable VARCHAR(200)
		,AgentUrlTable VARCHAR(200)
		,AgentUrlAppendValue VARCHAR(200)
		)
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_AgentData
		WHERE IdWebsite = 470
		)
	INSERT INTO Configuration_AgentData
	VALUES (
		470
		,'AppUser_ProfileInfo'
		,''
		,''
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_AgentData
		WHERE IdWebsite = 397
		)
	INSERT INTO Configuration_AgentData
	VALUES (
		397
		,''
		,'AppUser'
		,'.todaysothebysrealty.com'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_AgentData
		WHERE IdWebsite = 561
		)
	INSERT INTO Configuration_AgentData
	VALUES (
		561
		,''
		,'AppUser'
		,'.goldengatesir.com'
		)