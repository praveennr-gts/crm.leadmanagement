IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentDataConfig'
		)
BEGIN
	CREATE TABLE AgentDataConfig (
		IdWebsite INT
		,AgentPhotoTable VARCHAR(200)
		,AgentUrlTable VARCHAR(200)
		,AgentUrlAppendValue VARCHAR(200)
		)
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM AgentDataConfig
		WHERE IdWebsite = 470
		)
	INSERT INTO AgentDataConfig
	VALUES (
		470
		,'AppUser_ProfileInfo'
		,''
		,''
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM AgentDataConfig
		WHERE IdWebsite = 397
		)
	INSERT INTO AgentDataConfig
	VALUES (
		397
		,''
		,'AppUser'
		,'.todaysothebysrealty.com'
		)
GO

IF NOT EXISTS (
		SELECT 1
		FROM AgentDataConfig
		WHERE IdWebsite = 561
		)
	INSERT INTO AgentDataConfig
	VALUES (
		561
		,''
		,'AppUser'
		,'.goldengatesir.com'
		)