UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableUseRoundelImage', 'true')
WHERE IdAccountGroup = 526
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplateToken
		WHERE Token = 'ProfileRoundelImageUrl'
		)
BEGIN
	INSERT INTO EmailTemplateToken (
		Token
		,[Description]
		)
	SELECT 'ProfileRoundelImageUrl'
		,'Agent Rounded Profile Image Url'
END
GO