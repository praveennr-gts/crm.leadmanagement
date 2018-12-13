-- Production vs all other DBs
IF(db_name()='CRM')
BEGIN
IF NOT EXISTS(SELECT 1 FROM Configuration_EnvironmentVariable WHERE VariableName = 'CRMLeadServiceUrl')
	BEGIN
		INSERT INTO [dbo].[Configuration_EnvironmentVariable]
           ([VariableName]
           ,[VariableValue])
     VALUES
           ('CRMLeadServiceUrl'
           ,'http://crm.service.gabriels.net/LeadService.svc/rest')
	END
END
ELSE 
BEGIN
IF NOT EXISTS(SELECT 1 FROM Configuration_EnvironmentVariable WHERE VariableName = 'CRMLeadServiceUrl')
	BEGIN
		INSERT INTO [dbo].[Configuration_EnvironmentVariable]
           ([VariableName]
           ,[VariableValue])
     VALUES
           ('CRMLeadServiceUrl'
           ,'http://crm-dev.service.gabriels.net/LeadService.svc/rest')
	END
END