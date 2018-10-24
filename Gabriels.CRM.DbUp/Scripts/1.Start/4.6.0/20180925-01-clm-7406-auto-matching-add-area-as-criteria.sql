IF EXISTS (SELECT * FROM sys.procedures WHERE name='usp_CRM_CreateContact')
DROP PROCEDURE usp_CRM_CreateContact

GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name='usp_CRM_UpdateContact')
DROP PROCEDURE usp_CRM_UpdateContact

GO

IF EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactAreaTVP')
DROP TYPE [dbo].[ContactAreaTVP]
GO

/****** Object:  UserDefinedTableType [dbo].[ContactAreaTVP]    Script Date: 9/25/2018 6:05:50 AM ******/
CREATE TYPE [dbo].[ContactAreaTVP] AS TABLE(
	[IdContactArea] [int] NULL,
	[Name] [varchar](50) NULL,
	[Region] [varchar](50) NULL,
	[Action] [varchar](20) NULL	
)

GO

IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'contactarea'
                 AND COLUMN_NAME = 'Region') 
Alter Table contactarea add Region varchar(50)
