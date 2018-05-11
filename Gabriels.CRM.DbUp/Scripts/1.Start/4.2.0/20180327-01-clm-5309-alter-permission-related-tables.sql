
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Category'
          AND Object_ID = Object_ID(N'Permissions'))
BEGIN
    ALTER TABLE Permissions ADD Category VARCHAR(50) NOT NULL
END

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Name'
          AND Object_ID = Object_ID(N'AppUser_Contexts'))
BEGIN
    ALTER TABLE AppUser_Contexts ADD Name VARCHAR(50) NOT NULL
END


