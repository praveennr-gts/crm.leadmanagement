IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'CustomDomain_Renewal'
		)
BEGIN
	CREATE TABLE [dbo].[CustomDomain_Renewal] (
		[Id] [int] IDENTITY(1, 1) NOT NULL
		,[IdAppuser] [int] NULL
		,[DomainName] [nvarchar](300) NULL
		,[DomainExpiredDate] [datetime] NULL
		,[DateCreated] [datetime] NULL
		,[ProcessStatus] [int] NULL
		,[RetryStatus] [int] NULL
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Archive_CustomDomain_Renewal'
		)
BEGIN
	CREATE TABLE [dbo].[Archive_CustomDomain_Renewal] (
		[Id] [int] IDENTITY(1, 1) NOT NULL
		,[IdAppuser] [int] NULL
		,[DomainName] [nvarchar](300) NULL
		,[DomainExpiredDate] [datetime] NULL
		,[DateCreated] [datetime] NULL
		,[ProcessStatus] [int] NULL
		,[RetryStatus] [int] NULL
		)
END