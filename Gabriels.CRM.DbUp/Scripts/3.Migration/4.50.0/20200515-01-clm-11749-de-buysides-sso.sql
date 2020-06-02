-- UPDATE BuySideSSOConfiguration CREDENTIALS
IF(NOT EXISTS(SELECT * FROM Configuration_EnvironmentVariable WHERE VariableName = 'BuySideSSOConfiguration'))
	INSERT INTO Configuration_EnvironmentVariable(VariableName, VariableValue)
	VALUES('BuySideSSOConfiguration', '')

IF(DB_NAME() = 'CRM_DEV')
BEGIN
	UPDATE Configuration_EnvironmentVariable 
	SET VariableValue = '{
    "auth_uri": "https://stage.buyermls.com/oAuth2/authorize.php",
    "token_uri": "https://stage.buyermls.com/oAuth2/token.php",
	"sso_uri": " https://stage.buyermls.com/oAuth2/SSO.php",
    "client_secret": "pR7QNLwg1rNb",
    "client_id": "CpihH2qYuO",
    "scope": "",
    "crm_oauth_path": "buyside_oauth"
}'
	WHERE VariableName = 'BuySideSSOConfiguration'
END
ELSE IF(DB_NAME() = 'CRM' OR DB_NAME() = 'CRM_GTS')
BEGIN
	UPDATE Configuration_EnvironmentVariable 
	SET VariableValue = '{
    "auth_uri": "https://api.buyermls.com/oAuth2/authorize.php",
    "token_uri": "https://api.buyermls.com/oAuth2/token.php",
	"sso_uri": "https://api.buyermls.com/oAuth2/SSO.php",
    "client_secret": "pR7QNLwg1rNb",
    "client_id": "CpihH2qYuO",
    "scope": "",
    "crm_oauth_path": "buyside_oauth"
}'
	WHERE VariableName = 'BuySideSSOConfiguration'
END

GO


