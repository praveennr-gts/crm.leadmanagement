IF EXISTS (
		SELECT *
		FROM sys.tables
		WHERE NAME = 'Configuration_ElasticSearch'
		)
	DROP TABLE Configuration_ElasticSearch
GO

CREATE TABLE [dbo].[Configuration_ElasticSearch](
	[IdWebsite] [int] NOT NULL,
	[Uri] [varchar](50) NOT NULL,
	[Alias] [varchar](50) NOT NULL,
	[Enabled] [bit] NOT NULL,
 CONSTRAINT [PK_Configuration_ElasticSearch] PRIMARY KEY CLUSTERED 
(
	[IdWebsite] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

ALTER TABLE [dbo].[Configuration_ElasticSearch] ADD  CONSTRAINT [DF_Configuration_ElasticSearch_Enabled]  DEFAULT ((1)) FOR [Enabled]
GO

IF (DB_NAME()='CRM' OR DB_NAME()='CRM_TEMP' OR DB_NAME()='CRM_TEMP_ES')
BEGIN
	IF( NOT EXISTS(SELECT 1 FROM Configuration_ElasticSearch WHERE IdWebsite = 0))
	INSERT INTO Configuration_ElasticSearch
	VALUES(0, 'http://172.20.1.63:9200', 'production-crm-contacts', 1)
END
ELSE
BEGIN
	IF( NOT EXISTS(SELECT 1 FROM Configuration_ElasticSearch WHERE IdWebsite = 0))
	INSERT INTO Configuration_ElasticSearch
	VALUES(0, 'http://172.20.1.63:9200', 'development-crm-contacts', 1)
END




