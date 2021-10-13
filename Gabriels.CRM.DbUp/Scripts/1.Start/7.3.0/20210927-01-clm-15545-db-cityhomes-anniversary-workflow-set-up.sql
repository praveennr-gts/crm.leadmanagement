IF NOT EXISTS (
		SELECT *
		FROM sys.objects
		WHERE NAME = 'Log_AnniversaryEventsCityHome'
			AND TYPE = 'U'
		)
BEGIN
	CREATE TABLE Log_AnniversaryEventsCityHome (
		IdWorkflowEventsCityHome INT Identity(1, 1) PRIMARY KEY
		,IdContact INT NOT NULL
		,IdCalendarEvent INT NULL
		,IdCampaign INT NULL
		,Anniversary DATETIME NULL
		,Active BIT DEFAULT 0
		,LastUpdatedOn DATETIME
		)
END
GO

