IF OBJECT_ID('Configuration_AdminUrl ') IS NULL
BEGIN
	CREATE TABLE Configuration_AdminUrl (
		IdWebsite INT NOT NULL
		,AdminV4SSOUrl NVARCHAR(2000)
		)

	ALTER TABLE Configuration_AdminUrl ADD CONSTRAINT PK_Configuration_AdminUrl PRIMARY KEY (IdWebsite)
END
GO
