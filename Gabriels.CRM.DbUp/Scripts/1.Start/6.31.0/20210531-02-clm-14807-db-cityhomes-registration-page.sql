IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'RegistrationCities'
		)
BEGIN
	CREATE TABLE RegistrationCities (
		IdCity INT IDENTITY(1, 1)
		,DisplayName VARCHAR(100)
		,IdMLSEnabled BIT
		,EmailEnabled BIT
		)

	INSERT INTO RegistrationCities (
		DisplayName
		,IdMLSEnabled
		,EmailEnabled
		)
	SELECT 'Boston MLSPIN'
		,1
		,0
	
	UNION
	
	SELECT 'Philadelphia Bright MLS'
		,1
		,0
	
	UNION
	
	SELECT 'Atalanta GAMLS'
		,1
		,0
	
	UNION
	
	SELECT 'Washington DC Bright MLS'
		,1
		,0
	
	UNION
	
	SELECT 'Miami Miami MLS'
		,1
		,0
	
	UNION
	
	SELECT 'Las Vegas GLVAR'
		,1
		,0
	
	UNION
	
	SELECT 'New York'
		,0
		,1
END

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PaymentTypes'
		)
BEGIN
	CREATE TABLE Configuration_PaymentTypes (
		IdPaymentType INT IDENTITY(1, 1)
		,PaymentType VARCHAR(30)
		,DisplayName VARCHAR(50)
		,Description VARCHAR(200)
		,IdRole INT
		,Cost DECIMAL(10, 2)
		,IsRecurring BIT
		,StripeProductId VARCHAR(200)
		)

	INSERT INTO Configuration_PaymentTypes (
		PaymentType
		,DisplayName
		,IdRole
		,Cost
		,IsRecurring
		)
	SELECT 'Free'
		,'Agent Profile'
		,(
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 618
				AND RoleName = 'FreeSubscriptionAgent'
			)
		,0
		,0
	
	UNION
	
	SELECT 'AgentWebsite'
		,'Agent Website'
		,(
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 618
				AND RoleName = 'AgentWebsiteSubscriptionAgent'
			)
		,0
		,0
	
	UNION
	
	SELECT 'PropertyWebsite'
		,'Property Website'
		,(
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 618
				AND RoleName = 'FreeSubscriptionAgent'
			)
		,5
		,0
	
	UNION
	
	SELECT 'FullVelocity'
		,'Velocity CRM'
		,(
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 618
				AND RoleName = 'FullVelocitySubscriptionAgent'
			)
		,50
		,1
END

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Payments_Logs'
		)
BEGIN
	CREATE TABLE Payments_Logs (
		IdPayment INT IDENTITY(1, 1)
		,IdAppUser INT
		,IdPaymentType INT
		,StripeSessionId VARCHAR(100)
		,InvoiceId VARCHAR(100)
		,InvoiceStatus VARCHAR(100)
		,PaymentIntentId VARCHAR(100)
		,PaymentStatus VARCHAR(100)
		,IdListing VARCHAR(30)
		,AdditionalInfo VARCHAR(500)
		,DateCreated DATETIME
		,DateUpdated DATETIME
		)
END

GO

IF (
		EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'ResetPasswordRequest'
				AND COLUMN_NAME = 'ResetPasswordToken'
			)
		)
BEGIN
	EXEC sp_rename 'ResetPasswordRequest.ResetPasswordToken'
		,'Token'
		,'COLUMN';
END

GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'ResetPasswordRequest'
				AND COLUMN_NAME = 'RequestType'
			)
		)
BEGIN
	ALTER TABLE ResetPasswordRequest ADD RequestType VARCHAR(50)
END
GO

IF (
		EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'ResetPasswordRequest'
			)
		)
BEGIN
	EXEC sp_rename 'ResetPasswordRequest'
		,'TokenRequest'
END


IF OBJECT_ID('usp_CRM_GetResetPasswordRequest') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetResetPasswordRequest
GO