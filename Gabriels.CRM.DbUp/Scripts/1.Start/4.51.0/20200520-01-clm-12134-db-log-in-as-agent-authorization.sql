IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_LoginAS'
		)
BEGIN
	CREATE TABLE Configuration_LoginAS (
		UserIdRole INT
		,LoginAsIdRole INT
		,CheckAuthorizeLoginAs BIT
		,DisableAuthorizeLoginAs BIT
		)

	ALTER TABLE Configuration_LoginAS ADD CONSTRAINT FK_Configuration_LoginAS_UserIdRole FOREIGN KEY (UserIdRole) REFERENCES Roles (IdRole)

	ALTER TABLE Configuration_LoginAS ADD CONSTRAINT FK_Configuration_LoginAS_LoginAsIdRole FOREIGN KEY (LoginAsIdRole) REFERENCES Roles (IdRole)
END
GO
