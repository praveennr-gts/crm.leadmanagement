IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PaymentTypes'
			AND COLUMN_NAME = '[Description]'
		)
BEGIN
	ALTER TABLE Configuration_PaymentTypes

	DROP COLUMN [Description];
END

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PaymentTypes'
			AND COLUMN_NAME = 'StripeProductId'
		)
BEGIN
	ALTER TABLE Configuration_PaymentTypes

	DROP COLUMN StripeProductId;
END

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PaymentTypes'
			AND COLUMN_NAME = 'TrialPeriodDays'
		)
BEGIN
	ALTER TABLE Configuration_PaymentTypes

	DROP COLUMN TrialPeriodDays;
END

IF (OBJECT_ID('usp_CRM_GetPaymentTypeByProductId') IS NOT NULL)
	DROP PROCEDURE usp_CRM_GetPaymentTypeByProductId
GO
