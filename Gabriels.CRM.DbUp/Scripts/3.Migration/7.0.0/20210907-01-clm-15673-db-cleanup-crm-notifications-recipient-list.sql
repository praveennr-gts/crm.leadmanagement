UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'mrotar@gabriels.net,jeyamurugank@gabriels.net,arusei@gabriels.net,crm_db_team@gabriels.net'
WHERE VariableName = 'InternalEmailAlertRecipients'
GO

UPDATE Configuration_PropertyWebsiteExpirationNotification
SET BccAddress = 'crm_db_team@gabriels.net,Karthik@GABRIELS.NET,website@ggsir.com'
WHERE IdWebsite = 561
GO
