IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Queue_DripEmail'
			AND COLUMN_NAME = 'IdContactTypeGroups'
		)
BEGIN
	ALTER TABLE Queue_DripEmail ADD IdContactTypeGroups VARCHAR(MAX) NOT NULL CONSTRAINT DF_Queue_DripEmail_IdContactTypeGroups DEFAULT ''
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ApprovalQueue_Tasks_EmailDetails'
			AND COLUMN_NAME = 'IdContactTypeGroups'
		)
BEGIN
	ALTER TABLE ApprovalQueue_Tasks_EmailDetails ADD IdContactTypeGroups VARCHAR(MAX) NOT NULL CONSTRAINT DF_ApprovalQueue_Tasks_EmailDetails_IdContactTypeGroups DEFAULT ''
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_Queue_DripEmail'
			AND COLUMN_NAME = 'IdContactTypeGroups'
		)
BEGIN
	ALTER TABLE Archive_Queue_DripEmail ADD IdContactTypeGroups VARCHAR(MAX) NOT NULL CONSTRAINT DF_Archive_Queue_DripEmail_IdContactTypeGroups DEFAULT ''
END
GO