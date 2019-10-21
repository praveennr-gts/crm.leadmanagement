IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ListingDocumentCreationApprovalStatus'
		)
	CREATE TABLE Configuration_ListingDocumentCreationApprovalStatus(IdWebsite INT,IdApprovalStatus INT)
