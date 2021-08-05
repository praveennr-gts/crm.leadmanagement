IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Enhanced_ListingsMultimedia'
				AND COLUMN_NAME = 'UploaderAppUserId'
			)
		)
BEGIN
	ALTER TABLE Enhanced_ListingsMultimedia ADD UploaderAppUserId INT
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Enhanced_ListingsMultimedia'
				AND COLUMN_NAME = 'Title'
			)
		)
BEGIN
	ALTER TABLE Enhanced_ListingsMultimedia ADD Title NVARCHAR(200)
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Enhanced_ListingsMultimedia'
				AND COLUMN_NAME = 'UploadedDate'
			)
		)
BEGIN
	ALTER TABLE Enhanced_ListingsMultimedia ADD UploadedDate DATETIME
END
GO

IF EXISTS (
		SELECT *
		FROM sys.objects
		WHERE type = 'P'
			AND NAME = 'usp_EnhanceListing_Multimedia'
		)
	DROP PROCEDURE usp_EnhanceListing_Multimedia
GO

IF EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND NAME = 'typ_Multimedia'
		)
	DROP TYPE [dbo].[typ_Multimedia]
GO

CREATE TYPE [dbo].[typ_Multimedia] AS TABLE(
	[Path] [nvarchar](300) NULL,
	[OrderNo] [int] NULL,
	[Caption] [nvarchar](200) NULL,
	[Type] [int] NULL,
	[UploaderAppUserId] [int],
	[Title] [nvarchar](200) NULL,
	[UploadedDate] [datetime] NULL 
)
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'EnhanceListing_Multimedia_Log_Photos'
				AND COLUMN_NAME = 'UploaderAppUserId'
			)
		)
BEGIN
	ALTER TABLE EnhanceListing_Multimedia_Log_Photos ADD UploaderAppUserId INT
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'EnhanceListing_Multimedia_Log_Photos'
				AND COLUMN_NAME = 'Title'
			)
		)
BEGIN
	ALTER TABLE EnhanceListing_Multimedia_Log_Photos ADD Title NVARCHAR(200)
END
GO

