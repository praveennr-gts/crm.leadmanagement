IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact'
			AND COLUMN_NAME = 'IdContactStatus'
		)
BEGIN
	ALTER TABLE Contact ADD IdContactStatus INT
END
GO

UPDATE C
SET C.IdContactStatus = L.IdLeadStatus
FROM Contact C
INNER JOIN [Lead] L ON C.IdContact = L.IdContact
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_Contact'
			AND COLUMN_NAME = 'IdContactStatus'
		)
BEGIN
	ALTER TABLE Archive_Contact ADD IdContactStatus INT
END
GO

UPDATE C
SET C.IdContactStatus = L.IdLeadStatus
FROM Archive_Contact C
INNER JOIN [Archive_Lead] L ON C.IdContact = L.IdContact
GO


IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
		WHERE TABLE_NAME = 'Configuration_LeadStatus'
			AND CONSTRAINT_NAME = 'PK_Configuration_LeadStatus'
		)
BEGIN
	ALTER TABLE Configuration_LeadStatus

	DROP CONSTRAINT PK_Configuration_LeadStatus
END
GO

IF OBJECT_ID('Configuration_LeadStatus') IS NOT NULL
	AND OBJECT_ID('Configuration_ContactStatus') IS NULL
BEGIN
	EXEC sp_rename 'Configuration_LeadStatus'
		,'Configuration_ContactStatus';
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
		WHERE TABLE_NAME = 'Configuration_LeadStatus_AppUser'
			AND CONSTRAINT_NAME = 'FK_Configuration_LeadStatus_AppUser_IdAppUser'
		)
BEGIN
	ALTER TABLE Configuration_LeadStatus_AppUser

	DROP CONSTRAINT FK_Configuration_LeadStatus_AppUser_IdAppUser
END
GO

IF OBJECT_ID('Configuration_LeadStatus_AppUser') IS NOT NULL
	AND OBJECT_ID('Configuration_ContactStatus_AppUser') IS NULL
BEGIN
	EXEC sp_rename 'Configuration_LeadStatus_AppUser'
		,'Configuration_ContactStatus_AppUser';

	ALTER TABLE Configuration_ContactStatus_AppUser ADD CONSTRAINT FK_Configuration_ContactStatus_AppUser_IdAppUser FOREIGN KEY (IdAppUser) REFERENCES AppUser (IdAppUser)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ContactStatus'
			AND COLUMN_NAME = 'IdLeadStatus'
		)
BEGIN
	EXEC sp_RENAME 'Configuration_ContactStatus.IdLeadStatus'
		,'IdContactStatus'
		,'COLUMN'

	ALTER TABLE Configuration_ContactStatus ADD CONSTRAINT PK_Configuration_ContactStatus PRIMARY KEY (
		IdWebsite
		,IdContactStatus
		)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ContactStatus_AppUser'
			AND COLUMN_NAME = 'IdLeadStatus'
		)
BEGIN
	EXEC sp_rename 'Configuration_ContactStatus_AppUser.IdLeadStatus'
		,'IdContactStatus'
		,'COLUMN'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactPreference'
			AND COLUMN_NAME = 'IdLeadStatus'
		)
BEGIN
	ALTER TABLE ContactPreference

	DROP COLUMN IdLeadStatus
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ETeamReferralReport'
			AND COLUMN_NAME = 'IdLeadStatus'
		)
BEGIN
	EXEC sp_RENAME 'ETeamReferralReport.IdLeadStatus'
		,'IdContactStatus'
		,'COLUMN'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ActivityTypeStatusUpdateMapping'
			AND COLUMN_NAME = 'IdLeadStatus'
		)
BEGIN
	EXEC sp_RENAME 'Configuration_ActivityTypeStatusUpdateMapping.IdLeadStatus'
		,'IdContactStatus'
		,'COLUMN'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_PawCount_ComparisionReport'
			AND COLUMN_NAME = 'IdLeadStatus'
		)
BEGIN
	EXEC sp_RENAME 'Cache_PawCount_ComparisionReport.IdLeadStatus'
		,'IdContactStatus'
		,'COLUMN'
END
GO

UPDATE Report_Configuration
SET StoredProcedureParams = REPLACE(StoredProcedureParams, 'IdLeadStatus', 'IdContactStatus')
WHERE Active = 'Y'
	AND StoredProcedureParams LIKE '%IdLeadStatus%'
GO

UPDATE Report_Configuration
SET ReportName = 'Contact Status Report'
,StoredProcedureName = REPLACE(StoredProcedureParams, 'LeadStatus', 'ContactStatus')
WHERE Active = 'Y'
	AND ReportName = 'Lead Status Report' AND ReportGroupName = 'Lead Management'
GO
