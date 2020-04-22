IF OBJECT_ID('Configuration_BuyerTypes') IS NULL
BEGIN
	CREATE TABLE Configuration_BuyerTypes (
		[Id] INT NOT NULL
		,[IdWebsite] INT NOT NULL
		)

	ALTER TABLE Configuration_BuyerTypes ADD CONSTRAINT FK_Configuration_BuyerTypes_Id FOREIGN KEY (Id) REFERENCES Contact_ContactTypes (IdContactType)
END
GO
