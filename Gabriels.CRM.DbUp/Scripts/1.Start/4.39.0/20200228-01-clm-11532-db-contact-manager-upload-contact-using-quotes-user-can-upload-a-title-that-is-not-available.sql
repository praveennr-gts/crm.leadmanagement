IF OBJECT_ID('Configuration_ContactTitle') IS NULL
BEGIN
	CREATE TABLE dbo.Configuration_ContactTitle (
		IdContactTitle INT IDENTITY(1, 1)
		,IdWebsite INT
		,Title NVARCHAR(32)
		)

	ALTER TABLE Configuration_ContactTitle ADD CONSTRAINT PK_Configuration_ContactTitle PRIMARY KEY (IdContactTitle)

	EXEC (
			'INSERT INTO Configuration_ContactTitle(IdWebsite,Title)
SELECT  0,''Mr.''
UNION ALL
SELECT  0,''Mrs.''
UNION ALL
SELECT  0,''Ms.''
UNION ALL
SELECT  0,''Dr.''
'
			)
END
GO
