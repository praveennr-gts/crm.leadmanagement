IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_LeadTypes_Roles'
		)
BEGIN
	CREATE TABLE Configuration_LeadTypes_Roles (
		IdRole INT
		,IdLeadType INT
		)
END

GO
