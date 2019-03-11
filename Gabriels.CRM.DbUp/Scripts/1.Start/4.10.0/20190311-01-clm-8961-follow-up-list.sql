IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_FollowUpLead'
		)
	CREATE TABLE Configuration_FollowUpLead (
		IdWebsite INT
		,Rules VARCHAR(1000)
		,DailyRunTime VARCHAR(10)
		,WeeklyRunTime VARCHAR(10)
		,MonthlyRunTime VARCHAR(10)
		)
		
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'FollowUpSMS'
		)
Alter Table AppUser Add FollowUpSMS BIT Default(1)

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'FollowUpEmail'
		)
Alter Table AppUser Add FollowUpEmail BIT Default(1)

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'FollowUpCalendar'
		)
Alter Table AppUser Add FollowUpCalendar BIT Default(1)

GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'FollowUpLeadTVP')
CREATE TYPE [dbo].[FollowUpLeadTVP] AS TABLE(
	Name VARCHAR(200),
	StatusName VARCHAR(200),
	Email VARCHAR(200),
	Phone VARCHAR(200)
)

