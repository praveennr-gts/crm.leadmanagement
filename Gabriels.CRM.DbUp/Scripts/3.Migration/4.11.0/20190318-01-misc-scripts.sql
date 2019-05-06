--DROP usp_Utility_GetAgentByAuthenticationToken AS WE USE usp_Utility_GetAgentByIdAgentOrAuthenticationToken INSTEAD
IF OBJECT_ID('usp_Utility_GetAgentByAuthenticationToken') IS NOT NULL
    DROP PROCEDURE usp_Utility_GetAgentByAuthenticationToken
GO

--UPDATE GOOGLE CREDENTIALS
IF(DB_NAME() = 'CRM_DEV')
BEGIN
	UPDATE Configuration_EnvironmentVariable 
	SET VariableValue = '{ 	"auth_uri": "https://accounts.google.com/o/oauth2/auth", 	"token_uri": "https://accounts.google.com/o/oauth2/token", 	"client_secret": "QjnQ5U52F8fAomM3QfUBiShr", 	"client_id": "381607292583-ja9is55dqq910afpvf9oj1ed5fco3goq.apps.googleusercontent.com",	"scope": "https://www.googleapis.com/auth/calendar%20https://www.googleapis.com/auth/contacts%20https://www.google.com/m8/feeds",	"crm_oauth_path": "google_oauth" }'
	WHERE VariableName = 'GoogleSyncConfiguration'
END
ELSE IF(DB_NAME() = 'CRM' OR DB_NAME() = 'CRM_GTS')
BEGIN
	UPDATE Configuration_EnvironmentVariable 
	SET VariableValue = '{ 	"auth_uri": "https://accounts.google.com/o/oauth2/auth", 	"token_uri": "https://accounts.google.com/o/oauth2/token", 	"client_secret": "lwyNQw_bdAw09p7NL3taXWfd", 	"client_id": "699592243783-l9ebnjq6b0tmn4mspbl7q5jr6du3k0ev.apps.googleusercontent.com",	"scope": "https://www.googleapis.com/auth/calendar%20https://www.googleapis.com/auth/contacts%20https://www.google.com/m8/feeds",	"crm_oauth_path": "google_oauth" }'
	WHERE VariableName = 'GoogleSyncConfiguration'
END


--UPDATE OFFICE CREDENTIALS
IF(NOT EXISTS(SELECT * FROM Configuration_EnvironmentVariable WHERE VariableName = 'Office365SyncConfiguration'))
	INSERT INTO Configuration_EnvironmentVariable(VariableName, VariableValue)
	VALUES('Office365SyncConfiguration', '')

IF(DB_NAME() = 'CRM_DEV')
BEGIN
	UPDATE Configuration_EnvironmentVariable 
	SET VariableValue = '{ 	"auth_uri": "https://login.microsoftonline.com/common/oauth2/v2.0/authorize", 	"token_uri": "https://login.microsoftonline.com/common/oauth2/v2.0/token", 	"client_secret": "{YbSh2WVRQHT:e/]_+Rq7:ZW^(C0)u:_UPjH)h;IwWG/Z[", 	"client_id": "c3495bd3-2400-4587-89c3-c55eb86ab03e", 	"scope": "openid+offline_access+https://outlook.office.com/Calendars.ReadWrite+https://outlook.office.com/Contacts.ReadWrite+https://outlook.office.com/Mail.Read",	"crm_oauth_path": "office365_oauth" }'
	WHERE VariableName = 'Office365SyncConfiguration'
END
ELSE IF(DB_NAME() = 'CRM' OR DB_NAME() = 'CRM_GTS')
BEGIN
	UPDATE Configuration_EnvironmentVariable 
	SET VariableValue = '{ 	"auth_uri": "https://login.microsoftonline.com/common/oauth2/v2.0/authorize", 	"token_uri": "https://login.microsoftonline.com/common/oauth2/v2.0/token", 	"client_secret": "*}!0&m(})(FPW?v4?z*$d(g(!)*vI!]F%)6]", 	"client_id": "fcbcf23e-8697-420b-9b24-fc3deafeb298", 	"scope": "openid+offline_access+https://outlook.office.com/Calendars.ReadWrite+https://outlook.office.com/Contacts.ReadWrite+https://outlook.office.com/Mail.Read",	"crm_oauth_path": "office365_oauth" }'
	WHERE VariableName = 'Office365SyncConfiguration'
END

GO
--UPDATE DX CLIENT
UPDATE Configuration_EnvironmentVariable
	SET VariableValue = '<serviceModel><name>DXService</name><binding><bindingType>NetTcpBinding</bindingType><name>NetTcpEndpoint</name><closeTimeout>1</closeTimeout><openTimeout>1</openTimeout><receiveTimeout>10</receiveTimeout><sendTimeout>1</sendTimeout><transactionFlow>false</transactionFlow><transferMode>Buffered</transferMode><transactionProtocol>OleTransactions</transactionProtocol><hostNameComparisonMode>StrongWildcard</hostNameComparisonMode><listenBacklog>10</listenBacklog><maxBufferPoolSize>524288</maxBufferPoolSize><maxBufferSize>1065536</maxBufferSize><maxConnections>10</maxConnections><maxReceivedMessageSize>1065536</maxReceivedMessageSize><readerQuotas><maxDepth>32</maxDepth><maxStringContentLength>8192</maxStringContentLength><maxArrayLength>16384</maxArrayLength><maxBytesPerRead>4096</maxBytesPerRead><maxNameTableCharCount>16384</maxNameTableCharCount></readerQuotas></binding><endpoint><name>NetTcpEndpoint</name><address>net.tcp://client-xcelerate.dx-production.gabriels.net/reno/v7.2.0/DXService.svc</address><binding>netTcpBinding</binding><bindingConfiguration>NetTcpEndpoint</bindingConfiguration><contract>DXService.IRenoDxService</contract></endpoint></serviceModel>'
WHERE VariableName = 'DXServiceModelConfiguration'
	