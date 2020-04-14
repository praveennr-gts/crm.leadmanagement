
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_FollowUpLead'
			AND COLUMN_NAME = 'AssignmentType'
		)
BEGIN
	ALTER TABLE Configuration_FollowUpLead ADD AssignmentType VARCHAR(100)

END
GO




