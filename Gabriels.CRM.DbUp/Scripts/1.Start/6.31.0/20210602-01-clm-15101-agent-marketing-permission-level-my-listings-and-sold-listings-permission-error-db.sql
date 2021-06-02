DECLARE @IdView INT

SET @IdView = (
		SELECT IdView
		FROM VIEWS
		WHERE name = 'ListingManager'
		)

IF EXISTS (
		SELECT 1
		FROM ViewsPermissions
		WHERE IdView = @IdView
		)
BEGIN
	DELETE
	FROM ViewsPermissions
	WHERE idview = @IdView
END

IF EXISTS (
		SELECT 1
		FROM [Views]
		WHERE IdView = @IdView
		)
BEGIN
	DELETE
	FROM [Views]
	WHERE idview = @IdView
		AND Name = 'ListingManager'
END
GO

