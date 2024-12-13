IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Listing_PropertyWebsite_CustomDomainRenewal'
		)
BEGIN
	CREATE TABLE [dbo].[Listing_PropertyWebsite_CustomDomainRenewal] (
		[Id] [int] IDENTITY(1, 1) NOT NULL
		,[DomainName] [nvarchar](300) NULL
		,[DomainExpiredDate] [datetime] NULL
		,[DateCreated] [datetime] NULL
		,[ProcessStatus] [int] NULL
		,[RetryStatus] [int] NULL
		)
END