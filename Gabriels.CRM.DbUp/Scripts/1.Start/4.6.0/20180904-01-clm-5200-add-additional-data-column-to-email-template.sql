IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'AdditionalData'
          AND Object_ID = Object_ID(N'EmailTemplate'))
BEGIN
    ALTER TABLE EmailTemplate ADD AdditionalData VARCHAR(MAX) NULL
END

