IF EXISTS(
   SELECT 1
   FROM   sys.objects
   WHERE  OBJECT_ID = OBJECT_ID('[dbo].[vw_AppUser_AppUserContexts]')
          AND Type_Desc = 'VIEW'
)
BEGIN
	Drop View [vw_AppUser_AppUserContexts]
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'ContactEmail'
		)
BEGIN
	EXEC SP_RENAME 'Appuser.ContactEmail'
		,'PrimaryEmail'
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'ContactWebsite'
		)
BEGIN
	EXEC SP_RENAME 'Appuser.ContactWebsite'
		,'WebsiteName'
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'ContactMobile'
		)
BEGIN
	EXEC SP_RENAME 'Appuser.ContactMobile'
		,'MobilePhone'
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'AgentTitle'
		)
BEGIN
	ALTER TABLE Appuser ADD AgentTitle [nvarchar] (100)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'AgentLogo'
		)
BEGIN
	ALTER TABLE Appuser ADD AgentLogo [nvarchar] (300)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'Bio'
		)
BEGIN
	ALTER TABLE Appuser ADD Bio [nvarchar] (2000)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'SecondaryEmail'
		)
BEGIN
	ALTER TABLE Appuser ADD SecondaryEmail [nvarchar] (300)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'VideosWithLanguage'
		)
BEGIN
	ALTER TABLE Appuser ADD VideosWithLanguage [nvarchar] (max)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'Title'
		)
BEGIN
	ALTER TABLE Appuser ADD Title [nvarchar] (100)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'PreviewImage'
		)
BEGIN
	ALTER TABLE Appuser ADD PreviewImage [nvarchar] (300)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'VideoUrl'
		)
BEGIN
	ALTER TABLE Appuser ADD VideoUrl [nvarchar] (300)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'YoutubeUrl'
		)
BEGIN
	ALTER TABLE Appuser ADD YoutubeUrl [nvarchar] (300)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'VimeoUrl'
		)
BEGIN
	ALTER TABLE Appuser ADD VimeoUrl [nvarchar] (300)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'PinterestUrl'
		)
BEGIN
	ALTER TABLE Appuser ADD PinterestUrl [nvarchar] (300)
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'AppUser_Addresses'
			)
		)
BEGIN
	CREATE TABLE AppUser_Addresses (
		IdAppUserAddress INT Identity(1, 1)
		,IdAppUser INT
		,Address1 [nvarchar](200)
		,Address2 [nvarchar](200)
		,Country [nvarchar](200)
		,[State] [nvarchar](200)
		,City [nvarchar](200)
		,Neighborhood [nvarchar](200)
		,Zip [nvarchar](200)
		,FOREIGN KEY (IdAppUser) REFERENCES Appuser(IdAppUser)
		)
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'AppUser_Phones'
			)
		)
BEGIN
	CREATE TABLE AppUser_Phones (
		IdAppUserPhone INT Identity(1, 1)
		,IdAppUser INT
		,[OfficePhone] [nvarchar](200)
		,[HomePhone] [nvarchar](200)
		,[Fax] [nvarchar](200)
		,FOREIGN KEY (IdAppUser) REFERENCES Appuser(IdAppUser)
		)
END
GO

