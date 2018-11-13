IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Contact'
			AND COLUMN_NAME = 'IdAppUserConsultant'
		)
BEGIN
	ALTER TABLE Contact ADD IdAppUserConsultant INT

	ALTER TABLE [dbo].[Contact]
		WITH CHECK ADD FOREIGN KEY ([IdAppUserConsultant]) REFERENCES [dbo].[AppUser]([IdAppUser])
END