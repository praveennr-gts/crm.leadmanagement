IF OBJECT_ID('Configuration_ElasticSearch') IS NOT NULL
	DELETE FROM Configuration_ElasticSearch
    DROP TABLE Configuration_ElasticSearch
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Configuration_ElasticSearch](
	[IdWebsite] [int] NOT NULL,
	[Enabled] [bit] NOT NULL,
	[Uri_Contacts] [varchar](50) NOT NULL,
	[Uri_Listings] [varchar](50) NOT NULL,
	[Uri_Agents] [varchar](50) NOT NULL,
	[Uri_ExpiredListings] [varchar](50) NOT NULL,
	[Uri_OfflineListings] [varchar](50) NOT NULL,
	[Alias_Contacts] [varchar](50) NOT NULL,
	[Alias_Listings] [varchar](50) NOT NULL,
	[Alias_Agents] [varchar](50) NOT NULL,
	[Alias_ExpiredListings] [varchar](50) NOT NULL,
	[Alias_OfflineListings] [varchar](50) NOT NULL,	
 CONSTRAINT [PK_Configuration_ElasticSearch] PRIMARY KEY CLUSTERED 
(
	[IdWebsite] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Configuration_ElasticSearch] ADD  CONSTRAINT [DF_Configuration_ElasticSearch_Enabled]  DEFAULT ((1)) FOR [Enabled]
GO

INSERT INTO [dbo].[Configuration_ElasticSearch]
           ([IdWebsite]
		   ,[Enabled]
           ,[Uri_Contacts]
           ,[Uri_Listings]
		   ,[Uri_Agents]
		   ,[Uri_ExpiredListings]
		   ,[Uri_OfflineListings]
		   ,[Alias_Contacts]
		   ,[Alias_Listings]
		   ,[Alias_Agents]
		   ,[Alias_ExpiredListings]
		   ,[Alias_OfflineListings])
     VALUES
           (0
		   ,1
           ,'http://172.20.1.63:9200'
           ,'http://172.20.0.53:9200'
		   ,'http://172.20.0.53:9200'
		   ,'http://172.20.0.53:9200'
		   ,'http://172.20.0.53:9200'
		   ,'development-crm-contacts'
		   ,'production-listings'
		   ,'production-agents'
		   ,'production-expired-listings-global'
		   ,'production-listings')
GO


