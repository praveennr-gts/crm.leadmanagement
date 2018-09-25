--ADD NEW COLUMNS
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'DateFormat'
          AND Object_ID = Object_ID(N'Configuration_Feature'))
BEGIN
    ALTER TABLE Configuration_Feature ADD DateFormat NVARCHAR(25) NOT NULL default('MM/dd/yyyy')
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'TimeFormat'
          AND Object_ID = Object_ID(N'Configuration_Feature'))
BEGIN
    ALTER TABLE Configuration_Feature ADD TimeFormat NVARCHAR(25) NOT NULL default('HH:mm')
END

GO

UPDATE Configuration_Feature SET TimeFormat = 'hh:mm A'
WHERE IdAccountGroup = 279