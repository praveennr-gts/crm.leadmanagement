IF OBJECT_ID(N'Configuration_Website_PaymentTypes', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_Website_PaymentTypes (
		IdPaymentType INT NOT NULL
		,IdWebsite INT NOT NULL
		,IdRole INT
		)
END
GO

ALTER TABLE Configuration_PaymentTypes

DROP COLUMN IdRole;

