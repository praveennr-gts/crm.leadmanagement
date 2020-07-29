SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_RefreshAgent') IS NOT NULL
	DROP PROCEDURE usp_Cache_RefreshAgent
GO

CREATE PROCEDURE [dbo].[usp_Cache_RefreshAgent]
AS
BEGIN
	SET NOCOUNT ON

	------------------------------------------------------------------------------------------------------------------------------
	-- Agents
	------------------------------------------------------------------------------------------------------------------------------
	BEGIN TRY
		BEGIN TRAN

		----------- Variables -----------
		DECLARE @ChangeThreshold INT = - 50
			,@TRID INT

		----------- Insert Afterloading Agents Into Internal Processing Table -----------
		TRUNCATE TABLE dbo.InternalProcessing_Cache_Agent

		INSERT INTO dbo.InternalProcessing_Cache_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdAgent
			,IdWebsite
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AgentPhoto
			,AgentPhonePrimary
			,AgentPhoneOffice
			,AgentPhoneMobile
			,AgentUrl
			,AgentProfile
			,AgentTitle
			,AgentDesignation
			,AgentFax
			,AgentDecodeSpokenLanguages
			,GTSAgentId
			,ExternalLinkHandler
			,IdTeam
			,CodeAgentType
			,IdAgentForeignKey
			,AgentPhoneBroker
			) (
			SELECT AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdAgent
			,IdWebsite
			,LTRIM(RTRIM(AgentNameFirst))
			,LTRIM(RTRIM(AgentNameLast))
			,AgentEmail
			,AgentPhoto
			,AgentPhonePrimary
			,AgentPhoneOffice
			,AgentPhoneMobile
			,AgentUrl
			,AgentProfile
			,AgentTitle
			,AgentDesignation
			,AgentFax
			,AgentDecodeSpokenLanguages
			,GTSAgentId
			,ExternalLinkHandler
			,IdTeam
			,CodeAgentType
			,IdAgentForeignKey
			,AgentPhoneBroker FROM vw_Afterloading_Agents a WITH (NOLOCK) WHERE EXISTS (
				SELECT 1
				FROM Cache_AccountGroup WITH (NOLOCK)
				WHERE IdAccountGroup = a.IdAccountGroup
				)
		
		UNION ALL
			
			SELECT AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdAgent
			,IdWebsite
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AgentPhoto
			,AgentPhonePrimary
			,AgentPhoneOffice
			,AgentPhoneMobile
			,AgentUrl
			,AgentProfile
			,AgentTitle
			,AgentDesignation
			,''
			,''
			,''
			,''
			,NULL
			,NULL
			,NULL
			,NULL FROM Auxiliary_Agent WITH (NOLOCK) WHERE Active = 'Y'
			)

		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhonePrimary = REPLACE(ISNULL(AgentPhonePrimary, ''), '+1 ', '')
			,AgentPhoneOffice = REPLACE(ISNULL(AgentPhoneOffice, ''), '+1 ', '')
			,AgentPhoneMobile = REPLACE(ISNULL(AgentPhoneMobile, ''), '+1 ', '')
		WHERE IdWebSite = 561

		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhonePrimary = AgentPhoneMobile
		WHERE IdWebSite = 561
			AND ISNULL(AgentPhonePrimary, '') = ''

		----------- List SIR - Cache_Agent - Phone Format Update -----------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhonePrimary = CASE 
				WHEN AgentPhoneMobile IS NOT NULL
					AND LEN(AgentPhoneMobile) = 15
					AND SUBSTRING(AgentPhoneMobile, 1, 3) = '+1 '
					THEN SUBSTRING(AgentPhoneMobile, 4, 3) + ' ' + SUBSTRING(AgentPhoneMobile, 8, 3) + '-' + SUBSTRING(AgentPhoneMobile, 12, 4)
				WHEN AgentPhonePrimary IS NOT NULL
					AND LEN(AgentPhonePrimary) = 15
					AND SUBSTRING(AgentPhonePrimary, 1, 3) = '+1 '
					THEN SUBSTRING(AgentPhonePrimary, 4, 3) + ' ' + SUBSTRING(AgentPhonePrimary, 8, 3) + '-' + SUBSTRING(AgentPhonePrimary, 12, 4)
				ELSE AgentPhonePrimary
				END
		WHERE IdWebSite = 479

		--------------BHHS NJ - Agent Phone Primary Mapping---------------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhonePrimary = ISNULL(NULLIF(AgentPhonePrimary, ''), ISNULL(NULLIF(AgentPhoneMobile, ''), AgentPhoneOffice))
		WHERE Idwebsite = 514

		---------------Kuper SIR - Agent Phone Primary field changed to this ###.###.#### Format-------------------------
		----https://workflow.gabriels.net/browse/CLM-2789
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhonePrimary = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhonePrimary, ''), '+1', '')))
			,AgentPhoneOffice = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhoneOffice, ''), '+1', '')))
			,AgentPhoneMobile = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhoneMobile, ''), '+1', '')))
		WHERE IdWebsite = 452

		---------------British Virgin Islands Office Phone Number Update for this Format +1 ###.###.####-------------------------
		---------------https://workflow.gabriels.net/browse/CLM-3107-------------------------------------------------------------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhoneOffice = CASE 
				WHEN AgentPhoneOffice IS NOT NULL
					AND LEN(AgentPhoneOffice) = 11
					THEN REPLACE(SUBSTRING(AgentPhoneOffice, 1, 1), '1', '+1') + ' ' + SUBSTRING(AgentPhoneOffice, 2, 3) + '.' + SUBSTRING(AgentPhoneOffice, 5, 3) + '.' + SUBSTRING(AgentPhoneOffice, 8, 4)
				ELSE AgentPhoneOffice
				END
		WHERE IdWebSite = 437

		-----------Rodeo Realty - Update the AgentLicenseNumber----------------------------------------------------------------------
		---https://workflow.gabriels.net/browse/GTSDATA-2874-------------------------------------------------------------------------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentTitle = REPLACE(AgentTitle, 'CalBRE#', 'CalBRE License Number: ')
		WHERE IdWebsite = 546
			AND ISNULL(AgentTitle, '') <> ''

		-------List SIR Agent Title Replace---------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentTitle = REPLACE(AgentTitle, 'HI License ', '')
		WHERE IdWebsite = 479

		----CORE Agent Title Change-----
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentTitle = REPLACE(AgentTitle, 'Licensed Associate Real Estate Broker', 'Lic. Assoc. RE Broker.')
		WHERE IdWebsite = 562

		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentTitle = REPLACE(AgentTitle, 'Licensed Real Estate Salesperson', 'Lic. RE Salesperson')
		WHERE IdWebsite = 562

		---- Rodeo Agent Name Change------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentNameFirst = 'Brad'
			,AgentNameLast = 'Jan'
		WHERE IdAccountGroup = 546
			AND AgentNameFirst = 'Bradley'
			AND AgentNameLast = 'Janis'

		------AFH -- Remove +1 in Office and phone primary-------------------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhonePrimary = LTRIM(RTRIM(REPLACE(AgentPhonePrimary, '+1 ', '')))
			,AgentPhoneOffice = LTRIM(RTRIM(REPLACE(AgentPhoneOffice, '+1 ', '')))
			,AgentPhoneMobile = LTRIM(RTRIM(REPLACE(AgentPhoneMobile, '+1 ', '')))
		WHERE IdWebsite = 258

		----------------------------------------------------------------------------------
		--LIST SIR Agent Designation Converted to Abbreviation
		----------------------------------------------------------------------------------
		UPDATE a
		SET a.AgentDesignation = b.AgentDesignation
		FROM dbo.InternalProcessing_Cache_Agent a
		INNER JOIN dbo.AgentDesignation b ON a.IdAgent = b.Idagent
			AND a.IdWebsite = b.IdWebsite

		----Today SIR Agent Jane Longley-Martins Photo update
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhoto = 'https://s3.amazonaws.com/gtsmedia/[1b691a02-b4b1-459c-b607-2c6997c0f082]Jane.jpg'
			,AgentTitle = 'CA BRE #01038422'
		WHERE IdWebsite = 397
			AND IdAgent = '887-4019103'

		----The J. Edward Group name change
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhoto = 'https://s3.amazonaws.com/xcelerate.media/%5Bed809491-ee31-4182-9442-1ef8ca8b6808%5Djone_rodeo.jpg'
			,AgentEmail = 'info@jedwardgroup.com'
		WHERE IdWebsite = 546
			AND IdAgent = '555-me305075'
			AND IdAccount = 555
			AND IdAccountGroup = 546

		--------------	DECKER BULLOCK SIR - EMAIL CHANGE ---------------------------------	
		UPDATE a
		SET AgentEmail = REPLACE(AgentEmail, '@sothebysrealty.com', '@sir.com')
		FROM dbo.InternalProcessing_Cache_Agent a
		WHERE IdWebsite IN (
				561
				,198
				)

		----------------- KLSIR Agents - EMAIL CHANGE ---------------------------------------
		--------- https://workflow.gabriels.net/browse/CLM-3078 -----------------------------
		--   Update a set AgentEmail = REPLACE(AgentEmail,'@sothebysrealty.com','@klsir.com') 
		--from dbo.InternalProcessing_Cache_Agent a Where IdWebsite=274
		-------------- ST Martin SIR - Email Change --------------------------------------
		UPDATE a
		SET AgentEmail = 'michele@stmartinsothebysrealty.com'
		FROM dbo.InternalProcessing_Cache_Agent a
		WHERE IdWebsite = 474
			AND IdAgent = '83146-68953664'

		--------------BHHSNJ - AgentTitle Population----------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentTitle = ISNULL(AgentTitle, 'Sales Professional')
		WHERE IdWebsite = 514

		----------Rodeo Realty  - Agent mobile number to be displyed as Officie Phone Number--------------
		----------https://workflow.gabriels.net/browse/IRR-63--------------------------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET Agentphoneoffice = ISNULL(NULLIF(AgentPhoneMobile, ''), AgentPhoneOffice)
		WHERE Idwebsite = 546

		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentEmail = 'dvanwynen@hgchristie.com'
		WHERE IdAgent = '82278-me44142'
			AND IdWebsite = 529

		---DECRMDEV-1239 
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentEmail = 'deniroteam@elliman.com'
		WHERE GTSAgentId = 'df1810121758526556189'
			AND IdAccountGroup = 526

		------- PeaceSIR - Email Change -------------------------
		UPDATE A
		SET AgentEmail = REPLACE(AgentEmail, '@sothebysrealty.com', '@peacesir.com')
		FROM dbo.InternalProcessing_Cache_Agent A
		WHERE IdWebsite = 553

		---Rodeo Realty AgentTitle Update
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentDesignation = AgentTitle
		WHERE IdWebsite = 546

		UPDATE InternalProcessing_Cache_Agent
		WITH (ROWLOCK)

		SET IdWebsite = 398
		WHERE IdAccount = 83623
			AND IdWebsite = 288

		--------- TTR SIR ---- update AgentPhoneOffice -------
		UPDATE dbo.InternalProcessing_Cache_Agent
		SET AgentPhoneOffice = ISNULL(AgentPhonePrimary, '')
		WHERE IdWebsite = 279
			AND ISNULL(AgentPhoneOffice, '') = ''

		UPDATE InternalProcessing_Cache_Agent
		WITH (ROWLOCK)

		SET AgentUrl = ''
		WHERE IdWebsite = 198

		---https://workflow.gabriels.net/browse/CLM-10289
		DELETE CA
		FROM InternalProcessing_Cache_Agent CA
		INNER JOIN Appuser AU ON CA.AgentNameFirst = AU.FirstName
			AND CA.AgentNameLast = AU.LastName
			AND CA.IdAccountGroup = AU.IdAccountGroup
		INNER JOIN AppUser_Contexts AC ON AU.IdAppUser = AC.IdAppUser
		INNER JOIN AppUser_Context_Roles AR ON AC.IdAppUserContext = AR.IdAppUserContext
		INNER JOIN Roles R ON AR.IdRole = R.IdRole
		WHERE R.RoleName IN (
				'City Realty Manager'
				,'Clearing Center Manager'
				)
			AND R.IdWebsite = 526
			AND CA.IdAccountGroup = 526

		--https://workflow.gabriels.net/browse/CLM-11722
		DELETE
		FROM InternalProcessing_Cache_Agent
		WHERE IdWebsite = 539

		---https://workflow.gabriels.net/browse/CLM-12314
		Update InternalProcessing_Cache_Agent
		Set AgentEmail=LEFT(AgentEmail, CHARINDEX('^',AgentEmail) - 1)
		Where AgentEmail LIKE '%^%'

		----------- Compare Old And New Agent Counts -----------
		SELECT AdminGroup
			,COUNT(*) AS Num
		INTO #OldCounts
		FROM Cache_Agent WITH (NOLOCK)
		GROUP BY AdminGroup

		SELECT AdminGroup
			,COUNT(*) AS Num
		INTO #NewCounts
		FROM InternalProcessing_Cache_Agent WITH (NOLOCK)
		GROUP BY AdminGroup

		SELECT AdminGroup = ISNULL(a.AdminGroup, b.AdminGroup)
			,OldNum = ISNULL(a.Num, 0)
			,NewNum = ISNULL(b.Num, 0)
			,Change = CASE 
				WHEN ISNULL(a.Num, 0) = 0
					AND ISNULL(b.Num, 0) > 0
					THEN 100.00
				WHEN ISNULL(a.Num, 0) > 0
					AND ISNULL(b.Num, 0) = 0
					THEN - 100.00
				WHEN ISNULL(a.Num, 0) = 0
					AND ISNULL(b.Num, 0) = 0
					THEN 0.00
				ELSE CONVERT(DECIMAL(5, 2), ((ISNULL(b.Num, 0) - ISNULL(a.Num, 0)) * 100.0) / (ISNULL(a.Num, 1) * 1.0))
				END
		INTO #CountSummary
		FROM #OldCounts a
		FULL OUTER JOIN #NewCounts b ON a.AdminGroup = b.AdminGroup

		----------- Replace Old Agents With New If No Drastic Drops Occurred -----------
		DELETE a
		FROM Cache_Agent a
		WHERE EXISTS (
				SELECT *
				FROM #CountSummary
				WHERE AdminGroup = a.AdminGroup
					AND Change > @ChangeThreshold
				)

		INSERT INTO dbo.Cache_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdAgent
			,IdWebsite
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AgentPhoto
			,AgentPhonePrimary
			,AgentPhoneOffice
			,AgentPhoneMobile
			,AgentUrl
			,AgentProfile
			,AgentTitle
			,AgentDesignation
			,GTSAgentId
			,ExternalLinkHandler
			,IdTeam
			,CodeAgentType
			,IdAgentForeignKey
			,AgentPhoneBroker
			)
		SELECT AdminGroup
			,IdAccount
			,IdAccountGroup
			,LOWER(IdAgent)
			,IdWebsite
			,AgentNameFirst
			,AgentNameLast
			,LOWER(LTRIM(RTRIM(AgentEmail)))
			,AgentPhoto
			,AgentPhonePrimary
			,AgentPhoneOffice
			,AgentPhoneMobile
			,AgentUrl
			,AgentProfile
			,AgentTitle
			,AgentDesignation
			,GTSAgentId
			,ExternalLinkHandler
			,IdTeam
			,CodeAgentType
			,IdAgentForeignKey
			,AgentPhoneBroker
		FROM InternalProcessing_Cache_Agent a WITH (NOLOCK)
		WHERE EXISTS (
				SELECT *
				FROM #CountSummary
				WHERE AdminGroup = a.AdminGroup
					AND Change > @ChangeThreshold
				)

		UPDATE a
		SET a.AccountHierarchy = b.AccountHierarchy
		FROM Cache_Agent a WITH (NOLOCK)
		INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.idaccount = b.idaccount
			AND a.IdAccountGroup = b.IdAccountGroup

		UPDATE a
		SET A.AccountHierarchy = CP.AccountHierarchy
		FROM Cache_Agent A
		INNER JOIN Cache_ParentAccounts CP ON A.IdAccountGroup = CP.IdAccountGroup
			AND CP.IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)
		INNER JOIN Configuration_WebsitePrimaryAccount CW ON CP.IdWebsite = CW.IdWebsite

		---------------------------------------------------------------------------------------------------------------------------------------------------------
		------------------------------- Inserted New AFH Agent in ContactGroup -----------------------------------------------------------------------------
		IF CONVERT(VARCHAR(10), GETDATE(), 108) > '07:00:00'
			AND CONVERT(VARCHAR(10), GETDATE(), 108) < '11:00:00'
		BEGIN
			CREATE TABLE #New_AFHAgent (
				Id INT Identity
				,IdContactGroup INT
				,AgentNamefirst VARCHAR(50)
				,AgentNameLast VARCHAR(50)
				,AgentEmail VARCHAR(300)
				,AgentPhone VARCHAR(300)
				,Tag VARCHAR(300)
				)

			INSERT INTO #New_AFHAgent (
				IdContactGroup
				,AgentNamefirst
				,AgentNameLast
				,AgentEmail
				,AgentPhone
				,Tag
				)
			SELECT 334
				,Agentnamefirst
				,Agentnamelast
				,ISNULL(AgentEmail, '')
				,COALESCE(Agentphoneprimary, AgentPhoneoffice, Agentphonemobile)
				,'AFH Agents Buckhead'
			FROM Cache_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 10
				AND idaccount = 948
				AND Idwebsite = 258

			INSERT INTO #New_AFHAgent (
				IdContactGroup
				,AgentNamefirst
				,AgentNameLast
				,AgentEmail
				,AgentPhone
				,Tag
				)
			SELECT 333
				,Agentnamefirst
				,Agentnamelast
				,ISNULL(AgentEmail, '')
				,COALESCE(Agentphoneprimary, AgentPhoneoffice, Agentphonemobile)
				,'AFH Agents Intown'
			FROM Cache_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 10
				AND idaccount = 1486
				AND Idwebsite = 258

			INSERT INTO #New_AFHAgent (
				IdContactGroup
				,AgentNamefirst
				,AgentNamelast
				,AgentEmail
				,AgentPhone
				,Tag
				)
			SELECT 332
				,Agentnamefirst
				,Agentnamelast
				,ISNULL(AgentEmail, '')
				,COALESCE(Agentphoneprimary, AgentPhoneoffice, Agentphonemobile)
				,'AFH Agents NorthAtlanta'
			FROM Cache_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 10
				AND idaccount = 913
				AND Idwebsite = 258

			-----------------------------------------------------------------------------------------------------------	
			DECLARE @IdContact VARCHAR(MAX)
				,@IdContact1 VARCHAR(MAX)
				,@IdContact2 VARCHAR(MAX)

			SET @IdContact = (
					SELECT STUFF((
								SELECT ',' + CAST(IdContact AS VARCHAR)
								FROM dbo.Contact WITH (NOLOCK)
								WHERE IdContactGroup = 334
									AND LTRIM(RTRIM(Email)) NOT IN (
										SELECT LTRIM(RTRIM(AgentEmail))
										FROM #New_AFHAgent
										WHERE IdContactGroup = 334
										)
								FOR XML PATH('')
								), 1, 1, '')
					)

			IF (ISNULL(@IdContact, '') <> '')
			BEGIN
				UPDATE Contact
				SET Active = 0
				WHERE IdContact IN (
						SELECT Value
						FROM dbo.Split(@IdContact, ',')
						)
			END

			SET @IdContact1 = (
					SELECT STUFF((
								SELECT ',' + CAST(IdContact AS VARCHAR)
								FROM dbo.Contact WITH (NOLOCK)
								WHERE IdContactGroup = 333
									AND LTRIM(RTRIM(Email)) NOT IN (
										SELECT LTRIM(RTRIM(AgentEmail))
										FROM #New_AFHAgent
										WHERE IdContactGroup = 333
										)
								FOR XML PATH('')
								), 1, 1, '')
					)

			IF (ISNULL(@IdContact1, '') <> '')
			BEGIN
				UPDATE Contact
				SET Active = 0
				WHERE IdContact IN (
						SELECT Value
						FROM dbo.Split(@IdContact1, ',')
						)
			END

			SET @IdContact2 = (
					SELECT STUFF((
								SELECT ',' + CAST(IdContact AS VARCHAR)
								FROM dbo.Contact WITH (NOLOCK)
								WHERE IdContactGroup = 332
									AND LTRIM(RTRIM(Email)) NOT IN (
										SELECT LTRIM(RTRIM(AgentEmail))
										FROM #New_AFHAgent
										WHERE IdContactGroup = 332
										)
								FOR XML PATH('')
								), 1, 1, '')
					)

			IF (ISNULL(@IdContact2, '') <> '')
			BEGIN
				UPDATE Contact
				SET Active = 0
				WHERE IdContact IN (
						SELECT Value
						FROM dbo.Split(@IdContact2, ',')
						)
			END

			------------------------------------------------------------------------------------------------------------------			
			SELECT 1

			DELETE
			FROM #New_AFHAgent
			WHERE AgentEmail IN (
					SELECT a.Email
					FROM Contact a WITH (NOLOCK)
					INNER JOIN ContactTag CT WITH (NOLOCK) ON a.IdContact = CT.IdContact
					WHERE CT.Tag IN (
							'AFH Agents Buckhead'
							,'AFH Agents Intown'
							,'AFH Agents NorthAtlanta'
							)
						AND a.Active = 1
						AND IdContactGroup IN (
							332
							,333
							,334
							)
						AND ISNULL(CT.Active, 1) = 1
					)

			DECLARE @AFHIdMin INT
				,@AFHIdMax INT
				,@AFHIdContact INT

			SELECT @AFHIdMin = MIN(Id)
				,@AFHIdMax = MAX(id)
			FROM #New_AFHAgent

			IF EXISTS (
					SELECT 1
					FROM #New_AFHAgent
					)
			BEGIN
				WHILE @AFHIdMin <= @AFHIdMax
				BEGIN
					INSERT INTO dbo.Contact (
						Idparentcontact
						,IdContactGroup
						,IdAgent
						,IdAccount
						,IdAccountGroup
						,FirstName
						,LastName
						,Email
						,Phone
						,Extrainfo
						,Datecreated
						,Active
						,SubscribedToEmails
						,Datemodified
						)
					SELECT 0
						,IdContactGroup
						,''
						,948
						,10
						,AgentNameFirst
						,AgentNameLast
						,ISNULL(AgentEmail, '')
						,ISNULL(AgentPhone, '')
						,''
						,GETDATE()
						,1
						,1
						,GETDATE()
					FROM #New_AFHAgent
					WHERE Id = @AFHIdMin

					SET @AFHIdContact = SCOPE_IDENTITY()

					INSERT INTO ContactTag (
						IdContact
						,Tag
						,Active
						)
					SELECT @AFHIdContact
						,tag
						,1
					FROM #New_AFHAgent
					WHERE Id = @AFHIdMin

					SET @AFHIdMin = @AFHIdMin + 1
				END
			END
		END

		-------------------------------------------------------------------------------------------------------------------------------------------------------
		------------- For the request of CLM-12159 --- Listing Alerts - Price Reduced & Newly Listed
		------------------------------------------------------------------------------------------------------------
		--CREATE TABLE #New_HamptonreAgent (
		--	Id INT Identity
		--	,AgentNameFirst VARCHAR(50)
		--	,AgentNameLast VARCHAR(50)
		--	,AgentEmail VARCHAR(300)
		--	,AgentPhone VARCHAR(300)
		--	)

		--SELECT * INTO #HamptonAgentsContacts
		--FROM ContactTag a WITH(NOLOCK)
		--WHERE IdTag = 55655

		--;WITH CTE
		--AS (
		--	SELECT DISTINCT AgentNameFirst 
		--	,AgentNameLast 
		--	,AgentEmail 
		--	,COALESCE(AgentphonePrimary,AgentPhoneOffice,AgentPhoneMobile) AS AgentPhone
		--	FROM Cache_Agent WITH(NOLOCK)
		--	WHERE IdWebsite = 605
		--		AND CHARINDEX('@', AgentEmail) > 0
		--	)

		--SELECT a.AgentNameFirst,a.AgentNameLast,a.AgentEmail,A.AgentPhone
		--INTO #TotalAgentContacts
		--FROM CTE A
		--LEFT JOIN 
		--(
		--SELECT A.FirstName+' '+A.Lastname as Name, B.Email  FROM Contact A with(NOLOCK)
		--INNER JOIN #HamptonAgentsContacts HAC 
		--ON A.IdContact  = HAC.IdContact
		--INNER JOIN ContactEmails B WITH(NOLOCK)
		--ON A.IdContact = B.IdContact
		--WHERE A.IdAgent = '82708-aux0000001'
		--AND A.IdAccountGroup = 605 AND A.Active = 1)b
		--ON LTRIM(RTRIM(A.AgentEmail)) = LTRIM(RTRIM(B.Email))
		--WHERE b.Email IS NULL

		--;WITH CTE
		--AS
		--(
		--SELECT AgentNameFirst,AgentNameLast,AgentEmail,AgentPhone,ROW_NUMBER() OVER(Partition by Agentemail order by Agentemail)dd from #TotalAgentContacts
		--)
		--SELECT * INTO #TotalAgentContacts1 FROM CTE where dd = 1

		--INSERT INTO #New_HamptonreAgent (
		--	AgentNameFirst
		--	,AgentNameLast
		--	,AgentEmail
		--	,AgentPhone
		--	)
		--SELECT 
		--	 AgentNameFirst
		--	,AgentNameLast
		--	,AgentEmail
		--	,AgentPhone
		--FROM #TotalAgentContacts1
		
		--IF EXISTS (
		--		SELECT 1
		--		FROM #New_HamptonreAgent
		--		)
		--BEGIN

		--	DECLARE @UploadContactTVP UploadContactTVP
		--	INSERT INTO @UploadContactTVP(FirstName,LastName,Title,Company,PrimaryPhone,MobilePhone,WorkPhone,ContactEmails,IdContactType,AgentEmail,Address1,Address2,City,[State],Country,
		--	Zip,Tag,Notes,IdContactStatus,AutoConvertToLead)
		--	SELECT AgentNameFirst,AgentNameLast,'','',AgentPhone,'','',AgentEmail,'','','','','','','','','HREA Agents','',10,1 FROM #New_HamptonreAgent
		--	Exec usp_CRM_UploadContact @IdAgent = '82708-aux0000001',@IdAccountGroup = 605,@IdAccount = 82708,@IdAppUser = 16884, @UploadContactTVP =  @UploadContactTVP

		--	;WITH CTE
		--	as(
		--	SELECT distinct c.IdLead 
		--	FROM ContactTag a
		--	INNER JOIN Contact b
		--	ON a.IdContact = b.IdContact
		--	INNER JOIN lead c
		--	ON b.IdContact = c.IdContact 
		--	WHERE a.IdTag = 55655
		--	AND b.Active = 1
		--	)
		--	INSERT INTO [172.20.21.21].[CRM_ListingAlert].dbo.[Campaign_Leads] (Idcampaign,Idlead)
		--	SELECT 131132,Idlead FROM CTE WHERE Idlead NOT IN(SELECT Idlead FROM [ext].[vw_Campaign_Leads] WHERE Idcampaign = 131132)
		--	UNION ALL
		--	SELECT 131134,Idlead FROM CTE WHERE Idlead NOT IN(SELECT Idlead FROM [ext].[vw_Campaign_Leads] WHERE Idcampaign = 131134)
			
		--	----Removed contacts from tag without agent match

		--	;WITH CTE
		--	AS (
		--		SELECT DISTINCT AgentNameFirst 
		--		,AgentNameLast 
		--		,AgentEmail 
		--		,COALESCE(AgentphonePrimary,AgentPhoneOffice,AgentPhoneMobile) AS AgentPhone
		--		FROM Cache_Agent WITH(NOLOCK)
		--		WHERE IdWebsite = 605
		--			AND CHARINDEX('@', AgentEmail) > 0
		--		)
		--		SELECT b.*
		--		INTO #RemovedAgentfromtag
		--		FROM CTE A
		--		RIGHT JOIN 
		--		(
		--		SELECT A.FirstName+' '+A.Lastname as Name, B.Email, A.Idcontact  FROM Contact A with(NOLOCK)
		--		INNER JOIN #HamptonAgentsContacts HAC 
		--		ON A.IdContact  = HAC.IdContact
		--		INNER JOIN ContactEmails B WITH(NOLOCK)
		--		ON A.IdContact = B.IdContact
		--		WHERE A.IdAgent = '82708-aux0000001'
		--		AND A.IdAccountGroup = 605 AND A.Active = 1)b
		--		ON LTRIM(RTRIM(A.AgentEmail)) = LTRIM(RTRIM(B.Email))
		--		WHERE a.AgentEmail IS NULL

		--		UPDATE Contacttag Set IdTag = NULL WHERE Idcontact in(select Idcontact FROM #RemovedAgentfromtag)
				
		--		DELETE FROM [172.20.21.21].[CRM_ListingAlert].dbo.[Campaign_Leads] WHERE IdCampaign = 131132 and 
		--		Idlead in(select Idlead from lead where Idcontact in(select Idcontact FROM #RemovedAgentfromtag))

		--		DELETE FROM [172.20.21.21].[CRM_ListingAlert].dbo.[Campaign_Leads] WHERE IdCampaign = 131134 and 
		--		Idlead in(select Idlead from lead where Idcontact in(select Idcontact FROM #RemovedAgentfromtag))

		--		INSERT INTO ContactChangeLogs
		--		SELECT Idcontact,'update',0,'contact update',GETDATE() FROM #RemovedAgentfromtag


		--END	
		
		-----------------------------------------------------------------------------------------------------------------------------------------------------
		----------- For the request of CLM-7491 --- Refresh company contacts of TTR
		----------------------------------------------------------------------------------------------------------
		CREATE TABLE #New_TTRAgent (
			Id INT Identity
			,IdContactGroup INT
			,AgentNameFirst VARCHAR(50)
			,AgentNameLast VARCHAR(50)
			,AgentEmail VARCHAR(300)
			,AgentPhone VARCHAR(300)
			,Tag VARCHAR(300)
			,IdAgent VARCHAR(200)
			);

		WITH CTE
		AS (
			SELECT DISTINCT A.Email
				,LTRIM(RTRIM(A.FirstName)) FirstName
				,LTRIM(RTRIM(A.LastName)) AS LastName
				,A.Active
				,A.IdRecord
				,ISNULL(A.ContactMobile, B.AgentPhoneMobile) AS ContactPhone
			FROM Appuser A WITH (NOLOCK)
			LEFT JOIN Cache_Agent B ON LTRIM(RTRIM(A.FirstName)) + ' ' + LTRIM(RTRIM(A.LastName)) = B.AgentNameFirst + ' ' + B.AgentNameLast
				AND A.Email = B.AgentEmail
			WHERE A.IdAccountGroup = 279
				AND A.IdAccount IN (
					SELECT IdAccount
					FROM Cache_ParentAccounts WITH (NOLOCK)
					WHERE IdWebsite = 279
					)
				AND CHARINDEX('@', A.Email) > 0
			)
		SELECT DISTINCT A.IdContact
			,ISNULL(A.FirstName, '') + ' ' + ISNULL(A.LastName, '') AS C_Name
			,B.Email AS C_Email
			,ISNULL(C.FirstName, '') AS Appuser_FirstName
			,ISNULL(C.LastName, '') AS Appuser_LastName
			,C.Email AS Appuser_Email
			,C.ContactPhone
			,C.IdRecord
			,C.Active
		INTO #Temp_TTR
		FROM Contact A WITH (NOLOCK)
		INNER JOIN ContactEmails B WITH (NOLOCK) ON A.IdContact = B.IdContact
			AND A.IdAccountGroup = 279
			AND A.IdContactGroup = 3
			AND A.Active = 1
		RIGHT JOIN CTE C ON ISNULL(A.FirstName, '') + ' ' + ISNULL(A.LastName, '') = ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '')
			AND B.Email = C.Email
		ORDER BY A.IdContact DESC

		INSERT INTO #New_TTRAgent (
			IdContactGroup
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AgentPhone
			,IdAgent
			)
		SELECT 3
			,Appuser_FirstName
			,Appuser_LastName
			,Appuser_Email
			,ContactPhone
			,IdRecord
		FROM #Temp_TTR
		WHERE Active = 'Y'
			AND IdContact IS NULL

		DECLARE @TTRIdMin INT
			,@TTRIdMax INT
			,@TTRIdContact INT

		SELECT @TTRIdMin = MIN(Id)
			,@TTRIdMax = MAX(id)
		FROM #New_TTRAgent

		IF EXISTS (
				SELECT 1
				FROM #New_TTRAgent
				)
		BEGIN
			WHILE @TTRIdMin <= @TTRIdMax
			BEGIN
				-- INSERT NEW AGENT INTO Contact
				INSERT INTO dbo.Contact (
					Idparentcontact
					,IdContactGroup
					,IdAgent
					,IdAccount
					,IdAccountGroup
					,FirstName
					,LastName
					,Email
					,Phone
					,Extrainfo
					,Datecreated
					,Active
					,SubscribedToEmails
					,Datemodified
					)
				SELECT 0
					,IdContactGroup
					,IdAgent
					,0
					,279
					,ISNULL(AgentNameFirst, '')
					,ISNULL(AgentNameLast, '')
					,ISNULL(AgentEmail, '')
					,ISNULL(AgentPhone, '')
					,GETDATE()
					,1
					,1
					,''
					,GETDATE()
				--SELECT A.*,B.Email,C.IdContact --INTO #TEMP
				FROM #New_TTRAgent
				WHERE Id = @TTRIdMin

				SET @TTRIdContact = SCOPE_IDENTITY()

				INSERT INTO ContactEmails (
					IdContact
					,Email
					,[Primary]
					,Verified
					)
				SELECT @TTRIdContact
					,AgentEmail
					,1
					,0
				FROM #New_TTRAgent
				WHERE Id = @TTRIdMin

				INSERT INTO ContactPhones (
					IdContact
					,IdPhoneType
					,Phone
					,[Primary]
					,Verified
					)
				SELECT @TTRIdContact
					,0
					,AgentPhone
					,1
					,0
				FROM #New_TTRAgent
				WHERE Id = @TTRIdMin

				SET @TTRIdMin = @TTRIdMin + 1
			END
		END

		-- TTRAgents Company Contacts made inactive if Cache agents not associate with the contact
		UPDATE A
		SET A.Active = '0'
		--SELECT A.IdContact,A.Active,B.IdContact,B.Appuser_Email,B.Active
		FROM Contact A
		INNER JOIN #Temp_TTR B ON A.IdContact = B.IdContact
		WHERE B.Active = 'N'
			AND B.IdContact IS NOT NULL

		---Saunders Email Case Change
		UPDATE dbo.Cache_Agent
		SET AgentEmail = REPLACE(UPPER(LEFT(AgentEmail, 2)) + LOWER(SUBSTRING(AgentEmail, 3, LEN(AgentEmail))), '@saunders.com', '@Saunders.com')
		WHERE IdWebsite = 524

		--ArtisanSIR mobile number format change---CLM-2987
		UPDATE dbo.Cache_Agent
		SET AgentPhonePrimary = REPLACE(AgentPhonePrimary, '.', ' ')
			,AgentPhoneMobile = REPLACE(AgentPhoneMobile, '.', ' ')
			,AgentPhoneOffice = REPLACE(AgentPhoneOffice, '.', ' ')
		WHERE IdWebsite = 346

		--CORE NYC
		UPDATE dbo.Cache_Agent
		SET AgentPhoneMobile = AgentPhonePrimary
		WHERE IdWebsite = 562

		-- Update Email to Proper case -- CLM-6516
		UPDATE Cache_Agent
		SET AgentEmail = CASE 
				WHEN AgentEmail LIKE '%@%'
					THEN dbo.initcap(LEFT(AgentEmail, CHARINDEX('@', AgentEmail) - 1)) + REPLACE(REPLACE(SUBSTRING(AgentEmail, CHARINDEX('@', AgentEmail), LEN(AgentEmail)), '@sothebysrealty.com', '@SIR.com'), '@sir.com', '@SIR.com')
				END
		WHERE IdWebsite = 198

		-- Update AgentURL for #1 Properties
		UPDATE Cache_Agent
		SET AgentUrl = CASE 
				WHEN AgentUrl NOT LIKE '%http%'
					THEN 'http://' + AgentUrl + '.cheyennehomes.com/eng'
				ELSE Agenturl
				END
		WHERE IdWebsite = 506

		-- Update AgentDesignation for 198 -- CLM-6515
		UPDATE Cache_Agent
		SET AgentDesignation = 'Estate Agent'
		WHERE IdWebsite = 198
			AND IdAgent NOT IN (
				'1144-184140'
				,'1145-1466046'
				,'1148-12122968'
				,'1145-732314'
				,'1148-12122973'
				)

		UPDATE Cache_Agent
		SET AgentDesignation = 'Managing Broker'
		WHERE IdWebsite = 198
			AND IdAgent IN (
				'1144-184140'
				,'1145-1466046'
				,'1148-12122968'
				,'1145-732314'
				,'1148-12122973'
				)

		UPDATE Cache_Agent
		SET AgentNameLast = ''
		WHERE AgentNameLast IS NULL

		DELETE a
		FROM Cache_Agent_ContactInfo a
		WHERE EXISTS (
				SELECT *
				FROM #CountSummary
				WHERE AdminGroup = a.AdminGroup
					AND Change > @ChangeThreshold
				)

		INSERT INTO dbo.Cache_Agent_ContactInfo (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdAgent
			,IdWebsite
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AgentPhoto
			,AgentPhonePrimary
			,AgentPhoneOffice
			,AgentPhoneMobile
			,AgentUrl
			,AgentProfile
			,AgentTitle
			,AgentDesignation
			,AccountAddress1
			,AccountAddress2
			,AccountAddressCity
			,AccountAddressState
			,AccountAddressZip
			,AccountAddressCountry
			,PrimaryContactPhone1
			,PrimaryContactEmail
			,AgentFax
			,AgentDecodeSpokenLanguages
			,GTSAgentId
			,AccountHierarchy
			)
		SELECT DISTINCT a.AdminGroup
			,a.IdAccount
			,a.IdAccountGroup
			,LOWER(a.IdAgent)
			,a.IdWebsite
			,a.AgentNameFirst
			,a.AgentNameLast
			,LOWER(LTRIM(RTRIM(a.AgentEmail)))
			,a.AgentPhoto
			,a.AgentPhonePrimary
			,a.AgentPhoneOffice
			,a.AgentPhoneMobile
			,a.AgentUrl
			,a.AgentProfile
			,a.AgentTitle
			,a.AgentDesignation
			,ISNULL(b.AccountAddress1, bm.BrokerAddress1)
			,ISNULL(b.AccountAddress2, bm.BrokerAddress2)
			,ISNULL([dbo].[udf_InitCap](b.AccountAddressCity), [dbo].[udf_InitCap](bm.BrokerAddressCity))
			,ISNULL(b.AccountAddressState, bm.BrokerAddressState)
			,ISNULL(b.AccountAddressZip, bm.BrokerAddressZip)
			,ISNULL(b.AccountAddressCountry, bm.BrokerAddressCountry)
			,c.PrimaryContactPhone1
			,c.PrimaryContactEmail
			,a.AgentFax
			,a.AgentDecodeSpokenLanguages
			,GTSAgentId
			,AccountHierarchy
		FROM InternalProcessing_Cache_Agent a WITH (NOLOCK)
		LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON b.IdAccount = a.IdAccount
			AND b.IdAccountGroup = a.IdAccountGroup
		LEFT JOIN [ext].[vw_Brokers_ManuallyEntered] bm WITH (NOLOCK) ON a.IdAccount = bm.IdAccount
			AND a.IdAccountGroup = bm.IdAccountGroup
		LEFT JOIN dbo.vw_Admin_Accounts_ContactInfo c WITH (NOLOCK) ON a.IdAccount = c.IdAccount
			AND a.IdAccountGroup = c.IdAccountGroup
		WHERE EXISTS (
				SELECT *
				FROM #CountSummary
				WHERE AdminGroup = a.AdminGroup
					AND Change > @ChangeThreshold
				)

		UPDATE Cache_Agent_ContactInfo
		SET PrimaryContactEmail = 'info@venturesir.com'
		WHERE IdWebsite = 470

		UPDATE Cache_Agent_ContactInfo
		SET AgentEmail = CASE 
				WHEN AgentEmail LIKE '%@%'
					THEN dbo.initcap(LEFT(AgentEmail, CHARINDEX('@', AgentEmail) - 1)) + REPLACE(REPLACE(SUBSTRING(AgentEmail, CHARINDEX('@', AgentEmail), LEN(AgentEmail)), '@sothebysrealty.com', '@SIR.com'), '@sir.com', '@SIR.com')
				END
		WHERE IdWebsite = 198

		UPDATE Cache_Agent_ContactInfo
		SET AgentDesignation = 'Estate Agent'
		WHERE IdWebsite = 198
			AND IdAgent NOT IN (
				'1144-184140'
				,'1145-1466046'
				,'1148-12122968'
				,'1145-732314'
				,'1148-12122973'
				)

		UPDATE Cache_Agent_ContactInfo
		SET AgentDesignation = 'Managing Broker'
		WHERE IdWebsite = 198
			AND IdAgent IN (
				'1144-184140'
				,'1145-1466046'
				,'1148-12122968'
				,'1145-732314'
				,'1148-12122973'
				)

		--Saunders Email Case Change
		UPDATE dbo.Cache_Agent_ContactInfo
		SET AgentEmail = REPLACE(UPPER(LEFT(AgentEmail, 2)) + LOWER(SUBSTRING(AgentEmail, 3, LEN(AgentEmail))), '@saunders.com', '@Saunders.com')
		WHERE IdWebsite = 524

		-- Update AgentURL for #1 Properties
		UPDATE dbo.Cache_Agent_ContactInfo
		SET AgentUrl = CASE 
				WHEN AgentUrl NOT LIKE '%http%'
					THEN 'http://' + AgentUrl + '.cheyennehomes.com/eng'
				ELSE Agenturl
				END
		WHERE IdWebsite = 506

		--ArtisanSIR mobile number format change---CLM-2987
		UPDATE dbo.Cache_Agent_ContactInfo
		SET AgentPhonePrimary = REPLACE(AgentPhonePrimary, '.', ' ')
			,AgentPhoneMobile = REPLACE(AgentPhoneMobile, '.', ' ')
			,AgentPhoneOffice = REPLACE(AgentPhoneOffice, '.', ' ')
		WHERE IdWebsite = 346

		---Today SIR Agent Request
		UPDATE dbo.Cache_Agent_ContactInfo
		SET AgentUrl = 'http://www.christinebeard.com'
		WHERE IdWebsite = 397
			AND IdAgent = '887-4019064'

		--https://workflow.gabriels.net/browse/CLM-3364----
		UPDATE Cache_Agent
		SET AgentUrl = 'http://' + AgentUrl + '.guamhome.com/eng'
		WHERE AgentUrl NOT LIKE 'http://%'
			AND idwebsite = 558
			AND ISNULL(AgentUrl, '') <> ''

		UPDATE Cache_Agent_ContactInfo
		SET AgentUrl = 'http://' + AgentUrl + '.guamhome.com/eng'
		WHERE AgentUrl NOT LIKE 'http://%'
			AND idwebsite = 558
			AND ISNULL(AgentUrl, '') <> ''

		---St.Martin SIR - Lesley Reed Accounts
		---https://workflow.gabriels.net/browse/CLM-3480
		DELETE
		FROM Cache_Agent
		WHERE IdWebsite = 474
			AND IdAgent = '3989-67357256'

		DELETE
		FROM Cache_Agent_ContactInfo
		WHERE IdWebsite = 474
			AND IdAgent = '3989-67357256'

		UPDATE Cache_Agent_ContactInfo
		SET PrimaryContactEmail = 'marketing@todaysir.com'
		WHERE idwebsite = 397

		UPDATE Cache_Agent
		SET AgentUrl = 'http://' + AgentUrl
		WHERE IdWebsite = 561
			AND AgentUrl NOT LIKE 'http://%'
			AND ISNULL(AgentUrl, '') <> ''

		UPDATE Cache_Agent_ContactInfo
		SET AgentUrl = 'http://' + AgentUrl
		WHERE IdWebsite = 561
			AND AgentUrl NOT LIKE 'http://%'
			AND ISNULL(AgentUrl, '') <> ''

		UPDATE Cache_Agent
		SET AgentUrl = AgentUrl + '.goldengatesir.com'
		WHERE IdWebsite = 561
			AND AgentUrl LIKE 'http://%'
			AND ISNULL(AgentUrl, '') <> ''
			AND AgentUrl NOT LIKE '%.goldengatesir.com'

		UPDATE Cache_Agent_ContactInfo
		SET AgentUrl = AgentUrl + '.goldengatesir.com'
		WHERE IdWebsite = 561
			AND AgentUrl LIKE 'http://%'
			AND ISNULL(AgentUrl, '') <> ''
			AND AgentUrl NOT LIKE '%.goldengatesir.com'

		SELECT IdAccountGroup
			,GTSAgentId
			,F.Id
			,F.value
		INTO #Temp_Agents_SocialMediaLinks
		FROM Cache_Agent WITH (NOLOCK)
		CROSS APPLY dbo.fn_Split(ExternalLinkHandler, '^') F
		WHERE ISNULL(ExternalLinkHandler, '') <> ''
			AND F.value <> ''

		UPDATE AC
		SET AC.FaceBookURL = C.value
		FROM Cache_Agent_ContactInfo AC WITH (NOLOCK)
		INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup
			AND A.GTSAgentId = AC.GTSAgentId
			AND A.value = 'facebook'
		INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup
			AND C.GTSAgentId = AC.GTSAgentId
			AND C.Id = A.Id + 1

		UPDATE AC
		SET AC.InstagramUrl = C.value
		FROM Cache_Agent_ContactInfo AC WITH (NOLOCK)
		INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup
			AND A.GTSAgentId = AC.GTSAgentId
			AND A.value = 'instagram'
		INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup
			AND C.GTSAgentId = AC.GTSAgentId
			AND C.Id = A.Id + 1

		UPDATE AC
		SET AC.TwitterUrl = C.value
		FROM Cache_Agent_ContactInfo AC WITH (NOLOCK)
		INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup
			AND A.GTSAgentId = AC.GTSAgentId
			AND A.value = 'Twitter'
		INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup
			AND C.GTSAgentId = AC.GTSAgentId
			AND C.Id = A.Id + 1

		UPDATE AC
		SET AC.LinkedInUrl = C.value
		FROM Cache_Agent_ContactInfo AC WITH (NOLOCK)
		INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup
			AND A.GTSAgentId = AC.GTSAgentId
			AND A.value = 'LinkedIn'
		INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup
			AND C.GTSAgentId = AC.GTSAgentId
			AND C.Id = A.Id + 1

		UPDATE AC
		SET AC.YoutubeUrl = C.value
		FROM Cache_Agent_ContactInfo AC WITH (NOLOCK)
		INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup
			AND A.GTSAgentId = AC.GTSAgentId
			AND A.value = 'Youtube'
		INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup
			AND C.GTSAgentId = AC.GTSAgentId
			AND C.Id = A.Id + 1

		---------------------------------------------------------------------------------------------------
		----CLM-12173 ---- New tab under link section
		---------------------------------------------------------------------------------------------------
		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableMyRamseyPortal', 'true')
		FROM Appuser A
		INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount = 82513
			AND A.Active = 'Y'
			AND AF.Features NOT LIKE '%enableMyRamseyPortal%'
		

		INSERT INTO AppUser_Features (
			IdAppUser
			,Features
			)
		SELECT A.IdAppUser
			,'{"enableMyRamseyPortal":true}'
		FROM Appuser A
		LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount = 82513 
			AND A.Active = 'Y'
			AND AF.IdAppUser IS NULL
		

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableMyHobokenPortal', 'true')
		FROM Appuser A
		INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount = 83663
			AND A.Active = 'Y'
			AND AF.Features NOT LIKE '%enableMyHobokenPortal%'
		

		INSERT INTO AppUser_Features (
			IdAppUser
			,Features
			)
		SELECT A.IdAppUser
			,'{"enableMyHobokenPortal":true}'
		FROM Appuser A
		LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount = 83663 
			AND A.Active = 'Y'
			AND AF.IdAppUser IS NULL
		

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableNNJDashboard', 'true')
		FROM Appuser A
		INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 607)
			AND A.Active = 'Y'
			AND AF.Features NOT LIKE '%enableNNJDashboard%'
		

		INSERT INTO AppUser_Features (
			IdAppUser
			,Features
			)
		SELECT A.IdAppUser
			,'{"enableNNJDashboard":true}'
		FROM Appuser A
		LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 607)
			AND A.Active = 'Y'
			AND AF.IdAppUser IS NULL
		

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableWHVDashboard', 'true')
		FROM Appuser A
		INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 600)
			AND A.Active = 'Y'
			AND AF.Features NOT LIKE '%enableWHVDashboard%'
		

		INSERT INTO AppUser_Features (
			IdAppUser
			,Features
			)
		SELECT A.IdAppUser
			,'{"enableWHVDashboard":true}'
		FROM Appuser A
		LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 600)
			AND A.Active = 'Y'
			AND AF.IdAppUser IS NULL
		
		-------------------------------------------------------------------------------------------------------
		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enablePaperlessPipeline', 'true')
		FROM Appuser A
		INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount IN (
				SELECT IdAccount
				FROM Cache_ParentAccounts
				WHERE ClientIdWebSite = 170
				)
			AND A.Active = 'Y'
			AND AF.Features NOT LIKE '%enablePaperlessPipeline%'

		INSERT INTO AppUser_Features (
			IdAppUser
			,Features
			)
		SELECT A.IdAppUser
			,'{"enablePaperlessPipeline":true}'
		FROM Appuser A
		LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 170
			AND A.IdAccount IN (
				SELECT IdAccount
				FROM Cache_ParentAccounts
				WHERE ClientIdWebSite = 170
				)
			AND A.Active = 'Y'
			AND AF.IdAppUser IS NULL

	--------------------------------------------------------------------------------------------

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableListingDocumentsSharing', 'true')
		FROM Appuser A
		INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 526
			AND A.Active = 'Y'
			AND AF.Features NOT LIKE '%enableListingDocumentsSharing%'

		INSERT INTO AppUser_Features (
			IdAppUser
			,Features
			)
		SELECT A.IdAppUser
			,'{"enableListingDocumentsSharing":true}'
		FROM Appuser A
		LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 526
			AND A.Active = 'Y'
			AND AF.IdAppUser IS NULL

	------------------------------------------------------------------------------------------------------------------

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'allowBrokerAccessAgentContacts', 'false')
		FROM Appuser A
		INNER JOIN AppUser_Contexts b
		ON a.idappuser = b.IdAppUser 
		INNER JOIN AppUser_Context_Roles c
		ON b.IdAppUserContext = c.IdAppUserContext 
		INNER JOIN Roles d
		ON c.IdRole = d.IdRole AND d.IdWebsite = 526
		INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		where d.RoleName = 'Company - Admin' 
		AND A.IdAccountGroup = 526
			AND A.Active = 'Y'


		INSERT INTO AppUser_Features (
			IdAppUser
			,Features
			)
		SELECT A.IdAppUser
			,'{"allowBrokerAccessAgentContacts":false}'
		FROM Appuser A
		INNER JOIN AppUser_Contexts b
		ON a.idappuser = b.IdAppUser 
		INNER JOIN AppUser_Context_Roles c
		ON b.IdAppUserContext = c.IdAppUserContext 
		INNER JOIN Roles d
		ON c.IdRole = d.IdRole AND d.IdWebsite = 526
		LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.IdAccountGroup = 526
			AND A.Active = 'Y'
			AND d.RoleName = 'Company - Admin' 
			AND AF.IdAppUser IS NULL



	-----------------------------------------------------------------------------------------------------------------------

		-- Teams Data Sync from Affinity Start
		DECLARE @Teams TABLE (
			IdAccountGroup INT
			,IdAccount INT
			,IdTeam NVARCHAR(50)
			,[Name] NVARCHAR(100)
			)

		INSERT INTO @Teams (
			IdAccountGroup
			,IdAccount
			,IdTeam
			,[Name]
			)
		SELECT DISTINCT IdAccountGroup
			,IdAccount
			,IdAgent
			,RTRIM(ISNULL(AgentNameFirst, '') + ' ' + ISNULL(AgentNameLast, ''))
		FROM Cache_Agent WITH (NOLOCK)
		WHERE CodeAgentType = 7
		
		UPDATE T
		SET T.IdAccount = TM.IdAccount
		FROM Team T
		INNER JOIN @Teams TM ON T.IdTeam = TM.IdTeam
			AND T.IdAccountGroup = TM.IdAccountGroup
		WHERE T.Active = 'Y'
			AND T.IdAccount <> TM.IdAccount

		UPDATE T
		SET T.Active = 'N'
		FROM Team T
		LEFT JOIN @Teams TM ON T.IdTeam = TM.IdTeam
			AND T.IdAccount = TM.IdAccount
			AND T.IdAccountGroup = TM.IdAccountGroup
		LEFT JOIN Configuration_Teams C ON T.IdAccountGroup = C.IdAccountGroup
			AND T.IdTeam = C.IdTeam
			AND C.DisableSync = 1
		WHERE TM.IdTeam IS NULL
			AND C.IdTeam IS NULL

		UPDATE T
		SET T.Active = 'Y'
		FROM Team T
		INNER JOIN @Teams TM ON T.IdTeam = TM.IdTeam
			AND T.IdAccount = TM.IdAccount
			AND T.IdAccountGroup = TM.IdAccountGroup
		WHERE T.Active = 'N'

		INSERT INTO Team (
			IdAccount
			,IdAccountGroup
			,[Name]
			,DateCreated
			,Active
			,IdTeam
			)
		SELECT TM.IdAccount
			,TM.IdAccountGroup
			,TM.[Name]
			,GETDATE()
			,'Y'
			,TM.IdTeam
		FROM @Teams TM
		LEFT JOIN Team T ON T.IdTeam = TM.IdTeam
			AND T.IdAccount = TM.IdAccount
			AND T.IdAccountGroup = TM.IdAccountGroup
		WHERE T.IdTeam IS NULL

		DECLARE @Agents_TeamMembers TABLE (
			AdminGroupId INT
			,IdAccountGroup INT
			,IdAgent NVARCHAR(50)
			,IdTeam NVARCHAR(50)
			,IsTeamLeader CHAR(1)
			)

		INSERT INTO @Agents_TeamMembers (
			AdminGroupId
			,IdAccountGroup
			,IdAgent
			,IdTeam
			)
		SELECT AdminGroupId
			,IdAccountGroup
			,IdAgent
			,AgentTeamId
		FROM dbo.vw_Afterloading_Agents_TeamMembers

		UPDATE A
		SET A.IsTeamLeader = 'Y'
		FROM @Agents_TeamMembers A
		INNER JOIN Cache_Agent CA ON A.IdAccountGroup = CA.IdAccountGroup
			AND A.IdAgent = CA.IdAgent
			AND CA.CodeAgentType = 8

		DELETE T
		FROM TeamAgentAssociation T
		INNER JOIN Team TM ON TM.IdTeam = T.IdTeam
		LEFT JOIN @Agents_TeamMembers A ON A.IdTeam = T.IdTeam
			AND A.IdAgent = T.IdAgent
		LEFT JOIN Configuration_Teams C ON TM.IdAccountGroup = C.IdAccountGroup
			AND T.IdTeam = C.IdTeam
			AND C.DisableSync = 1
		WHERE TM.Active = 'Y'
			AND C.IdTeam IS NULL
			AND A.IdTeam IS NULL

		UPDATE T
		SET T.IsTeamLeader = ISNULL(A.IsTeamLeader, 'N')
		FROM TeamAgentAssociation T
		INNER JOIN @Agents_TeamMembers A ON A.IdTeam = T.IdTeam
			AND A.IdAgent = T.IdAgent
		INNER JOIN Team TM ON TM.IdAccountGroup = A.IdAccountGroup
			AND TM.IdTeam = A.IdTeam
		WHERE TM.Active = 'Y'

		INSERT INTO TeamAgentAssociation (
			IdTeam
			,IdAgent
			,IsTeamLeader
			)
		SELECT A.IdTeam
			,A.IdAgent
			,ISNULL(A.IsTeamLeader, 'N')
		FROM @Agents_TeamMembers A
		LEFT JOIN TeamAgentAssociation T ON A.IdTeam = T.IdTeam
			AND A.IdAgent = T.IdAgent
		WHERE T.IdTeam IS NULL

		SELECT DISTINCT c.IdAppUser
		INTO #DETeamLeaders
		FROM Team a
		INNER JOIN TeamAgentAssociation b ON a.IdTeam = b.IdTeam
		INNER JOIN Appuser c ON b.IdAgent = c.IdRecord
		WHERE a.IdAccountGroup = 526
			AND a.active = 'Y'
			AND b.IsTeamLeader = 'Y'

		INSERT INTO AppUser_Features
		SELECT a.IdAppuser
			,'{"enableTeamLeadToViewTeamContacts":true}'
		FROM #DETeamLeaders a
		LEFT JOIN AppUser_Features b ON a.IdAppUser = b.IdAppUser
		WHERE b.IdAppUser IS NULL

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableTeamLeadToViewTeamContacts', 'true')
		FROM #DETeamLeaders A
		INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE AF.Features NOT LIKE '%enableTeamLeadToViewTeamContacts%'

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableTeamLeadToViewTeamContacts', 'false')
		FROM AppUser_Features AF
		INNER JOIN AppUser A ON A.IdAppUser = AF.IdAppUser
		INNER JOIN TeamAgentAssociation TA ON A.IdRecord = TA.IdAgent
		INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup
			AND TA.IdTeam = T.IdTeam
		WHERE A.Active = 'Y'
			AND T.Active = 'Y'
			AND TA.IsTeamLeader = 'N'
			AND T.IdAccountGroup = 526

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableTeamLeadToViewTeamContacts', 'false')
		FROM AppUser_Features AF
		INNER JOIN AppUser A ON A.IdAppUser = AF.IdAppUser
		INNER JOIN TeamAgentAssociation TA ON A.IdRecord = TA.IdAgent
		INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup
			AND TA.IdTeam = T.IdTeam
		INNER JOIN Configuration_Teams CT ON T.IdTeam = CT.IdTeam
			AND T.IdAccountGroup = CT.IdAccountGroup
			AND CT.DisableTeamMembercontact = 1
		WHERE A.Active = 'Y'
			AND T.Active = 'Y'
			AND TA.IsTeamLeader = 'Y'
			AND T.IdAccountGroup = 526

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableViewTeamMembersListings', 'false')
		FROM AppUser_Features AF
		INNER JOIN AppUser A ON A.IdAppUser = AF.IdAppUser
		INNER JOIN TeamAgentAssociation TA ON A.IdRecord = TA.IdAgent
		INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup
			AND TA.IdTeam = T.IdTeam
		WHERE A.Active = 'Y'
			AND T.Active = 'Y'
			AND TA.IsTeamLeader = 'N'

		UPDATE AF
		SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableViewTeamMembersListings', 'true')
		FROM AppUser_Features AF
		INNER JOIN AppUser A ON A.IdAppUser = AF.IdAppUser
		INNER JOIN TeamAgentAssociation TA ON A.IdRecord = TA.IdAgent
		INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup
			AND TA.IdTeam = T.IdTeam
		WHERE A.Active = 'Y'
			AND T.Active = 'Y'
			AND TA.IsTeamLeader = 'Y'

		INSERT INTO AppUser_Features (
			IdAppUser
			,Features
			)
		SELECT DISTINCT A.IdAppUser
			,'{"enableViewTeamMembersListings":true}'
		FROM AppUser A
		INNER JOIN TeamAgentAssociation TA ON A.IdRecord = TA.IdAgent
		INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup
			AND TA.IdTeam = T.IdTeam
		LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
		WHERE A.Active = 'Y'
			AND T.Active = 'Y'
			AND TA.IsTeamLeader = 'Y'
			AND AF.IdAppUser IS NULL
			-- Teams Data Sync from Affinity End
			;

		WITH CTE
		AS (
			SELECT CA.IdAgent
				,CA.IdAccountGroup
				,T.[Name]
				,ROW_NUMBER() OVER (
					PARTITION BY CA.IdAgent
					,CA.IdAccountGroup ORDER BY T.IdTeam
					) ROWNUMBER
			FROM Cache_Agent CA WITH (NOLOCK)
			INNER JOIN TeamAgentAssociation TA WITH (NOLOCK) ON TA.IdAgent = CA.IdAgent
			INNER JOIN Team T WITH (NOLOCK) ON T.IdAccountGroup = CA.IdAccountGroup
				AND T.IdTeam = TA.IdTeam
			WHERE T.Active = 'Y'
			)
		UPDATE CA
		SET CA.TeamName = C.[Name]
		FROM Cache_Agent CA
		INNER JOIN CTE C ON CA.IdAccountGroup = C.IdAccountGroup
			AND CA.IdAgent = C.IdAgent
		WHERE C.ROWNUMBER = 1

		UPDATE CC
		SET CC.TeamName = CA.TeamName
		FROM Cache_Agent CA
		INNER JOIN Cache_Agent_ContactInfo CC ON CA.IdAgent = CC.IdAgent
			AND CA.IdWebsite = CC.IdWebsite

		IF convert(VARCHAR(10), GETDATE(), 108) >= '07:00:00'
		BEGIN
			TRUNCATE TABLE CRM_Listings.dbo.Listings_Agent

			INSERT INTO CRM_Listings.dbo.Listings_Agent
			SELECT *
			FROM CRM_Listings.dbo.Cache_Listings_Agent WITH (NOLOCK)
		END

		----------- Log Counts -----------
		SELECT @TRID = ISNULL(MAX(TRID) + 1, 1)
		FROM Log_CacheAgentCounts

		INSERT INTO Log_CacheAgentCounts (
			TRID
			,AdminGroup
			,LogDate
			,AgentCount
			,IsBackup
			)
		SELECT TRID = @TRID
			,AdminGroup = a.AdminGroup
			,LogDate = GETDATE()
			,AgentCount = COUNT(*)
			,IsBackup = CASE 
				WHEN b.Change > @ChangeThreshold
					THEN 'N'
				ELSE 'Y'
				END
		FROM Cache_Agent a WITH (NOLOCK)
		LEFT JOIN #CountSummary b ON a.AdminGroup = b.AdminGroup
		GROUP BY a.AdminGroup
			,b.Change

		----------- Queue Warning Email -----------
		IF EXISTS (
				SELECT *
				FROM #CountSummary
				WHERE Change <= @ChangeThreshold
				)
		BEGIN
			DECLARE @FromAddress VARCHAR(4000) = ISNULL(dbo.udf_CRM_GetEnvironmentVariable('InternalEmailAlertSender'), 'crm@gabriels.net')
				,@ToAddress VARCHAR(4000) = ISNULL(dbo.udf_CRM_GetEnvironmentVariable('InternalEmailAlertRecipients'), 'praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net')
				,@CCAddress VARCHAR(4000) = ''
				,@Subject VARCHAR(200) = '[' + DB_NAME() + '] Agent Backup Triggered In Cache Refresh!'
				,@Body VARCHAR(MAX) = ''

			SET @Body = '<font face="arial" size="2">' + 'Cache Agent Refresh Counts: <br><br>' + '<table border="1" cellspacing = "0">' + '<tr><td><b>AdminGroup</b></td><td><b>Old Count</b></td><td><b>New Count</b></td><td><b>Change</b></td></tr>'

			SELECT @Body = @Body + '<tr' + CASE 
					WHEN Change <= @ChangeThreshold
						THEN ' bgcolor="#FFFACD">'
					ELSE '>'
					END + '<td>' + AdminGroup + '</td>' + '<td>' + CONVERT(VARCHAR, OldNum) + '</td>' + '<td>' + CONVERT(VARCHAR, NewNum) + '</td>' + '<td>' + CONVERT(VARCHAR, Change) + '%</td>' + '</tr>'
			FROM #CountSummary
			ORDER BY AdminGroup

			SET @Body = @Body + '</table><br><br>' + 'Admin Group with a drop of over <b>' + CONVERT(VARCHAR, ABS(@ChangeThreshold)) + '%</b> retained the backup copy of Agents.' + '</font>'

			INSERT INTO Queue_Email (
				FromAddress
				,ReplyToAddress
				,ToAddress
				,CCAddress
				,BCCAddress
				,[Subject]
				,Body
				,Headers
				,Attachments
				,DateCreated
				)
			VALUES (
				@FromAddress
				,''
				,@ToAddress
				,@CCAddress
				,''
				,@Subject
				,@Body
				,''
				,''
				,GETDATE()
				)
		END

		INSERT INTO Queue_Email (
			FromAddress
			,ReplyToAddress
			,ToAddress
			,CCAddress
			,BCCAddress
			,[Subject]
			,Body
			,Headers
			,Attachments
			,DateCreated
			,IdSMTPConfig
			)
		VALUES (
			'gts.xcelerate@gmail.com'
			,''
			,'praveen@gabriels.net'
			,''
			,''
			,'Agent'
			,'Agent'
			,''
			,''
			,GETDATE()
			,100
			)

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN

		SELECT ERROR_MESSAGE()
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_Cache_RefreshAgent
	TO [crm]