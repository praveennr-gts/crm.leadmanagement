IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactFamilyMembers'
			AND COLUMN_NAME = 'Email'
		)
BEGIN
	ALTER TABLE ContactFamilyMembers ADD Email VARCHAR(100)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.table_types ST
		INNER JOIN sys.syscolumns SC ON ST.type_table_object_id = SC.id
		WHERE ST.[Name] = 'ContactFamilyMemberTVP'
			AND SC.[Name] = 'Email'
		)
BEGIN
	IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
		DROP PROCEDURE usp_CRM_CreateContact

	IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
		DROP PROCEDURE usp_CRM_UpdateContact

	IF EXISTS (
			SELECT TOP 1 1
			FROM Sys.table_types
			WHERE [name] = 'ContactFamilyMemberTVP'
			)
	BEGIN
		DROP TYPE ContactFamilyMemberTVP
	END

	CREATE TYPE [dbo].[ContactFamilyMemberTVP] AS TABLE (
		[IdContactFamilyMember] INT NULL
		,[FirstName] VARCHAR(32) NULL
		,[LastName] VARCHAR(32) NULL
		,[IdContactRelationshipType] INT NULL
		,[Birthday] DATE NULL
		,[Notes] VARCHAR(MAX) NULL
		,[Action] VARCHAR(20) NULL
		,[Email] VARCHAR(100) NULL
		)
END
GO
