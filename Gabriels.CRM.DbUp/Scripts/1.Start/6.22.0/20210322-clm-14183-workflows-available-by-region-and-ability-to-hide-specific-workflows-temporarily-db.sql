IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'WorkflowShare'
			)
		)
BEGIN
	CREATE TABLE [dbo].[WorkflowShare] (
		[Id] [int] IDENTITY(1, 1) NOT NULL
		,[IdAppUserContext] [int] NOT NULL
		,[IdWorkflow] [int] NOT NULL
		,[IdRegion] [int] NULL
		,[IdAccount] [int] NULL
		,[IdRole] [int] NULL
		)
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Workflow_Users'
			)
		)
BEGIN
	CREATE TABLE [dbo].[Workflow_Users] (
		[IdWorkflow] [int] NULL
		,[IdAppUser] [int] NULL
		)
END
GO

IF EXISTS (
		SELECT *
		FROM SYS.OBJECTS
		WHERE TYPE = 'D'
			AND NAME = 'DF_DripMarketingWorkflow_Active'
		)
BEGIN
	ALTER TABLE dbo.[DripMarketingWorkflow]

	DROP CONSTRAINT DF_DripMarketingWorkflow_Active
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'DripMarketingWorkflow'
			AND COLUMN_NAME = 'IsShared'
		)
BEGIN
	ALTER TABLE [dbo].[DripMarketingWorkflow] ADD [IsShared] BIT
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'DripMarketingWorkflow'
			AND COLUMN_NAME = 'Status'
		)
BEGIN
	ALTER TABLE [dbo].[DripMarketingWorkflow] ADD [Status] INT
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'DripMarketingWorkflow'
			AND COLUMN_NAME = 'Status'
			AND COLUMN_NAME = 'Active'
		)
BEGIN
	UPDATE [dbo].[DripMarketingWorkflow]
	SET [Status] = CASE 
			WHEN Active = 'Y'
				THEN 10
			ELSE 20
			END
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'DripMarketingWorkflow'
			AND COLUMN_NAME = 'Active'
		)
BEGIN
	ALTER TABLE [dbo].[DripMarketingWorkflow]

	DROP COLUMN Active
END
GO

IF NOT EXISTS (
		SELECT *
		FROM SYS.OBJECTS
		WHERE TYPE = 'F'
			AND NAME = 'Workflow_Users_IdAppUser_FK'
		)
BEGIN
	ALTER TABLE [dbo].[Workflow_Users]
		WITH CHECK ADD CONSTRAINT [Workflow_Users_IdAppUser_FK] FOREIGN KEY ([IdAppUser]) REFERENCES [dbo].[AppUser]([IdAppUser])

	ALTER TABLE [dbo].[Workflow_Users] CHECK CONSTRAINT [Workflow_Users_IdAppUser_FK]
END
GO

IF NOT EXISTS (
		SELECT *
		FROM SYS.OBJECTS
		WHERE TYPE = 'F'
			AND NAME = 'Workflow_Users_IdWorkflow_FK'
		)
BEGIN
	ALTER TABLE [dbo].[Workflow_Users]
		WITH CHECK ADD CONSTRAINT [Workflow_Users_IdWorkflow_FK] FOREIGN KEY ([IdWorkflow]) REFERENCES [dbo].[DripMarketingWorkflow]([IdDripMarketingWorkflow])

	ALTER TABLE [dbo].[Workflow_Users] CHECK CONSTRAINT [Workflow_Users_IdWorkflow_FK]
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_AddEditEmailTemplateShare')
DROP PROCEDURE usp_CRM_AddEditEmailTemplateShare
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_SaveTemplateShareOption')
DROP PROCEDURE usp_CRM_SaveTemplateShareOption
GO

IF type_id('[dbo].[EmailTemplateShareTVP]') IS NOT NULL
	DROP TYPE [dbo].[EmailTemplateShareTVP];

CREATE TYPE [dbo].[ShareTVP] AS TABLE(
	[IdRegion] [int] NULL,
	[IdAccount] [int] NULL,
	[IdRole] [int] NULL
)
GO
