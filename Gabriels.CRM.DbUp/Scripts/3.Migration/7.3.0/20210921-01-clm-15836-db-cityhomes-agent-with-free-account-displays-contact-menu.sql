UPDATE Role_Features
SET Features = dbo.fn_UpdateConfiguration(Features, 'enableMarkEmailAsSpam', 'false')
WHERE IdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 618
			AND RoleName = 'FreeSubscriptionAgent'
		)
GO