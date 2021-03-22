IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_LeadRouting'
			AND COLUMN_NAME = 'AdditionalRoutingAgentList'
		)
BEGIN
	ALTER TABLE Configuration_LeadRouting ADD AdditionalRoutingAgentList VARCHAR(MAX)
END
GO


