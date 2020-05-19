DECLARE @IdRole INT

SET @IdRole = (
		SELECT Idrole
		FROM roles
		WHERE IdWebsite = 170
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