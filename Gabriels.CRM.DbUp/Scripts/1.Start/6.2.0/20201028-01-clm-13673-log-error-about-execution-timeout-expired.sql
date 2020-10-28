SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS(SELECT 1 FROM sys.objects WHERE name = 'Cache_ParentAccounts_IN')
BEGIN
	CREATE TABLE [dbo].[Cache_ParentAccounts_IN](
		[IdAccountGroup] [int] NOT NULL,
		[IdAccount] [int] NOT NULL,
		[IdParentAccount] [int] NULL,
		[IdParentAccountTop] [int] NULL,
		[IdAccountPrimary] [int] NULL,
		[IdWebsite] [int] NOT NULL,
		[AccountName] [varchar](300) NULL,
		[WebsiteURL] [varchar](300) NULL,
		[AccountLogo] [nvarchar](300) NULL,
		[PrimaryContactEmail] [varchar](150) NULL,
		[PrimaryContactPhone1] [varchar](25) NULL,
		[PrimaryContactPhone2] [varchar](25) NULL,
		[WebsiteName] [nvarchar](600) NULL,
		[OfficeName] [varchar](500) NULL,
		[AccountHierarchy] [nvarchar](500) NULL,
		[ClientIdWebsite] [int] NULL,
		[LocalSiteURL] [nvarchar](300) NULL,
	 CONSTRAINT [PK_Cache_ParentAccounts_IN] PRIMARY KEY CLUSTERED 
	(
		[IdWebsite] ASC,
		[IdAccount] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	) ON [PRIMARY]
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name = 'IDX_Cache_ParentAccounts_IN')
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_Cache_ParentAccounts_IN] ON [dbo].[Cache_ParentAccounts_IN]
	(
		[IdAccountGroup] ASC,
		[IdAccount] ASC
	)
	INCLUDE([IdAccountPrimary],[IdWebsite]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 100, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.objects WHERE name = 'Cache_ParentAccounts_OUT')
BEGIN
	CREATE TABLE [dbo].[Cache_ParentAccounts_OUT](
		[IdAccountGroup] [int] NOT NULL,
		[IdAccount] [int] NOT NULL,
		[IdParentAccount] [int] NULL,
		[IdParentAccountTop] [int] NULL,
		[IdAccountPrimary] [int] NULL,
		[IdWebsite] [int] NOT NULL,
		[AccountName] [varchar](300) NULL,
		[WebsiteURL] [varchar](300) NULL,
		[AccountLogo] [nvarchar](300) NULL,
		[PrimaryContactEmail] [varchar](150) NULL,
		[PrimaryContactPhone1] [varchar](25) NULL,
		[PrimaryContactPhone2] [varchar](25) NULL,
		[WebsiteName] [nvarchar](600) NULL,
		[OfficeName] [varchar](500) NULL,
		[AccountHierarchy] [nvarchar](500) NULL,
		[ClientIdWebsite] [int] NULL,
		[LocalSiteURL] [nvarchar](300) NULL,
	 CONSTRAINT [PK_Cache_ParentAccounts_OUT] PRIMARY KEY CLUSTERED 
	(
		[IdWebsite] ASC,
		[IdAccount] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	) ON [PRIMARY]
END
GO


IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name = 'IDX_Cache_ParentAccounts_OUT')
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_Cache_ParentAccounts_OUT] ON [dbo].[Cache_ParentAccounts_OUT]
	(
		[IdAccountGroup] ASC,
		[IdAccount] ASC
	)
	INCLUDE([IdAccountPrimary],[IdWebsite]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 100, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
END
GO

DROP TABLE IF EXISTS dbo.Cache_PipelineInfo;

DROP PROCEDURE IF EXISTS dbo.usp_CRM_GetPipelineConnectionString;

