IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'UINotificationType'
		)
BEGIN
	CREATE TABLE UINotificationType (
		IdUINotificationType INT Identity(1, 1)
		,UINotificationName VARCHAR(200)
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'UINotificationStatus'
		)
BEGIN
	CREATE TABLE UINotificationStatus (
		IdUINotificationStatus INT
		,UINotificationStatusName VARCHAR(100)
		)

	INSERT INTO UINotificationStatus
	SELECT 0
		,'New'
	
	UNION
	
	SELECT 1
		,'UnRead'
	
	UNION
	
	SELECT 2
		,'Read'
	
	UNION
	
	SELECT 3
		,'Removed'
	
	UNION
	
	SELECT 4
		,'ActionRequired'
	
	UNION
	
	SELECT 5
		,'ActionDone'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_UINotification'
		)
BEGIN
	CREATE TABLE Configuration_UINotification (
		IdUINotification INT Identity(1, 1)
		,IdUINotificationType INT
		,UINotificationName VARCHAR(200)
		,UINotificationData NVARCHAR(2000)
		,IdWebsite INT
		,IdRegionWebsite INT
		,IdOffice INT
		,IsDefaultNotification BIT
		,IsAgentNotification BIT
		,AllowRead BIT
		,AllowRemove BIT
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_UINotification'
		)
BEGIN
	CREATE TABLE AppUser_UINotification (
		Id_AppUser_UINotification INT Identity(1, 1)
		,IdAppUser INT
		,IdUINotificationType INT
		,IdUINotificationStatus INT
		,DateAdded DATETIME
		,DateUpdated DATETIME
		)
END