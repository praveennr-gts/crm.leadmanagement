IF (
		EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Payments_Logs'
				AND COLUMN_NAME = 'PaymentIntentId'
			)
		)
BEGIN
	EXEC sp_rename 'Payments_Logs.PaymentIntentId'
		,'SubscriptionId'
		,'COLUMN';
END

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Payments_Logs'
				AND COLUMN_NAME = 'SubscriptionEndDate'
			)
		)
BEGIN
	ALTER TABLE Payments_Logs ADD SubscriptionEndDate DATETIME
END
GO