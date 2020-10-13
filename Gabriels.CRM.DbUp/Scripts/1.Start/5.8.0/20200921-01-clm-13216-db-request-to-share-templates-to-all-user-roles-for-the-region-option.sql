IF OBJECT_ID(N'EmailTemplateShare', N'U') IS NULL
BEGIN
	CREATE TABLE EmailTemplateShare (
		Id INT IDENTITY(1, 1) PRIMARY KEY NOT NULL
		,IdAppUserContext INT NOT NULL
		,IdTemplate INT NOT NULL
		,IdRegion INT
		,IdAccount INT
		,IdRole INT
		)
END
GO

IF TYPE_ID(N'EmailTemplateShareTVP') IS NULL
BEGIN
	CREATE TYPE EmailTemplateShareTVP AS TABLE (
		IdRegion INT
		,IdAccount INT
		,IdRole INT
		)
END
GO