IF OBJECT_ID('Configuration_EmailProcessStatus') IS NULL
	CREATE TABLE dbo.[Configuration_EmailProcessStatus] (
		[IdEmailProcessStatus] INT NOT NULL
		,[Name] VARCHAR(200) NOT NULL
		,PRIMARY KEY (IdEmailProcessStatus)
		)
GO

INSERT INTO dbo.[Configuration_EmailProcessStatus] (
	[IdEmailProcessStatus]
	,[Name]
	)
VALUES (
	- 10
	,'ScheduledFailed'
	)
	,(
	- 1
	,'Failed'
	)
	,(
	0
	,'ReadyToProcess'
	)
	,(
	2
	,'Processing'
	)
	,(
	3
	,'Preparing'
	)
	,(
	4
	,'Sending'
	)
	,(
	1
	,'Sent'
	)
	,(
	10
	,'Scheduled'
	)
	,(
	100
	,'PendingApproval'
	)
	,(
	- 100
	,'EmailError'
	)
	,(
	5
	,'ListingAfterShowingReminder'
	)
	,(
	7
	,'ListingShowingFeedback'
	)
GO

IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE a
		INNER JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS b ON a.CONSTRAINT_NAME = b.CONSTRAINT_NAME
		WHERE a.TABLE_NAME = 'Queue_EmailNotification'
			AND a.COLUMN_NAME = 'ProcessStatus'
		)
BEGIN
	ALTER TABLE Queue_EmailNotification ADD CONSTRAINT FK_Queue_EmailNotification_ProcessStatus FOREIGN KEY (ProcessStatus) REFERENCES Configuration_EmailProcessStatus (IdEmailProcessStatus);
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE a
		INNER JOIN INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS b ON a.CONSTRAINT_NAME = b.CONSTRAINT_NAME
		WHERE a.TABLE_NAME = 'Queue_DripEmail'
			AND a.COLUMN_NAME = 'ProcessStatus'
		)
BEGIN
	ALTER TABLE Queue_DripEmail ADD CONSTRAINT FK_Queue_DripEmail_ProcessStatus FOREIGN KEY (ProcessStatus) REFERENCES Configuration_EmailProcessStatus (IdEmailProcessStatus);
END
GO

