SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_PropertyWebsiteExpirationNotification]
AS
BEGIN
	DECLARE @FromAddress VARCHAR(200)
		,@ToAddress VARCHAR(200) = ''
		,@Subject VARCHAR(200) = ''
		,@Body NVARCHAR(MAX) = ''
		,@Min INT
		,@Max INT
		,@TempPropertyWebsiteURL VARCHAR(500)
		,@TempDateExpired DATETIME
		,@TempAgentNameFirst VARCHAR(200)
		,@TempAgentEmail VARCHAR(200)
		,@TempDateCreated DATETIME
		,@TempIdListing VARCHAR(200)
		,@TempAddress VARCHAR(300)
		,@TempExpiryDay INT
		,@Year INT = YEAR(GETDATE())
		,@Logo VARCHAR(800)
		,@BccAddress VARCHAR(4000)
		,@HelpAddress VARCHAR(400)
		,@IdWebsite INT
		,@WebsiteURL VARCHAR(800)
		,@OfficeName VARCHAR(400)
		,@OfficeAddress VARCHAR(4000)
		,@IdSMTPConfig INT = NULL
		,@IdEmailTemplate INT
		,@VelocityUrl VARCHAR(500)
	
	DROP TABLE IF EXISTS #PropertyWebsite;
	DROP TABLE IF EXISTS #PropertyWebsite_GGSIR;
	DROP TABLE IF EXISTS #All_GGSIR
	DROP TABLE IF EXISTS #PropertyWebsiteExpiration
	DROP TABLE IF EXISTS #TMP_IdWebsites
	DROP TABLE IF EXISTS #Listing_PropertyWebsite

	CREATE TABLE #PropertyWebsite (
		IdNo INT IDENTITY(1, 1)
		,IdWebsite INT
		,DateCreated DATETIME
		,IdListing VARCHAR(200)
		,PropertyWebsiteURL VARCHAR(500)
		,DateExpired DATETIME
		,FirstAgent VARCHAR(200)
		,AgentNameFirst VARCHAR(200)
		,AgentEmail VARCHAR(200)
		,Address VARCHAR(300)
		)

	CREATE TABLE #PropertyWebsite_GGSIR (
		IdNo INT IDENTITY(1, 1)
		,IdWebsite INT
		,DateCreated DATETIME
		,IdListing VARCHAR(200)
		,PropertyWebsiteURL VARCHAR(500)
		,DateExpired DATETIME
		,FirstAgent VARCHAR(200)
		,AgentNameFirst VARCHAR(200)
		,AgentEmail VARCHAR(200)
		,Address VARCHAR(300)
		)

	CREATE TABLE #All_GGSIR (
		IdNo INT IDENTITY(1, 1)
		,IdWebsite INT
		,DateCreated DATETIME
		,IdListing VARCHAR(200)
		,PropertyWebsiteURL VARCHAR(500)
		,DateExpired DATETIME
		)

	CREATE TABLE #PropertyWebsiteExpiration (
		IdNo INT IDENTITY(1, 1)
		,IdWebsite INT
		,DateCreated DATETIME
		,IdListing VARCHAR(200)
		,PropertyWebsiteURL VARCHAR(500)
		,DateExpired DATETIME
		,FirstAgent VARCHAR(200)
		,AgentNameFirst VARCHAR(200)
		,AgentEmail VARCHAR(200)
		,Address VARCHAR(300)
		,ExpiryDay INT
		,FromAddress VARCHAR(400)
		,BccAddress VARCHAR(4000)
		,HelpAddress VARCHAR(400)
		,OfficeName VARCHAR(400)
		,OfficeAddress VARCHAR(4000)
		,IdEmailTemplate INT
		)

    /*----  Get all Clients Listing property webistes Data ---*/

	SELECT IdWebsite
		,IdListing
		,DateCreated
		,DedicatedDomain
		,DateExpired
		,WebsiteUrl
		,ProcessStatus
		INTO #Listing_PropertyWebsite
	FROM Listing_PropertyWebsite WITH (NOLOCK)
	WHERE IdListing LIKE '%-%'
	

	-------------------------GGSIR-----------------------------------------------------------------------------

	INSERT INTO #All_GGSIR(IdWebsite,  DateCreated, IdListing, PropertyWebsiteURL, DateExpired)
	SELECT DISTINCT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
	FROM #Listing_PropertyWebsite a
	WHERE a.IdListing LIKE '%-%'
		AND IdWebsite=561
		
	--Active Listings
	INSERT INTO #PropertyWebsite_GGSIR
	SELECT DISTINCT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,a.PropertyWebsiteURL
		,a.DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,F.[Address]
	FROM #All_GGSIR a WITH (NOLOCK)
	INNER JOIN [ext].[vw_SIR_Endeca_ListingsByIdWebsite] c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.IdWebsite = LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
	INNER JOIN [ext].[vw_SIR_Endeca_Listings] f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [ext].[vw_SIR_Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON CONVERT(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = c.Idwebsite

	DELETE A 
	FROM #All_GGSIR a
	INNER JOIN #PropertyWebsite_GGSIR b
	ON LTRIM(RTRIM(a.IdListing)) = LTRIM(RTRIM(b.IdListing))

	--Offline Listings
	INSERT INTO #PropertyWebsite_GGSIR
	SELECT DISTINCT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,a.PropertyWebsiteURL
		,a.DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,F.[Address]
	FROM #All_GGSIR a WITH (NOLOCK)
	INNER JOIN [ext].[vw_SIROffline_Endeca_ListingsByIdWebsite] c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.IdWebsite =LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
	INNER JOIN [ext].[vw_SIROffline_Endeca_Listings] f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [ext].[vw_SIROffline_Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON CONVERT(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = c.Idwebsite

	DELETE A 
	FROM #All_GGSIR a
	INNER JOIN #PropertyWebsite_GGSIR b
	ON LTRIM(RTRIM(a.IdListing)) = LTRIM(RTRIM(b.IdListing))

	--Expired Listings
	INSERT INTO #PropertyWebsite_GGSIR
	SELECT DISTINCT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,a.PropertyWebsiteURL
		,a.DateExpired
		,''
		,'Admin'
		,'expirationnotice@ggsir.com'
		,''
	FROM #All_GGSIR a WITH (NOLOCK)

	INSERT INTO #PropertyWebsite (
		IdWebsite
		,DateCreated
		,IdListing
		,PropertyWebsiteURL
		,DateExpired
		,FirstAgent
		,AgentNameFirst
		,AgentEmail
		,[Address]
		)
	SELECT DISTINCT IdWebsite
		,DateCreated
		,IdListing
		,PropertyWebsiteURL
		,DateExpired
		,FirstAgent
		,AgentNameFirst
		,AgentEmail
		,[Address]
	FROM #PropertyWebsite_GGSIR

  --------------------Other Clients-----------------------------------------------------------

	INSERT INTO #PropertyWebsite
	SELECT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,F.Address
	FROM #Listing_PropertyWebsite a 
	INNER JOIN [ext].[vw_SIR_Endeca_ListingsByIdWebsite] c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.IdWebsite = LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
	INNER JOIN [ext].[vw_SIR_Endeca_Listings] f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [ext].[vw_SIR_Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON CONVERT(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = c.Idwebsite
	WHERE a.IdListing LIKE '%-%'
		AND a.IdWebsite <> 561

	INSERT INTO #PropertyWebsite
	SELECT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN 'http://'+DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,f.Address
	FROM #Listing_PropertyWebsite a 
	INNER JOIN [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.IdWebsite = LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
	INNER JOIN [ext].[vw_CIRE_Endeca_Listings] f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [ext].[vw_CIRE_Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON CONVERT(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = c.Idwebsite
	WHERE a.IdListing LIKE '%-%'

	INSERT INTO #PropertyWebsite
	SELECT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN 'http://'+DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,F.Address
	FROM #Listing_PropertyWebsite a 
	INNER JOIN [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.IdWebsite =LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
	INNER JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [ext].[vw_IndBrokersG2_Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON CONVERT(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = c.Idwebsite
	WHERE a.IdListing LIKE '%-%'

	INSERT INTO #PropertyWebsite
	SELECT  a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN 'http://'+DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,F.Address
	FROM #Listing_PropertyWebsite a
	INNER JOIN [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.Idwebsite = LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
	INNER JOIN [ext].[vw_CityHomes_Endeca_Listings] f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [ext].[vw_CityHomes_Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON CONVERT(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = c.Idwebsite
	WHERE a.IdListing LIKE '%-%'

	INSERT INTO #PropertyWebsite
	SELECT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN 'http://'+DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,F.Address
	FROM #Listing_PropertyWebsite a
	INNER JOIN [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.IdWebsite = LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
	INNER JOIN [ext].[vw_SIRAffG1_Endeca_Listings] f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [ext].[vw_SIRAffG1_Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON CONVERT(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = c.Idwebsite
	WHERE a.IdListing LIKE '%-%'

	INSERT INTO #PropertyWebsite
	SELECT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN 'http://'+DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,F.Address
	FROM #Listing_PropertyWebsite a
	INNER JOIN [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.IdWebsite =LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
	INNER JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [ext].[vw_IndBrokersG3_Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON CONVERT(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = c.Idwebsite
	WHERE a.IdListing LIKE '%-%'

	INSERT INTO #PropertyWebsite
	SELECT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN 'http://'+DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^')) AS [FirstAgent]
		,e.AgentNameFirst
		,e.AgentEmail
		,F.Address
	FROM #Listing_PropertyWebsite a 
	INNER JOIN [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] c WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = c.IdListing_Web
		AND c.IdWebsite = LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1)
	INNER JOIN [ext].[vw_IndBrokers_Endeca_Listings] f WITH (NOLOCK) ON c.IdListing = f.IdListing
	INNER JOIN [ext].[vw_IndBrokers_Endeca_ListingsAgents] d WITH (NOLOCK) ON c.IdListing_Web = d.IdListing_Web
		AND d.FieldName = 'IdAgents'
	INNER JOIN Cache_Agent e ON CONVERT(VARCHAR, e.IdWebsite) + '-a-' + e.IdAgent = SUBSTRING(d.Value + '^', 0, CHARINDEX('^', d.Value + '^'))
		AND e.IdWebsite = c.Idwebsite
	WHERE a.IdListing LIKE '%-%'

	SELECT DISTINCT IdWebsite
	INTO #TMP_IdWebsites
	FROM Configuration_PropertyWebsiteExpirationNotification
	WHERE IdWebsite <> 0

	INSERT INTO #PropertyWebsiteExpiration
	SELECT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,a.PropertyWebsiteURL
		,a.DateExpired
		,a.FirstAgent
		,a.AgentNameFirst
		,a.AgentEmail
		,a.[Address]
		,b.DayToBeNotified
		,b.FromAddress
		,b.BccAddress
		,b.HelpAddress
		,b.OfficeName
		,b.OfficeAddress
		,b.IdEmailTemplate
	FROM #PropertyWebsite a
	INNER JOIN Configuration_PropertyWebsiteExpirationNotification b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
	WHERE DATEDIFF(DAY, GETDATE(), a.DateExpired) = b.DayToBeNotified
		AND a.IdWebsite = b.Idwebsite
		AND b.Active = 1

	INSERT INTO #PropertyWebsiteExpiration
	SELECT a.IdWebsite
		,a.DateCreated
		,a.IdListing
		,a.PropertyWebsiteURL
		,a.DateExpired
		,a.FirstAgent
		,a.AgentNameFirst
		,a.AgentEmail
		,a.[Address]
		,b.DayToBeNotified
		,b.FromAddress
		,b.BccAddress
		,b.HelpAddress
		,b.OfficeName
		,b.OfficeAddress
		,b.IdEmailTemplate
	FROM #PropertyWebsite a
	LEFT JOIN Configuration_PropertyWebsiteExpirationNotification b WITH (NOLOCK) ON b.IdWebsite = 0
	WHERE DATEDIFF(DAY, GETDATE(), a.DateExpired) = b.DayToBeNotified
		AND a.IdWebsite NOT IN (
			SELECT IdWebsite
			FROM #TMP_IdWebsites
			)
		AND b.Active = 1

	INSERT INTO #PropertyWebsiteExpiration
	SELECT LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1) AS IdWebsite
		,a.DateCreated
		,a.IdListing
		,CASE 
			WHEN ISNULL(DedicatedDomain, '') <> ''
				THEN DedicatedDomain
			ELSE WebsiteUrl
			END AS PropertyWebsiteURL
		,DateExpired
		,EL.IdAgent
		,EL.Agent1Name
		,EL.Agent1Email
		,EL.Address
		,b.DayToBeNotified
		,b.FromAddress
		,b.BccAddress
		,b.HelpAddress
		,b.OfficeName
		,b.OfficeAddress
		,b.IdEmailTemplate
	FROM #Listing_PropertyWebsite a 
	INNER JOIN Configuration_PropertyWebsiteExpirationNotification b WITH (NOLOCK) ON a.IdListing LIKE CAST(b.IdWebsite AS VARCHAR) + '-%offline%'
	INNER JOIN [ext].[vw_PersistentRecords_Endeca_Listings_History] EL WITH (NOLOCK) ON EL.IdRecord_Web = REPLACE(a.IdListing, '-offline', '')
		AND EL.Idwebsite = b.IdWebsite
	WHERE a.ProcessStatus = 1
		AND DATEDIFF(DAY, GETDATE(), DateExpired) = b.DayToBeNotified
		AND b.Active = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM #PropertyWebsiteExpiration
			)
	BEGIN
		SELECT @Min = MIN(IdNo)
			,@Max = MAX(IdNo)
		FROM #PropertyWebsiteExpiration

		WHILE @Min <= @Max
		BEGIN
			SELECT @ToAddress = AgentEmail
				,@TempPropertyWebsiteURL = PropertyWebsiteURL
				,@TempDateExpired = DateExpired
				,@TempAgentNameFirst = AgentNameFirst
				,@TempAgentEmail = AgentEmail
				,@TempDateCreated = DateCreated
				,@TempIdListing = IdListing
				,@TempAddress = Address
				,@TempExpiryDay = ExpiryDay
				,@FromAddress = FromAddress
				,@BccAddress = BccAddress
				,@HelpAddress = HelpAddress
				,@IdWebsite = IdWebsite
				,@OfficeName = OfficeName
				,@OfficeAddress = OfficeAddress
				,@IdEmailTemplate = IdEmailTemplate
			FROM #PropertyWebsiteExpiration
			WHERE IdNo = @Min

			SELECT @Body = Body
			FROM EmailTemplate
			WHERE IdEmailTemplate = @IdEmailTemplate

			SELECT @IdSMTPConfig = CC.IdSMTPConfig
			FROM Configuration_CustomSMTP CC WITH (NOLOCK)
			LEFT JOIN Configuration_WebsitePrimaryAccount CW WITH (NOLOCK) ON CW.IdWebsite = @IdWebsite
			INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON CC.IdAccountGroup = CP.IdAccountGroup
				AND CC.IdAccount = CASE 
					WHEN CW.IdWebsite IS NULL
						THEN CC.IdAccount
					ELSE CP.IdAccount
					END
			WHERE CP.ClientIdWebSite = @IdWebsite
			AND cc.Active = 'Y'

			SELECT TOP 1 @Logo = CF.TemplateHeaderLogo
				,@WebsiteURL = CASE 
					WHEN CP.WebsiteURL LIKE 'http%://%'
						THEN CP.WebsiteURL
					ELSE 'http://' + CP.WebsiteURL
					END
			FROM Configuration_Feature CF WITH (NOLOCK)
			LEFT JOIN Configuration_WebsitePrimaryAccount CW WITH (NOLOCK) ON CW.IdWebsite = @IdWebsite
			INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON CF.IdAccountGroup = CP.IdAccountGroup
				AND CF.IdAccount = CASE 
					WHEN CW.IdWebsite IS NULL
						THEN 0
					ELSE CP.IdAccount
					END
			WHERE CP.ClientIdWebSite = @IdWebsite

			SELECT @VelocityUrl = 'http://' + CC.WebsiteUrl + '/ListingDetail/' + @TempIdListing + '?action=showpropertywebsite'
			FROM Configuration_AccountGroupCRMUrlAssociation CC WITH (NOLOCK)
			LEFT JOIN Configuration_WebsitePrimaryAccount CW WITH (NOLOCK) ON CW.IdWebsite = @IdWebsite
			INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON CC.IdAccountGroup = CP.IdAccountGroup
				AND CC.IdAccount = CASE 
					WHEN CW.IdWebsite IS NULL
						THEN 0
					ELSE CP.IdAccount
					END
			WHERE CP.ClientIdWebSite = @IdWebsite

			IF @IdWebsite = 561
			BEGIN
				SET @Subject = 'Property Website Expiration Notice - ' + COALESCE(@TempAddress, @TempPropertyWebsiteURL, '')
				SET @Body = REPLACE(@Body, '{{Logo}}', COALESCE(REPLACE(@Logo, '/bright/', '/dark/'), ''))
				SET @Body = REPLACE(@Body, '{{WebsiteURL}}', COALESCE(@WebsiteURL, ''))
				SET @Body = REPLACE(@Body, '{{Agent}}', ISNULL(@TempAgentNameFirst, ''))
				SET @Body = REPLACE(@Body, '{{TempExpiryDay}}', ISNULL(@TempExpiryDay, ''))
				SET @Body = REPLACE(@Body, '{{HelpAddress}}', ISNULL(@HelpAddress, ''))
				SET @Body = REPLACE(@Body, '{{TempDateCreated}}', ISNULL((CONVERT(VARCHAR(10), @TempDateCreated, 111)), ''))
				SET @Body = REPLACE(@Body, '{{TempPropertyWebsiteURL}}', ISNULL(@TempPropertyWebsiteURL, ''))
				SET @Body = REPLACE(@Body, '{{TempDateExpired}}', ISNULL((CONVERT(VARCHAR(10), @TempDateExpired, 111)), ''))
				SET @Body = REPLACE(@Body, '{{TempExpiryDay}}', ISNULL(@TempExpiryDay, ''))
				SET @Body = REPLACE(@Body, '{{OfficeName}}', ISNULL(@OfficeName, ''))
				SET @Body = REPLACE(@Body, '{{OfficeAddress}}', ISNULL(@OfficeAddress, ''))
			END
			ELSE
			BEGIN
				SET @Subject = 'Property Website Expiry Notice - ' + COALESCE(@TempAddress, @TempPropertyWebsiteURL, '')
				SET @Body = REPLACE(@Body, '{{Logo}}', COALESCE(@Logo, ''))
				SET @Body = REPLACE(@Body, '{{Name}}', COALESCE(@TempAgentNameFirst, ''))
				SET @Body = REPLACE(@Body, '{{TempPropertyWebsiteURL}}', COALESCE(@TempAddress, @TempPropertyWebsiteURL, ''))
				SET @Body = REPLACE(@Body, '{{TempDateExpired}}', COALESCE((CONVERT(VARCHAR(10), @TempDateExpired, 111)), ''))
				SET @Body = REPLACE(@Body, '{{ListingURL}}', COALESCE(@VelocityUrl, ''))
			END
			

			INSERT INTO Queue_Email (
				FromAddress
				,ReplyToAddress
				,ToAddress
				,BCCAddress
				,[Subject]
				,Body
				,Headers
				,Attachments
				,DateCreated
				,IdSMTPConfig
				)
			VALUES (
				@FromAddress
				,@HelpAddress
				,@ToAddress
				,@BccAddress
				,@Subject
				,@Body
				,''
				,''
				,GETDATE()
				,ISNULL(@IdSMTPConfig, 100)
				)
			SET @Min = @Min + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_PropertyWebsiteExpirationNotification]
	TO [crm]