IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_EmailSendingCountLimit'
		)
BEGIN
	CREATE TABLE Configuration_EmailSendingCountLimit (
		IdWebsite INT
		,CampaignEmailCount INT
		,DailyEmailCount INT
		)

	INSERT INTO Configuration_EmailSendingCountLimit (
		IdWebsite
		,CampaignEmailCount
		,DailyEmailCount
		)
	SELECT 618
		,300
		,2500
	
	UNION
	
	SELECT 0
		,300
		,2500
END