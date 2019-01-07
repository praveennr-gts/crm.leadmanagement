IF EXISTS (
		SELECT *
		FROM sys.tables
		WHERE NAME = 'Configuration_Redis'
		)
	DROP TABLE Configuration_Redis
GO

CREATE TABLE [dbo].[Configuration_Redis](
	[IdWebsite] [int] NOT NULL,
	[Host] [varchar](50) NOT NULL,
	[Port] int NOT NULL,
	[User] [varchar](50) NULL,
	[Password] [varchar](50) NULL
 CONSTRAINT [PK_Configuration_Redis] PRIMARY KEY CLUSTERED 
(
	[IdWebsite] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

ALTER TABLE [dbo].[Configuration_Redis] ADD  CONSTRAINT [DF_Configuration_Redis]  DEFAULT ((1)) FOR [Enabled]
GO

IF (DB_NAME()='CRM' OR DB_NAME()='CRM_TEMP')
BEGIN
	IF( NOT EXISTS(SELECT 1 FROM Configuration_Redis WHERE IdWebsite = 0))
	INSERT INTO Configuration_Redis
	VALUES(0, '172.20.1.30', 6379, NULL, NULL)
END
ELSE
BEGIN
	IF( NOT EXISTS(SELECT 1 FROM Configuration_Redis WHERE IdWebsite = 0))
	INSERT INTO Configuration_Redis
	VALUES(0, '172.20.1.30', 6379, NULL, NULL)
END




