
IF NOT EXISTS (SELECT 1 
           FROM INFORMATION_SCHEMA.TABLES 
           WHERE TABLE_NAME='Configuration_SpamLeadInquiryIpAddress') 
BEGIN
	CREATE TABLE Configuration_SpamLeadInquiryIpAddress
		(IdSpamIpAddress INT IDENTITY(1,1),
			IdAccountGroup INT,
			IdAccount INT,
			RegionIdWebsite INT,
			IdWebsite INT,
			BlockIpAddress NVARCHAR(100),
			[Comments] VARCHAR(300)
			)
END
GO

IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'SaveLead_Log'
                 AND COLUMN_NAME = 'UserIpAddress')
BEGIN
	ALTER TABLE SaveLead_Log
	Add UserIpAddress NVARCHAR(100)
END
GO


IF NOT EXISTS (SELECT 1 
           FROM INFORMATION_SCHEMA.TABLES 
           WHERE TABLE_NAME='Configuration_ThrottlingLeadInquiry') 
BEGIN
	CREATE TABLE Configuration_ThrottlingLeadInquiry
		(IdThrottlingLeadInquiry INT IDENTITY(1,1),
			IdWebsite INT,
			RestrictDupLeadsBySeconds INT,
			DurationOfIpCountByMin INT,
			LimitLeadsCount INT
			)
			
	INSERT INTO Configuration_ThrottlingLeadInquiry(IdWebsite,RestrictDupLeadsBySeconds,DurationOfIpCountByMin,LimitLeadsCount)
	SELECT 561,10,60,20
END




