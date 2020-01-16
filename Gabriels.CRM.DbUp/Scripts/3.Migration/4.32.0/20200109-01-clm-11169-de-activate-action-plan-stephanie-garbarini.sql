DECLARE @IdAppUser INT

SELECT @IdAppUser = IdAppUser
FROM AppUser
WHERE Email = 'stephanie.garbarini@elliman.com'

IF EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Features
		WHERE IdAppUser = @IdAppUser
		)
BEGIN
	UPDATE AppUser_Features
	SET Features = dbo.fn_UpdateConfiguration(Features, 'enableDripMarketing', 'true')
	WHERE IdAppUser = @IdAppUser

	UPDATE AppUser_Features
	SET Features = REPLACE(Features, '{,', '{')
	WHERE IdAppUser = @IdAppUser
END
ELSE
BEGIN
	INSERT AppUser_Features (
		IdAppUser
		,Features
		)
	SELECT @IdAppUser
		,'{"enableDripMarketing":true}'
END
GO
