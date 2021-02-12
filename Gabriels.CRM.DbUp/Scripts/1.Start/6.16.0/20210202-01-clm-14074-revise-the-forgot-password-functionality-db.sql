IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'ResetPasswordRequest'
			)
		)
BEGIN
	CREATE TABLE ResetPasswordRequest (
		[IdResetPasswordRequest] INT Identity(1, 1) NOT NULL PRIMARY KEY
		,[Email] NVARCHAR(500) NOT NULL
		,ResetPasswordToken NVARCHAR(500) NOT NULL
		,Active BIT NOT NULL
		,RequestDate DATETIME NOT NULL
		)
END