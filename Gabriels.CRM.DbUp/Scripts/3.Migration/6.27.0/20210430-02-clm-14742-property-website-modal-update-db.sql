IF EXISTS (
		SELECT 1
		FROM Configuration_Feature
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE A
	SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enablePropertyWebsiteThemeGallery', 'true')
	FROM Configuration_Feature A
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT 1
		FROM Configuration_Feature
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE A
	SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enablePropertyWebsite', 'true')
	FROM Configuration_Feature A
	WHERE IdAccountGroup = 618
END
GO