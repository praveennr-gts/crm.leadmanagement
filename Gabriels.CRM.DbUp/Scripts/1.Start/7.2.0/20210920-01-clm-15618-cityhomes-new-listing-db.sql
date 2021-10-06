IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Archieve_Cache_AgentsNewListings'
		)
BEGIN
	CREATE TABLE Archieve_Cache_AgentsNewListings (
		Id INT Identity(1, 1)
		,AgentName VARCHAR(500)
		,AgentEmailAddress NVARCHAR(500)
		,IdAgent NVARCHAR(500)
		,ListingAddress NVARCHAR(500)
		,ListingDate DATETIME
		,ProcessedDate DATETIME
		,UserAccount BIT
		,TemplateHeaderLogo NVARCHAR(500)
		,IdListing NVARCHAR(100)
		,ClientURL NVARCHAR(500)
		,IdWebsite INT
		,ListingCity NVARCHAR(500)
		,ListingState NVARCHAR(500)
		,ListingZip NVARCHAR(500)
		,ListingCountry NVARCHAR(500)
		,IdAccountgroup INT
		,IdAccount INT
		)
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Cache_AgentsNewListings'
		)
BEGIN
	CREATE TABLE Cache_AgentsNewListings (
		Id INT Identity(1, 1)
		,AgentName VARCHAR(500)
		,AgentEmailAddress NVARCHAR(500)
		,IdAgent NVARCHAR(500)
		,ListingAddress NVARCHAR(500)
		,ListingDate DATETIME
		,ProcessedDate DATETIME
		,UserAccount BIT
		,TemplateHeaderLogo NVARCHAR(500)
		,IdListing NVARCHAR(100)
		,ClientURL NVARCHAR(500)
		,IdWebsite INT
		,ListingCity NVARCHAR(500)
		,ListingState NVARCHAR(500)
		,ListingZip NVARCHAR(500)
		,ListingCountry NVARCHAR(500)
		,IdAccountgroup INT
		,IdAccount INT
		)
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_AgentNewListings'
		)
BEGIN
	CREATE TABLE Configuration_AgentNewListings (
		Id INT Identity(1, 1)
		,IdWebsite INT
		,TemplateHeaderLogo NVARCHAR(500)
		,ClientURL NVARCHAR(500)
		)

	INSERT INTO Configuration_AgentNewListings (
		IdWebsite
		,TemplateHeaderLogo
		,ClientURL
		)
	SELECT 618
		,'//s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/VelocityCityHomes.png'
		,'//cityhomes.crm.gabriels.net/ListingDetail/'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 16
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	SELECT 16
		,'Agent NewListings Notification'
END