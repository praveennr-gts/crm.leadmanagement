USE [CRM_Dev_Tag]
GO

/****** Object:  UserDefinedTableType [dbo].[ContactTagTVP]    Script Date: 7/19/2018 4:39:41 PM ******/

IF TYPE_ID('[dbo].[ContactTagTVP]') IS NOT NULL
	DROP TYPE [dbo].[ContactTagTVP]
GO

/****** Object:  UserDefinedTableType [dbo].[ContactTagTVP]    Script Date: 7/19/2018 4:39:41 PM ******/
CREATE TYPE [dbo].[ContactTagTVP] AS TABLE(
	[IdTag] [int] NULL,
	[Name] [varchar](500) NULL,
	[IsPredefined] [bit] NULL,
	[Action] [varchar](20) NULL
)
GO