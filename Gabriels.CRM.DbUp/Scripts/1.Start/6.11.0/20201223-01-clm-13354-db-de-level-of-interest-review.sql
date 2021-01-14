IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_LevelOfInterest'
		)
BEGIN
	CREATE TABLE Configuration_LevelOfInterest (
		IdLevelOfInterest INT IDENTITY(1, 1) NOT NULL
		,[Name] VARCHAR(100) NOT NULL
		,[Key] VARCHAR(120) NOT NULL
		)

	ALTER TABLE Configuration_LevelOfInterest ADD CONSTRAINT PK_Configuration_LevelOfInterest PRIMARY KEY (IdLevelOfInterest)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_LevelOfInterest_Website'
		)
BEGIN
	CREATE TABLE Configuration_LevelOfInterest_Website (
		IdWebsite INT NOT NULL
		,IdLevelOfInterest INT NOT NULL
		)

	ALTER TABLE Configuration_LevelOfInterest_Website ADD CONSTRAINT FK_Configuration_LevelOfInterest_Website_IdLevelOfInterest FOREIGN KEY (IdLevelOfInterest) REFERENCES Configuration_LevelOfInterest (IdLevelOfInterest)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE [name] = 'ContactListingPreferenceTVP'
		)
BEGIN
	CREATE TYPE ContactListingPreferenceTVP AS TABLE (
		[IdListingPreference] [int]
		,[IdListing] [nvarchar](25) NULL
		,[Address1] [nvarchar](150) NULL
		,[Address2] [nvarchar](150) NULL
		,[Country] [nvarchar](30) NULL
		,[State] [nvarchar](50) NULL
		,[City] [nvarchar](50) NULL
		,[Zip] [nvarchar](20) NULL
		,[Bedrooms] [int] NULL
		,[Bathrooms] [int] NULL
		,[MinPrice] [decimal](18, 0) NULL
		,[MaxPrice] [decimal](18, 0) NULL
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE [name] = 'ContactPreferenceTVP'
		)
BEGIN
	CREATE TYPE ContactPreferenceTVP AS TABLE (
		[IdLevelOfInterest] [int] NULL
		,[Budget] [decimal](14, 2) NULL
		)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE [name] IN (
				'SellerPreferenceTVP'
				,'RenterPreferenceTVP'
				,'LandlordPreferenceTVP'
				)
		)
