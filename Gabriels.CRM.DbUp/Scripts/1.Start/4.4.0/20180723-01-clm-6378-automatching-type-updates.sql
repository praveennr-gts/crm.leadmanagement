IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'ContactLocation'
                 AND COLUMN_NAME = 'Region') 
Alter Table ContactLocation add Region varchar(50)

GO
IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
Drop Procedure usp_CRM_CreateContact

GO
IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
Drop Procedure usp_CRM_UpdateContact

Go

DROP TYPE [dbo].[ContactLocationTVP]
GO

CREATE TYPE [dbo].[ContactLocationTVP] AS TABLE(
	[IdContactLocation] [int] NULL,
	[Name] [varchar](50) NULL,
	[Action] [varchar](20) NULL,
	[Region] [varchar](50) NULL
)
GO


