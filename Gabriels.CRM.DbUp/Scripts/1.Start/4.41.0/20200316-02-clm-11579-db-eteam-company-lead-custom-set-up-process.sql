IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_LeadActivity'
			AND COLUMN_NAME = 'IsCompanyActivityType'
		)
BEGIN
	ALTER TABLE Configuration_LeadActivity ADD IsCompanyActivityType BIT
END

GO

IF OBJECT_ID('Configuration_LeadActivity_Notification') IS NULL
BEGIN
	Create Table Configuration_LeadActivity_Notification(IdAccountGroup INT,IdAccount INT,IdActivity INT,IdEmailTemplate INT)
		
END

GO

IF OBJECT_ID('Configuration_LeadIdle_ReminderNotification') IS NULL
BEGIN
	Create Table Configuration_LeadIdle_ReminderNotification(IdAccountGroup INT,IdAccount INT,Interval INT,IdEmailTemplate INT,LeadFlag VARCHAR(200))
		
END

GO

IF OBJECT_ID('Log_LeadIdle_ReminderNotification') IS NULL
BEGIN
	Create Table Log_LeadIdle_ReminderNotification(IdContact INT,LogDate DATETIME)
		
END

GO

IF OBJECT_ID('Log_LeadRoutingLeads') IS NULL
BEGIN
	CREATE TABLE [dbo].[Log_LeadRoutingLeads](
	[IdLog] [int] IDENTITY(1,1) NOT NULL,
	[IdLead] [int] NULL,
	[DateRouted] [datetime] NULL,
	[RoutingType] [varchar](100) NULL,
	[IdAppUser] [int] NULL
) 
		
END




