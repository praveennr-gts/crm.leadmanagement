IF NOT EXISTS(Select 1 FROM Sys.tables Where Name='Configuration_AQApprovers')
CREATE TABLE Configuration_AQApprovers(IdWebSite INT,IdAppUser INT)