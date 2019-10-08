UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableListingDocumentPrintOrder', 'true')
WHERE IdAccountGroup = 170
	
GO

IF(db_name()='CRM_DEV')
BEGIN
	DELETE FROM Configuration_SAML_XpressDocsServiceProviders WHERE IdServiceProvider = 2

	IF NOT EXISTS (SELECT 1 FROM Configuration_SAML_XpressDocsServiceProviders WHERE IdWebsite = 170 )
	BEGIN
		-- SET IDENTITY_INSERT to ON.
		SET IDENTITY_INSERT [dbo].[Configuration_SAML_XpressDocsServiceProviders] ON;
		INSERT INTO [dbo].[Configuration_SAML_XpressDocsServiceProviders]
				   ([IdServiceProvider]
				   ,[IssuerId]
				   ,[CompanyId]
				   ,[IdWebsite]
				   ,[SSOHttpRedirectBinding])
			 VALUES
				   (2
				   ,'gts-xcelerate-cire'
				   ,'51d9ee5f'
				   ,170
				   ,'https://www.xpressdocs.com/next/sso/saml.php?company=51d9ee5f')
		-- SET IDENTITY_INSERT to ON.
		SET IDENTITY_INSERT [dbo].[Configuration_SAML_XpressDocsServiceProviders] OFF;

	END

	DELETE FROM Configuration_PrintProviders_XpressDocsPrintProviders WHERE IdPrintProvider = 2

	IF NOT EXISTS (SELECT 1 FROM Configuration_PrintProviders_XpressDocsPrintProviders WHERE IdWebsite = 170 )
	BEGIN
		-- SET IDENTITY_INSERT to OFF.
		SET IDENTITY_INSERT [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders] ON;
		INSERT INTO [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders]
				   ([IdPrintProvider]
				   ,[IdWebsite]
				   ,[PrintApiEndpointUri])
			 VALUES
				   (2
				   ,170
				   ,'https://www.xpressdocs.com/next/web_services/restful/distribution.php')
		-- SET IDENTITY_INSERT to ON.
		SET IDENTITY_INSERT [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders] OFF;

	END

END

IF(db_name()='CRM')
BEGIN
	DELETE FROM Configuration_SAML_XpressDocsServiceProviders WHERE IdServiceProvider = 2

	IF NOT EXISTS (SELECT 1 FROM Configuration_SAML_XpressDocsServiceProviders WHERE IdWebsite = 170 )
	BEGIN
		-- SET IDENTITY_INSERT to ON.
		SET IDENTITY_INSERT [dbo].[Configuration_SAML_XpressDocsServiceProviders] ON;
		INSERT INTO [dbo].[Configuration_SAML_XpressDocsServiceProviders]
				   ([IdServiceProvider]
				   ,[IssuerId]
				   ,[CompanyId]
				   ,[IdWebsite]
				   ,[SSOHttpRedirectBinding])
			 VALUES
				   (2
				   ,'gts-xcelerate-cire'
				   ,'51d9ee5f'
				   ,170
				   ,'https://www.xpressdocs.com/next/sso/saml.php?company=51d9ee5f')
		-- SET IDENTITY_INSERT to ON.
		SET IDENTITY_INSERT [dbo].[Configuration_SAML_XpressDocsServiceProviders] OFF;

	END

	DELETE FROM Configuration_PrintProviders_XpressDocsPrintProviders WHERE IdPrintProvider = 2

	IF NOT EXISTS (SELECT 1 FROM Configuration_PrintProviders_XpressDocsPrintProviders WHERE IdWebsite = 170 )
	BEGIN
		-- SET IDENTITY_INSERT to OFF.
		SET IDENTITY_INSERT [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders] ON;
		INSERT INTO [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders]
				   ([IdPrintProvider]
				   ,[IdWebsite]
				   ,[PrintApiEndpointUri])
			 VALUES
				   (2
				   ,170
				   ,'https://www.xpressdocs.com/next/web_services/restful/distribution.php')
		-- SET IDENTITY_INSERT to ON.
		SET IDENTITY_INSERT [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders] OFF;

	END

END

