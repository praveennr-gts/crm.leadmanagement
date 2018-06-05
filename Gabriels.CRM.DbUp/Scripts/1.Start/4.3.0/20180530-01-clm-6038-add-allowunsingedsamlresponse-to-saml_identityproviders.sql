--ADD AllowUnsignedSamlResponse COLUMN
IF NOT EXISTS(SELECT 1 FROM sys.columns 
	WHERE Name = N'AllowUnsignedSamlResponse'
	AND Object_ID = Object_ID(N'Configuration_SAML_IdentityProviders'))
BEGIN
    ALTER TABLE Configuration_SAML_IdentityProviders ADD AllowUnsignedSamlResponse BIT NOT NULL default(0)
END
