IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'UserDefaultRole'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD UserDefaultRole INT
		,CONSTRAINT fk_UserDefaultRole FOREIGN KEY (UserDefaultRole) REFERENCES Roles (IdRole);
END
GO

UPDATE Configuration_Website_Settings
SET UserDefaultRole = IdRole
FROM Configuration_Website_Settings a
INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
WHERE b.RoleName = 'Default Agent'
GO

UPDATE Configuration_Website_Settings
SET UserDefaultRole = IdRole
FROM Configuration_Website_Settings a
INNER JOIN Roles b ON a.IdWebsite = b.IdWebsite
WHERE b.RoleName = 'PMP – Agent'
	AND b.Idwebsite = 258
GO
