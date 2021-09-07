IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'PrintDocuments'
				AND COLUMN_NAME = 'PreviewImageUrl'
			)
		)
BEGIN
	ALTER TABLE PrintDocuments ADD PreviewImageUrl VARCHAR(500)
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'PrintDocuments'
				AND COLUMN_NAME = 'ShouldGeneratePreviewImage'
			)
		)
BEGIN
	ALTER TABLE PrintDocuments ADD ShouldGeneratePreviewImage CHAR(1) DEFAULT('Y')
END
GO

