
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Address1'
          AND Object_ID = Object_ID(N'ContactListings'))
BEGIN
    ALTER TABLE ContactListings ADD Address1 [nvarchar](300) NULL
END
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Address2'
          AND Object_ID = Object_ID(N'ContactListings'))
BEGIN
    ALTER TABLE ContactListings ADD Address2 [nvarchar](300) NULL
END
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Country'
          AND Object_ID = Object_ID(N'ContactListings'))
BEGIN
    ALTER TABLE ContactListings ADD Country [nvarchar](60) NULL
END
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'State'
          AND Object_ID = Object_ID(N'ContactListings'))
BEGIN
    ALTER TABLE ContactListings ADD State [nvarchar](100) NULL
END
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'City'
          AND Object_ID = Object_ID(N'ContactListings'))
BEGIN
    ALTER TABLE ContactListings ADD City [nvarchar](100) NULL
END
IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Zip'
          AND Object_ID = Object_ID(N'ContactListings'))
BEGIN
    ALTER TABLE ContactListings ADD Zip [nvarchar](100) NULL
END
