IF (
		EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'PropertyWebsite_Themes'
				AND COLUMN_NAME = 'PreviewThumbnail'
			)
		)
BEGIN
	UPDATE PropertyWebsite_Themes set PreviewThumbnail = REPLACE(PreviewThumbnail,'/themes/','/themethumbnails/')
END
GO