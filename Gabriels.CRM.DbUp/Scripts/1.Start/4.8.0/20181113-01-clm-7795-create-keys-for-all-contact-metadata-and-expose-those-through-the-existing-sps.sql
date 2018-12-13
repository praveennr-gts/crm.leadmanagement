IF OBJECT_ID('fn_GenerateSlug') IS NOT NULL
	DROP FUNCTION fn_GenerateSlug
GO

CREATE FUNCTION [dbo].[fn_GenerateSlug] (@str VARCHAR(100))
RETURNS VARCHAR(100)
AS
BEGIN
	DECLARE @IncorrectCharLoc SMALLINT

	SET @str = LOWER(@str)
	SET @IncorrectCharLoc = PATINDEX('%[^0-9a-z-]%', @str)

	WHILE @IncorrectCharLoc > 0
	BEGIN
		SET @str = STUFF(@str, @incorrectCharLoc, 1, '-')
		SET @IncorrectCharLoc = PATINDEX('%[^0-9a-z-]%', @str)
	END

	SET @str = REPLACE(REPLACE(REPLACE(@str, ' ', '<>'), '><', ''), '<>', ' ')
	SET @str = REPLACE(REPLACE(REPLACE(@str, '-', '<>'), '><', ''), '<>', '-')
	SET @str = LTRIM(RTRIM(@str));
	SET @str = REPLACE(@str, ' ', '-')

	RETURN @str
END
GO
IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactPurchaseType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE ContactPurchaseType ADD [Key] VARCHAR(200)
GO

UPDATE ContactPurchaseType
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact_ContactTypes'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Contact_ContactTypes ADD [Key] VARCHAR(200)
GO

UPDATE Contact_ContactTypes
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_LifeStyle'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_LifeStyle ADD [Key] VARCHAR(200)
GO

UPDATE a
SET a.[Key] = b.SEOPath
FROM Configuration_LifeStyle a
INNER JOIN [172.20.0.26].RealEstate_Dx.dbo.DX_G_Dim b ON a.NAME = b.DimValName
WHERE b.ParentDimValId = 119350
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PropertyType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_PropertyType ADD [Key] VARCHAR(200)
GO

UPDATE a
SET a.[Key] = b.SEOPath
FROM Configuration_PropertyType a
INNER JOIN [172.20.0.26].RealEstate_Dx.dbo.DX_G_Dim b ON a.NAME = b.DimValName
WHERE b.ParentDimValId = 439964
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ClientCustomerType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_ClientCustomerType ADD [Key] VARCHAR(200)
GO

UPDATE Configuration_ClientCustomerType
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PropertyDescriptionType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_PropertyDescriptionType ADD [Key] VARCHAR(200)
GO

UPDATE Configuration_PropertyDescriptionType
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactRelationshipTypes'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE ContactRelationshipTypes ADD [Key] VARCHAR(200)
GO

UPDATE ContactRelationshipTypes
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactPhoneTypes'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE ContactPhoneTypes ADD [Key] VARCHAR(200)
GO

UPDATE ContactPhoneTypes
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Channel'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_Channel ADD [Key] VARCHAR(200)
GO

UPDATE Configuration_Channel
SET [key] = lower(NAME)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadStatus'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE LeadStatus ADD [Key] VARCHAR(200)
GO

UPDATE LeadStatus
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME +'-'+ CAST(IdLeadStatus AS VARCHAR)))

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE LeadType ADD [Key] VARCHAR(200)
GO

UPDATE LeadType
SET [key] = Lower(dbo.[fn_GenerateSlug](NAME))