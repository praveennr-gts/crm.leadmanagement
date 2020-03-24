IF OBJECT_ID('Configuration_MyPortfolioUsers') IS NULL
BEGIN

CREATE TABLE Configuration_MyPortfolioUsers(IdWebsite INT NOT NULL ,IdLeadType INT)

ALTER TABLE Configuration_MyPortfolioUsers ADD CONSTRAINT PK_Configuration_MyPortfolio_Users PRIMARY KEY(IdWebsite)

END
GO