BEGIN
	IF OBJECT_ID('usp_CRM_AddUpdateLandlordPreference') IS NOT NULL
	BEGIN
		DROP PROCEDURE usp_CRM_AddUpdateLandlordPreference
	END

	IF OBJECT_ID('usp_CRM_AddUpdateRenterPreference') IS NOT NULL
	BEGIN
		DROP PROCEDURE usp_CRM_AddUpdateRenterPreference
	END

	IF OBJECT_ID('usp_CRM_AddUpdateSellerPreference') IS NOT NULL
	BEGIN
		DROP PROCEDURE usp_CRM_AddUpdateSellerPreference
	END

	IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
	BEGIN
		DROP PROCEDURE usp_CRM_CreateContact
	END

	IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
	BEGIN
		DROP PROCEDURE usp_CRM_UpdateContact
	END
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE [name] = 'SellerPreferenceTVP'
		)
	DROP TYPE SellerPreferenceTVP
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE [name] = 'RenterPreferenceTVP'
		)
	DROP TYPE RenterPreferenceTVP
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE [name] = 'LandlordPreferenceTVP'
		)
	DROP TYPE LandlordPreferenceTVP
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'LandlordPreference'
		)
	AND NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'LandlordListingPreference'
		)
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM sys.key_constraints S
			WHERE OBJECT_NAME(S.parent_object_id) = 'LandlordPreference'
				AND S.[name] = 'PK_LandlordPreference'
			)
	BEGIN
		ALTER TABLE LandlordPreference

		DROP CONSTRAINT PK_LandlordPreference
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM sys.foreign_keys S
			WHERE OBJECT_NAME(S.parent_object_id) = 'LandlordPreference'
				AND S.[name] = 'FK_LandlordPreference_IdContact'
			)
	BEGIN
		ALTER TABLE LandlordPreference

		DROP CONSTRAINT FK_LandlordPreference_IdContact
	END

	EXEC SP_RENAME 'LandlordPreference.IdPreference'
		,'IdListingPreference'
		,'COLUMN'

	EXEC SP_RENAME 'LandlordPreference'
		,'LandlordListingPreference'

	ALTER TABLE LandlordListingPreference ADD CONSTRAINT PK_LandlordListingPreference PRIMARY KEY (IdListingPreference)

	ALTER TABLE LandlordListingPreference ADD CONSTRAINT FK_LandlordListingPreference_IdContact FOREIGN KEY (IdContact) REFERENCES Contact (IdContact)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'SellerPreference'
		)
	AND NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'SellerListingPreference'
		)
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM sys.key_constraints S
			WHERE OBJECT_NAME(S.parent_object_id) = 'SellerPreference'
				AND S.[name] = 'PK_SellerPreference'
			)
	BEGIN
		ALTER TABLE SellerPreference

		DROP CONSTRAINT PK_SellerPreference
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM sys.foreign_keys S
			WHERE OBJECT_NAME(S.parent_object_id) = 'SellerPreference'
				AND S.[name] = 'FK_SellerPreference_IdContact'
			)
	BEGIN
		ALTER TABLE SellerPreference

		DROP CONSTRAINT FK_SellerPreference_IdContact
	END

	EXEC SP_RENAME 'SellerPreference.IdPreference'
		,'IdListingPreference'
		,'COLUMN'

	EXEC SP_RENAME 'SellerPreference'
		,'SellerListingPreference'

	ALTER TABLE SellerListingPreference ADD CONSTRAINT PK_SellerListingPreference PRIMARY KEY (IdListingPreference)

	ALTER TABLE SellerListingPreference ADD CONSTRAINT FK_SellerListingPreference_IdContact FOREIGN KEY (IdContact) REFERENCES Contact (IdContact)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'RenterPreference'
		)
	AND NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'RenterListingPreference'
		)
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM sys.key_constraints S
			WHERE OBJECT_NAME(S.parent_object_id) = 'RenterPreference'
				AND S.[name] = 'PK_RenterPreference'
			)
	BEGIN
		ALTER TABLE RenterPreference

		DROP CONSTRAINT PK_RenterPreference
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM sys.foreign_keys S
			WHERE OBJECT_NAME(S.parent_object_id) = 'RenterPreference'
				AND S.[name] = 'FK_RenterPreference_IdContact'
			)
	BEGIN
		ALTER TABLE RenterPreference

		DROP CONSTRAINT FK_RenterPreference_IdContact
	END

	EXEC SP_RENAME 'RenterPreference.IdPreference'
		,'IdListingPreference'
		,'COLUMN'

	EXEC SP_RENAME 'RenterPreference'
		,'RenterListingPreference'

	ALTER TABLE RenterListingPreference ADD CONSTRAINT PK_RenterListingPreference PRIMARY KEY (IdListingPreference)

	ALTER TABLE RenterListingPreference ADD CONSTRAINT FK_RenterListingPreference_IdContact FOREIGN KEY (IdContact) REFERENCES Contact (IdContact)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'LandlordPreference'
		)
BEGIN
	CREATE TABLE LandlordPreference (
		IdContact INT NOT NULL
		,IdLevelOfInterest INT
		)

	ALTER TABLE LandlordPreference ADD CONSTRAINT FK_LandlordPreference_IdContact FOREIGN KEY (IdContact) REFERENCES Contact (IdContact)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'SellerPreference'
		)
BEGIN
	CREATE TABLE SellerPreference (
		IdContact INT NOT NULL
		,IdLevelOfInterest INT
		)

	ALTER TABLE SellerPreference ADD CONSTRAINT FK_SellerPreference_IdContact FOREIGN KEY (IdContact) REFERENCES Contact (IdContact)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'RenterPreference'
		)
BEGIN
	CREATE TABLE RenterPreference (
		IdContact INT NOT NULL
		,IdLevelOfInterest INT
		,Budget DECIMAL(14, 2)
		)

	ALTER TABLE RenterPreference ADD CONSTRAINT FK_RenterPreference_IdContact FOREIGN KEY (IdContact) REFERENCES Contact (IdContact)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'RenterBudget'
		)
BEGIN

    IF OBJECT_ID('usp_CRM_LeadActivity_Notification') IS NOT NULL
	DROP PROCEDURE usp_CRM_LeadActivity_Notification

	IF OBJECT_ID('usp_CRM_GetContactById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactById

	IF OBJECT_ID('usp_CRM_RefreshRentalsPipelineInfo') IS NOT NULL
	DROP PROCEDURE usp_CRM_RefreshRentalsPipelineInfo

	IF OBJECT_ID('usp_CRM_RemoveInActiveClientData') IS NOT NULL
	DROP PROCEDURE usp_CRM_RemoveInActiveClientData

	IF OBJECT_ID('usp_CRM_UploadContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact

	IF OBJECT_ID('usp_CRM_UploadContact_BatchUpdate') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact_BatchUpdate

	INSERT INTO RenterPreference (
		IdContact
		,Budget
		)
	SELECT IdContact
		,RenterBudget
	FROM RenterBudget
	WHERE ISNULL(RenterBudget, 0.00) <> 0.00

	DROP TABLE RenterBudget
END
GO
