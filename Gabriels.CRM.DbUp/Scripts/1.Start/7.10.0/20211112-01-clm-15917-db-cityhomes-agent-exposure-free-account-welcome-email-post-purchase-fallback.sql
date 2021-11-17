IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.sysobjects
		WHERE Name = N'CityHomes_Agent_Fallback_Notification'
		)
BEGIN
	CREATE TABLE CityHomes_Agent_Fallback_Notification (
		Id INT IDENTITY
		,IdAppUser INT
		,IdPaymentType INT
		,PaymentStatus VARCHAR(100)
		,IdListing VARCHAR(100)
		,DateCreated DATETIME
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.sysobjects
		WHERE Name = N'Archive_CityHomes_Agent_Fallback_Notification'
		)
BEGIN
	CREATE TABLE Archive_CityHomes_Agent_Fallback_Notification (
		Id INT
		,IdAppUser INT
		,IdPaymentType INT
		,PaymentStatus VARCHAR(100)
		,IdListing VARCHAR(100)
		,DateCreated DATETIME
		)
END
GO