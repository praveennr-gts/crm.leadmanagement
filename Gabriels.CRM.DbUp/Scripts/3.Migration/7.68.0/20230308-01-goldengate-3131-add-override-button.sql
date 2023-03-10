IF NOT EXISTS (SELECT TOP 1 1
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = 'PropertyWebsiteEdits'
        AND COLUMN_NAME = 'PropertyDetails_Override')
BEGIN
	Alter table PropertyWebsiteEdits Add PropertyDetails_Override BIT NOT NULL
END