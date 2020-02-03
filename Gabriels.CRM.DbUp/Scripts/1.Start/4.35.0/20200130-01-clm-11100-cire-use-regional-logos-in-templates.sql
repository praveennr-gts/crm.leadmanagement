IF OBJECT_ID('Configuration_Region_Feature') IS NULL
BEGIN
	CREATE TABLE [dbo].[Configuration_Region_Feature] (
		[AccountHierarchy] NVARCHAR(400) NOT NULL
		,[TemplateHeaderLogo] VARCHAR(500) NULL CONSTRAINT [PK_Configuration_Region_Feature] PRIMARY KEY CLUSTERED ([AccountHierarchy] ASC) WITH (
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
	[AccountHierarchy]
	,TemplateHeaderLogo
	)
SELECT A.[AccountHierarchy]
	,A.TemplateHeaderLogo
FROM (
	SELECT '170/165/2/169/170/83772' [AccountHierarchy]
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/CIRE_Westchester.png' TemplateHeaderLogo
	
	UNION ALL
	
	SELECT '170/165/2/169/170/83822' [AccountHierarchy]
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/CIRE_NNJ.png' TemplateHeaderLogo
	
	UNION ALL
	
	SELECT '170/165/2/169/170/83872' [AccountHierarchy]
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/CIRE_SEATTLE.png' TemplateHeaderLogo
	) A
LEFT JOIN Configuration_Region_Feature B ON A.[AccountHierarchy] = B.[AccountHierarchy]
WHERE B.[AccountHierarchy] IS NULL
GO
