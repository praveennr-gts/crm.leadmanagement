IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactPurchaseType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE ContactPreference ADD [Key] DECIMAL(14, 2)
GO

UPDATE ContactPurchaseType
SET [key] = Lower(dbo.[fn_RemoveInvalidChars](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact_ContactTypes'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Contact_ContactTypes ADD [Key] DECIMAL(14, 2)
GO

UPDATE Contact_ContactTypes
SET [key] = Lower(dbo.[fn_RemoveInvalidChars](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_LifeStyle'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_LifeStyle ADD [Key] DECIMAL(14, 2)
GO

UPDATE a
SET a.[Key] = b.SEOPath
FROM Configuration_LifeStyle a
INNER JOIN [10.80.3.172].RealEstate_Dx.dbo.DX_G_Dim b ON a.NAME = b.DimValName
WHERE b.ParentDimValId = 119350
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PropertyType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_PropertyType ADD [Key] DECIMAL(14, 2)
GO

UPDATE a
SET a.[Key] = b.SEOPath
FROM Configuration_PropertyType a
INNER JOIN [10.80.3.172].RealEstate_Dx.dbo.DX_G_Dim b ON a.NAME = b.DimValName
WHERE b.ParentDimValId = 439964
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ClientCustomerType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_ClientCustomerType ADD [Key] DECIMAL(14, 2)
GO

UPDATE Configuration_ClientCustomerType
SET [key] = Lower(dbo.[fn_RemoveInvalidChars](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PropertyDescriptionType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_PropertyDescriptionType ADD [Key] DECIMAL(14, 2)
GO

UPDATE Configuration_PropertyDescriptionType
SET [key] = Lower(dbo.[fn_RemoveInvalidChars](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactRelationshipTypes'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE ContactRelationshipTypes ADD [Key] DECIMAL(14, 2)
GO

UPDATE ContactRelationshipTypes
SET [key] = Lower(dbo.[fn_RemoveInvalidChars](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactPhoneTypes'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE ContactPhoneTypes ADD [Key] DECIMAL(14, 2)
GO

UPDATE ContactPhoneTypes
SET [key] = Lower(dbo.[fn_RemoveInvalidChars](NAME))
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Channel'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE Configuration_Channel ADD [Key] DECIMAL(14, 2)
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
	ALTER TABLE LeadStatus ADD [Key] DECIMAL(14, 2)
GO

UPDATE LeadStatus
SET [key] = Lower(dbo.[fn_RemoveInvalidChars](NAME))

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadType'
			AND COLUMN_NAME = 'Key'
		)
	ALTER TABLE LeadType ADD [Key] DECIMAL(14, 2)
GO

UPDATE LeadType
SET [key] = Lower(dbo.[fn_RemoveInvalidChars](NAME))