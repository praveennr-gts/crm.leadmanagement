IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Configuration_LeadConversion_ContactTypes' AND COLUMN_NAME = 'AgentAssociation')
BEGIN
ALTER TABLE Configuration_LeadConversion_ContactTypes ADD AgentAssociation BIT 
END
GO