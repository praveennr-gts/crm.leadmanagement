IF OBJECT_ID('Configuration_Region_Feature') IS NULL
BEGIN
	CREATE TABLE [dbo].[Configuration_Region_Feature] (
		[IdWebsite] [int] NOT NULL
		,[TemplateHeaderLogo] [varchar](500) NULL CONSTRAINT [PK_Configuration_Region_Feature] PRIMARY KEY CLUSTERED ([IdWebsite] ASC) WITH (
			PAD_INDEX = OFF
			,STATISTICS_NORECOMPUTE = OFF
			,IGNORE_DUP_KEY = OFF
			,ALLOW_ROW_LOCKS = ON
			,ALLOW_PAGE_LOCKS = ON
			,FILLFACTOR = 100
			) ON [PRIMARY]
		)
END
GO

INSERT INTO Configuration_Region_Feature (
	IdWebsite
	,TemplateHeaderLogo
	)
SELECT A.IdWebsite
	,A.TemplateHeaderLogo
FROM (
	SELECT 600 IdWebsite
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/CIRE_Westchester.png' TemplateHeaderLogo
	
	UNION ALL
	
	SELECT 607 IdWebsite
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/CIRE_NNJ.png' TemplateHeaderLogo
	
	UNION ALL
	
	SELECT 617 IdWebsite
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/CIRE_SEATTLE.png' TemplateHeaderLogo
	) A
LEFT JOIN Configuration_Region_Feature B ON A.IdWebsite = B.IdWebsite
WHERE B.IdWebsite IS NULL
GO
