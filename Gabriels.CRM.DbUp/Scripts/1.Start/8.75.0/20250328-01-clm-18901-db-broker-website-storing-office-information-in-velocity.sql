IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'BrokerWebsite_MLSOffices'
		)
BEGIN
	CREATE TABLE BrokerWebsite_MLSOffices (
		IdAppuser INT NOT NULL
		,IdWebsite INT NOT NULL
		,IdMLS INT NOT NULL
		,OfficeId VARCHAR(100) NOT NULL
		,OfficeStatus BIT NOT NULL
		,DateCreated DATETIME NOT NULL
		,DateUpdated DATETIME NOT NULL
		,CONSTRAINT PK_BrokerWebsite_MLSOffices PRIMARY KEY (
			IdWebsite
			,IdMLS
			,OfficeId
			)
		);
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Archive_BrokerWebsite_MLSOffices'
		)
BEGIN
	CREATE TABLE Archive_BrokerWebsite_MLSOffices (
		IdAppuser INT NOT NULL
		,IdWebsite INT NOT NULL
		,IdMLS INT NOT NULL
		,OfficeId VARCHAR(100) NOT NULL
		,OfficeStatus BIT NOT NULL
		,DateCreated DATETIME NOT NULL
		,DateUpdated DATETIME NOT NULL
		,DateDeleted DATETIME NOT NULL
		);
END




