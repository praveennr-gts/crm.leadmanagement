IF(db_name()='CRM')
BEGIN
	IF NOT EXISTS (SELECT 1 FROM Configuration_SAML_XpressDocsServiceProviders WHERE IdWebsite = 526 )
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
				   (1
				   ,'gts-xcelerate-douglas-elliman'
				   ,'289PRUDENT'
				   ,526
				   ,'https://www.xpressdocs.com/next/sso/saml.php?company=289PRUDENT')
		-- SET IDENTITY_INSERT to ON.
		SET IDENTITY_INSERT [dbo].[Configuration_SAML_XpressDocsServiceProviders] OFF;

	END


	IF NOT EXISTS (SELECT 1 FROM Configuration_PrintProviders_XpressDocsPrintProviders WHERE IdWebsite = 526 )
	BEGIN
		-- SET IDENTITY_INSERT to OFF.
		SET IDENTITY_INSERT [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders] ON;
		INSERT INTO [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders]
				   ([IdPrintProvider]
				   ,[IdWebsite]
				   ,[PrintApiEndpointUri])
			 VALUES
				   (1
				   ,526
				   ,'https://www.xpressdocs.com/next/web_services/restful/distribution.php')
		-- SET IDENTITY_INSERT to ON.
		SET IDENTITY_INSERT [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders] OFF;

	END

END

