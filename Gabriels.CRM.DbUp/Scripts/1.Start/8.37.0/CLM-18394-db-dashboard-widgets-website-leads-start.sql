IF OBJECT_ID(N'BrokerWebsite_WebsiteLeads', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsite_WebsiteLeads (
		[Id] [int] IDENTITY(1, 1) NOT NULL
		,[IdWebsite] [int] NULL
		,[ClientIdWebsite] [int] NULL
		,[IdAccount] [int] NULL
		,[Name] [nvarchar](200) NULL
		,[Email] [nvarchar](200) NULL
		,[Phone] [nvarchar](200) NULL
		,[Message] [nvarchar](max) NULL
		,[IdRecord] [nvarchar](50) NULL
		,[ContactIdAgent] [nvarchar](50) NULL
		,[Title] [varchar](4000) NULL
		,[PropertyThumbnail] [varchar](4000) NULL
		,[Channel] [varchar](50) NULL
		,[SEOUrl] [nvarchar](max) NULL
		,[RecordType] [int] NULL
		,[IdLeadType] [int] NULL
		,[DateCreated] [datetime] NULL
		,[Address] [varchar](4000) NULL
		)
END
GO