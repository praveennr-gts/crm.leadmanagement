IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_Multimedia_ManuallyEntered'
		)
BEGIN
	CREATE TABLE EnterListings_Multimedia_ManuallyEntered (
		[IdAccountGroup] [int] NOT NULL,
		[IdAccount] [int] NOT NULL,
		[IdListing] [nvarchar](100) NOT NULL,
		[OrderNo] [int] NOT NULL,
		[Path] [nvarchar](300) NULL,
		[Caption] [nvarchar](200) NULL,
		[Type] [int] NOT NULL,
		[UploaderAppUserId] [int] NULL,
		[Title] [nvarchar](200) NULL,
		[UploadedDate] [datetime] NULL
		)
END
GO


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_Multimedia_Edited'
		)
BEGIN
	CREATE TABLE EnterListings_Multimedia_Edited (
		[IdAccountGroup] [int] NOT NULL,
		[IdAccount] [int] NOT NULL,
		[IdListing] [nvarchar](100) NOT NULL,
		[OrderNo] [int] NOT NULL,
		[Path] [nvarchar](300) NULL,
		[Caption] [nvarchar](200) NULL,
		[Type] [int] NOT NULL,
		[UploaderAppUserId] [int] NULL,
		[Title] [nvarchar](200) NULL,
		[UploadedDate] [datetime] NULL
		)
END
GO

IF type_id('[dbo].[EnterListingsMultimediaTVP]') IS NOT NULL
	DROP TYPE [dbo].[EnterListingsMultimediaTVP];

CREATE TYPE [dbo].[EnterListingsMultimediaTVP] AS TABLE (
	[Path] [nvarchar](300) NULL,
	[OrderNo] [int] NULL,
	[Caption] [nvarchar](200) NULL,
	[Type] [int] NULL,
	[UploaderAppUserId] [int] NULL,
	[Title] [nvarchar](200) NULL,
	[UploadedDate] [datetime] NULL
	)
