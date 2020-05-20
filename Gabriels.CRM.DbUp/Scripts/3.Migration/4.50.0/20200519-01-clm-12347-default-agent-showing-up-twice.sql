DECLARE @IdRole INT, @Idrole1 INT

SET @IdRole = (
		SELECT Idrole
		FROM roles
		WHERE IdWebsite = 170
			AND RoleName = 'Default Agent'
		)

SET @IdRole1 = (
		SELECT Idrole
		FROM roles
		WHERE IdWebsite = 598
			AND RoleName = 'Default Agent'
		)

UPDATE Configuration_Website_Settings
SET UserDefaultRole = @IdRole
WHERE IdWebsite IN (
		SELECT clientidwebsite
		FROM Cache_ParentAccounts
		WHERE IdWebsite = 170
		)
	AND ISNULL(UserDefaultRole, '') = ''


UPDATE Configuration_Website_Settings
SET UserDefaultRole = @IdRole1
WHERE IdWebsite IN (
		SELECT clientidwebsite
		FROM Cache_ParentAccounts
		WHERE IdWebsite = 598
		)
	AND ISNULL(UserDefaultRole, '') = ''