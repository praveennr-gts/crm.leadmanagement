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
