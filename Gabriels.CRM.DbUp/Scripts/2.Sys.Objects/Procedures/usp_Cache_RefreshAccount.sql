SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Cache_RefreshAccount]
AS
BEGIN
	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - SP Execution Started')

	SET NOCOUNT ON;

	--01/05/15: CLM-676 - Removed table Cache_AccountWebsiteAssociation and added new fields to table Cache_ParentAccounts    
	--01/23/15: CLM-754 - Add agent count history    
	--04/24/15: CLM-1048 - Split portfolio refresh section into it's own SP (usp_Cache_RefreshPortfolio)     
	--07/10/15: CLM-1252 - Added Cache_Internal_AccountWebsiteLink    
	--07/16/15: Added Cache_Listing_AreaDesc    
	--09/01/15: CLM-1405 - Add custom agent headshots for Decker Bullock agents    
	------------------------------------------------------------------------------------------------------------------------------    
	-- Account Group    
	------------------------------------------------------------------------------------------------------------------------------    
	BEGIN TRY
		BEGIN TRAN

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		VALUES ('usp_Cache_RefreshAccount - Account Group Refresh Started')

		TRUNCATE TABLE dbo.Cache_AccountGroup

		INSERT INTO dbo.Cache_AccountGroup (
			AdminGroupID
			,IdAccountGroup
			,[Description]
			)
		SELECT AdminGroupID
			,IdAccountGroup
			,[Description]
		FROM dbo.vw_Admin_AccountGroup WITH (NOLOCK)
		WHERE AdminGroupID IN (
				1
				,2
				,3
				,5
				,8
				,9
				,10
				,11
				)

		UPDATE dbo.Cache_AccountGroup
		WITH (ROWLOCK)

		SET Description = 'Douglas Elliman'
		WHERE IdAccountGroup = 520

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		VALUES ('usp_Cache_RefreshAccount - Account Group Refresh Completed')

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN

		RETURN
	END CATCH

	------------------------------------------------------------------------------------------------------------------------------    
	-- Website Links    
	------------------------------------------------------------------------------------------------------------------------------    
	BEGIN TRY
		BEGIN TRAN

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		VALUES ('usp_Cache_RefreshAccount - Website Links Refresh Started')

		TRUNCATE TABLE dbo.Cache_Internal_AccountWebsiteLink

		INSERT INTO dbo.Cache_Internal_AccountWebsiteLink (
			IdAccountGroup
			,IdAccount
			,IdWebsite
			,IsGLS
			,IsSpecialtySite
			)
		SELECT IdAccountGroup
			,IdAccount
			,IdWebsite
			,IsGLS
			,IsSpecialtySite
		FROM dbo.vw_Afterloading_Internal_AccountWebsiteLink WITH (NOLOCK)

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		VALUES ('usp_Cache_RefreshAccount - Website Links Refresh Completed')

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN

		RETURN
	END CATCH

	------------------------------------------------------------------------------------------------------------------------------    
	-- Accounts LocationInfo    
	------------------------------------------------------------------------------------------------------------------------------    
	BEGIN TRY
		BEGIN TRAN

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		VALUES ('usp_Cache_RefreshAccount - Accounts LocationInfo Refresh Started')

		TRUNCATE TABLE [dbo].[Cache_Accounts_LocationInfo_Processing]

		INSERT INTO [dbo].[Cache_Accounts_LocationInfo_Processing] (
			IdAccount
			,IdAccountGroup
			,AccountAddress1
			,AccountAddress2
			,AccountAddressCity
			,AccountAddressState
			,AccountAddressZip
			,AccountAddressCountry
			,AccountAddressNeighborhood
			,CreatedBy
			,CreatedDate
			,LastUpdatedBy
			,LastUpdated
			)
		SELECT IdAccount
			,IdAccountGroup
			,AccountAddress1
			,AccountAddress2
			,AccountAddressCity
			,AccountAddressState
			,AccountAddressZip
			,AccountAddressCountry
			,AccountAddressNeighborhood
			,CreatedBy
			,CreatedDate
			,LastUpdatedBy
			,LastUpdated
		FROM [dbo].[vw_Admin_Accounts_LocationInfo] WITH (NOLOCK)

		TRUNCATE TABLE [dbo].[Cache_Accounts_LocationInfo]

		INSERT INTO [dbo].[Cache_Accounts_LocationInfo] (
			IdAccount
			,IdAccountGroup
			,AccountAddress1
			,AccountAddress2
			,AccountAddressCity
			,AccountAddressState
			,AccountAddressZip
			,AccountAddressCountry
			,AccountAddressNeighborhood
			,CreatedBy
			,CreatedDate
			,LastUpdatedBy
			,LastUpdated
			)
		SELECT IdAccount
			,IdAccountGroup
			,AccountAddress1
			,AccountAddress2
			,AccountAddressCity
			,AccountAddressState
			,AccountAddressZip
			,AccountAddressCountry
			,AccountAddressNeighborhood
			,CreatedBy
			,CreatedDate
			,LastUpdatedBy
			,LastUpdated
		FROM [dbo].[Cache_Accounts_LocationInfo_Processing] WITH (NOLOCK)

		UPDATE Cache_Accounts_LocationInfo
		SET AccountAddressCity = ' ' + AccountAddressCity
		FROM Cache_Accounts_LocationInfo
		WHERE IdAccountGroup = 279
			AND ISNULL(AccountAddress2, '') <> ''

		UPDATE a
		SET a.AccountAddressCity = [dbo].[udf_InitCap](a.AccountAddressCity)
			,a.AccountAddressState = [dbo].[udf_InitCap](a.AccountAddressState)
			,a.AccountAddressCountry = [dbo].[udf_InitCap](a.AccountAddressCountry)
		FROM Cache_Accounts_LocationInfo a
		INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		WHERE b.IdWebsite IN (
				607
				,170
				,617
				,600
				)

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		VALUES ('usp_Cache_RefreshAccount - Accounts LocationInfo Refresh Completed')

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN

		RETURN
	END CATCH

	------------------------------------------------------------------------------------------------------------------------------    
	-- Accounts Brokers_ManuallyEntered    
	------------------------------------------------------------------------------------------------------------------------------    
	BEGIN TRY
		BEGIN TRAN

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		VALUES ('usp_Cache_RefreshAccount - Accounts Brokers_ManuallyEntered')

		TRUNCATE TABLE [dbo].[Brokers_ManuallyEntered_Processing]

		INSERT INTO [dbo].[Brokers_ManuallyEntered_Processing] (
			IdAccountGroup
			,IdAccount
			,IdBroker
			,IdBrokerForeignKey
			,IsBrokerAccount
			,CodeFeaturedBroker
			,BrokerName
			,BrokerLogo
			,BrokerPhonePrimary
			,BrokerPhoneOffice
			,PrimaryPhoneCountryCode
			,OfficePhoneCountryCode
			,BrokerFax
			,BrokerEmail
			,BrokerPhoto
			,BrokerProfile
			,BrokerAddressCountry
			,BrokerAddress1
			,BrokerAddress2
			,BrokerAddressCity
			,BrokerAddressState
			,BrokerAddressZip
			,BrokerLatitude
			,BrokerLongitude
			,BrokerZoomLevel
			,DateMark2Delete
			,BrokerActive
			,BrokerAddressDisplay
			,BrokerAdvertiser
			,CodeListingType
			,LocalSiteURL
			,LocalSiteSearchURL
			,WebContact
			,BrokerDirectoryBanner
			,DateCreated
			,DateLastUpdated
			,BrokerAddressCountryGroup
			,BrokerAddressStateGroup
			,BrokerAddressCounty
			,BrokerAddressNeighborhood
			,IncludeInBrokerDirectory
			,BrokerTitle
			,BrokerVideo
			)
		SELECT IdAccountGroup
			,IdAccount
			,IdBroker
			,IdBrokerForeignKey
			,IsBrokerAccount
			,CodeFeaturedBroker
			,BrokerName
			,BrokerLogo
			,BrokerPhonePrimary
			,BrokerPhoneOffice
			,PrimaryPhoneCountryCode
			,OfficePhoneCountryCode
			,BrokerFax
			,BrokerEmail
			,BrokerPhoto
			,BrokerProfile
			,BrokerAddressCountry
			,BrokerAddress1
			,BrokerAddress2
			,BrokerAddressCity
			,BrokerAddressState
			,BrokerAddressZip
			,BrokerLatitude
			,BrokerLongitude
			,BrokerZoomLevel
			,DateMark2Delete
			,BrokerActive
			,BrokerAddressDisplay
			,BrokerAdvertiser
			,CodeListingType
			,LocalSiteURL
			,LocalSiteSearchURL
			,WebContact
			,BrokerDirectoryBanner
			,DateCreated
			,DateLastUpdated
			,BrokerAddressCountryGroup
			,BrokerAddressStateGroup
			,BrokerAddressCounty
			,BrokerAddressNeighborhood
			,IncludeInBrokerDirectory
			,BrokerTitle
			,BrokerVideo
		FROM [ext].[vw_Brokers_ManuallyEntered] WITH (NOLOCK)

		TRUNCATE TABLE [dbo].[Brokers_ManuallyEntered]

		INSERT INTO [dbo].[Brokers_ManuallyEntered]
		SELECT *
		FROM [dbo].[Brokers_ManuallyEntered_Processing] WITH (NOLOCK)

		UPDATE a
		SET a.BrokerAddressCity = [dbo].[udf_InitCap](a.BrokerAddressCity)
			,a.BrokerAddressState = [dbo].[udf_InitCap](a.BrokerAddressState)
			,a.BrokerAddressCountry = [dbo].[udf_InitCap](a.BrokerAddressCountry)
		FROM [Brokers_ManuallyEntered] a
		INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		WHERE b.IdWebsite IN (
				607
				,170
				,617
				,600
				)

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		VALUES ('usp_Cache_RefreshAccount - Accounts Brokers_ManuallyEntered Completed')

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN

		RETURN
	END CATCH

	------------------------------------------------------------------------------------------------------------------------------    
	-- Accounts    
	------------------------------------------------------------------------------------------------------------------------------    
	/*    
  Cache_ParentAccounts Field Definitions:    
   IdAccountGroup  | Account Group ID    
   IdAccount   | Account ID    
   AccountName   | Account Name    
   IdParentAccount  | Direct Parent Account    
   IdParentAccountTop | Account ID Associated to Primary Website    
   IdAccountPrimary | Primary Account ID (the account itself unless configured otherwise in Configuration_WebsitePrimaryAccount)    
   IdWebsite   | ID of Primary Website (first website discovered traveling up the account tree, excluding specialty websites)    
   WebsiteURL   | Primary URL of Primary Website    
      
 */
	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Accounts Refresh Started')

	--Refreshes account hierarchy data    
	EXEC [ext].[usp_Refresh_AccountsHierarchy];

	TRUNCATE TABLE Cache_ParentAccounts_IN

	--Insert accounts linked to websites (non specialty sites only)    
	INSERT INTO Cache_ParentAccounts_IN (
		IdAccountGroup
		,IdAccount
		,AccountName
		,IdParentAccount
		,IdParentAccountTop
		,IdAccountPrimary
		,IdWebsite
		,WebsiteName
		)
	SELECT IdAccountGroup = a.IdAccountGroup
		,IdAccount = a.IdAccount
		,AccountName = a.AccountName
		,IdParentAccount = a.IdParentAccount
		,IdParentAccountTop = a.IdAccount
		,IdAccountPrimary = c.IdAccountPrimary
		,IdWebsite = b.IdWebsite
		,WebsiteName = d.WebsiteName
	FROM vw_Admin_Accounts a WITH (NOLOCK)
	INNER JOIN vw_Admin_AccountWebsiteLink b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN Configuration_WebsitePrimaryAccount c WITH (NOLOCK) ON b.IdWebsite = c.IdWebsite
	LEFT JOIN vw_Admin_Website d WITH (NOLOCK) ON b.IdWebsite = d.IdWebSite
	WHERE EXISTS (
			SELECT 1
			FROM Cache_AccountGroup WITH (NOLOCK)
			WHERE IdAccountGroup = a.IdAccountGroup
			)
		AND NOT EXISTS (
			SELECT 1
			FROM vw_CMS_SpecialtyWebsites WITH (NOLOCK)
			WHERE IdWebsite = b.IdWebsite
			);

	WITH ParentAccounts
	AS (
		--Insert accounts not linked to websites and check if parent account is linked (non specialty sites only)    
		SELECT IdAccountGroup = a.IdAccountGroup
			,IdAccount = a.IdAccount
			,AccountName = a.AccountName
			,IdParentAccount = a.IdParentAccount
			,IdParentAccountTop = a.IdParentAccount
			,SequenceNo = 0
			,WebsiteExists = CASE 
				WHEN EXISTS (
						SELECT 1
						FROM vw_Admin_AccountWebsiteLink WITH (NOLOCK)
						WHERE IdAccountGroup = a.IdAccountGroup
							AND IdAccount = a.IdParentAccount
							AND IdWebsite NOT IN (
								SELECT IdWebsite
								FROM vw_CMS_SpecialtyWebsites WITH (NOLOCK)
								)
						)
					THEN 1
				ELSE 0
				END
		FROM dbo.vw_Admin_Accounts a WITH (NOLOCK)
		WHERE EXISTS (
				SELECT 1
				FROM Cache_AccountGroup WITH (NOLOCK)
				WHERE IdAccountGroup = a.IdAccountGroup
				)
			AND NOT EXISTS (
				SELECT 1
				FROM vw_Admin_AccountWebsiteLink WITH (NOLOCK)
				WHERE IdAccountGroup = a.IdAccountGroup
					AND IdAccount = a.IdAccount
					AND IdWebsite NOT IN (
						SELECT IdWebsite
						FROM vw_CMS_SpecialtyWebsites WITH (NOLOCK)
						)
				)
		
		UNION ALL
		
		--Keep iterating until final primary account linked to website is found (non specialty sites only)    
		SELECT IdAccountGroup = a.IdAccountGroup
			,IdAccount = a.IdAccount
			,AccountName = a.AccountName
			,IdParentAccount = a.IdParentAccount
			,IdParentAccountTop = b.IdParentAccount
			,SequenceNo = a.SequenceNo + 1
			,IdWebsite = CASE 
				WHEN EXISTS (
						SELECT 1
						FROM vw_Admin_AccountWebsiteLink WITH (NOLOCK)
						WHERE IdAccountGroup = b.IdAccountGroup
							AND IdAccount = b.IdParentAccount
							AND IdWebsite NOT IN (
								SELECT IdWebsite
								FROM vw_CMS_SpecialtyWebsites WITH (NOLOCK)
								)
						)
					THEN 1
				ELSE 0
				END
		FROM ParentAccounts a
		INNER JOIN dbo.vw_Admin_Accounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdParentAccountTop = b.IdAccount
		WHERE EXISTS (
				SELECT 1
				FROM Cache_AccountGroup WITH (NOLOCK)
				WHERE IdAccountGroup = a.IdAccountGroup
				)
			AND a.WebsiteExists = 0
		)
	INSERT INTO Cache_ParentAccounts_IN (
		IdAccountGroup
		,IdAccount
		,AccountName
		,IdParentAccount
		,IdParentAccountTop
		,IdWebsite
		,WebsiteName
		)
	SELECT IdAccountGroup = x.IdAccountGroup
		,IdAccount = x.IdAccount
		,AccountName = x.AccountName
		,IdParentAccount = x.IdParentAccount
		,IdParentAccountTop = x.IdParentAccountTop
		,IdWebsite = y.IdWebsite
		,WebsiteName = z.WebsiteName
	FROM ParentAccounts x
	INNER JOIN vw_Admin_AccountWebsiteLink y WITH (NOLOCK) ON x.IdAccountGroup = y.IdAccountGroup
		AND x.IdParentAccountTop = y.IdAccount
	LEFT JOIN vw_Admin_Website z WITH (NOLOCK) ON y.IdWebSite = z.IdWebSite
	WHERE x.WebsiteExists = 1
		AND y.IdWebsite NOT IN (
			SELECT IdWebsite
			FROM vw_CMS_SpecialtyWebsites WITH (NOLOCK)
			)
	ORDER BY x.IdAccountGroup
		,y.IdAccount

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Accounts Refresh Completed')

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Custom Updates Started')
	
	DELETE
	FROM Cache_ParentAccounts_IN
	WHERE WebsiteName LIKE 'SIR Localization%'

	----TTRSIR  Account Update    
	DELETE
	FROM Cache_ParentAccounts_IN
	WHERE IdWebsite = 180
		AND IdAccount IN (
			63
			,559
			,764
			,905
			,2106
			,1510
			,3012
			,82905
			,83010
			,82743
			)

	----CORE Account Update    
	DELETE
	FROM Cache_ParentAccounts_IN
	WHERE IdWebsite = 562
		AND IdAccount = 563

	--UPDATE dbo.Cache_ParentAccounts set IdAccountGroup=10 WHERE IdWebsite=279    
	--Primary account is the account itself or the config account    
	UPDATE a
	SET IdAccountPrimary = ISNULL(b.IdAccountPrimary, a.IdAccount)
	FROM Cache_ParentAccounts_IN a WITH (ROWLOCK)
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON a.IdWebsite = b.IdWebsite

	--Get Primary Website URL    
	UPDATE a
	SET WebsiteURL = b.WebsiteUrl
	FROM Cache_ParentAccounts_IN a WITH (ROWLOCK)
	INNER JOIN vw_CMS_WebsiteURLsPerId b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
	WHERE b.IsDefault = 1

	--Override Website URL for DE    
	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET WebsiteURL = 'www.elliman.com'
	WHERE IdAccountGroup = 526

	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET IdAccountPrimary = 601
		,IdWebsite = 479
		,WebsiteName = 'List Sotheby''s International Realty'
	WHERE IdParentAccount = 76
		OR IdAccount = 76

	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET WebsiteURL = 'www.listsothebysrealty.com'
	WHERE IdWebsite = 479

	DELETE
	FROM Cache_ParentAccounts_IN
	WHERE IdWebsite = 1395

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Custom Updates Completed')

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Contact Info Update Started')

	----Get Contact Info    
	UPDATE a
	SET AccountLogo = NULLIF(b.AccountLogo, '')
		,PrimaryContactEmail = NULLIF(c.PrimaryContactEmail, '')
		,PrimaryContactPhone1 = ISNULL(c.PrimaryContactPhone1, ISNULL(bm.BrokerPhonePrimary, ''))
		,PrimaryContactPhone2 = NULLIF(c.PrimaryContactPhone2, '')
		,LocalSiteURL = ISNULL(bm.LocalSiteURL, '')
	FROM dbo.Cache_ParentAccounts_IN a WITH (NOLOCK)
	LEFT JOIN dbo.vw_Admin_Accounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN dbo.vw_Admin_Accounts_ContactInfo c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	LEFT JOIN Brokers_ManuallyEntered bm WITH (NOLOCK) ON a.IdAccount = bm.IdAccount
		AND a.IdAccountGroup = bm.IdAccountGroup

	--Apply Account Name Change for SIR Corp IdAccoungGroup = 10 / IdAccount = 11    
	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET AccountName = 'Sotheby''s International Realty'
	WHERE IdAccount = 11
		AND IdAccountGroup = 10

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Contact Info Update Completed')

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Virtual Account Setup Started')

	--Apply Account Name for Virtual Account Setup    
	INSERT INTO Cache_ParentAccounts_IN (
		IdAccountGroup
		,IdAccount
		,IdParentAccount
		,IdParentAccountTop
		,IdAccountPrimary
		,IdWebsite
		,AccountName
		,WebsiteURL
		,AccountLogo
		,PrimaryContactEmail
		,PrimaryContactPhone1
		,PrimaryContactPhone2
		,WebsiteName
		,LocalSiteURL
		)
	SELECT TOP 9 IdAccountGroup
		,0
		,--override for virtual account    
		IdParentAccount
		,IdParentAccountTop
		,IdAccountPrimary
		,IdWebsite
		,AccountName
		,WebsiteURL
		,CASE 
			WHEN IdAccountGroup = 514
				THEN 'https://s3.amazonaws.com/gtsmedia/[3c76c5f6-bebf-4304-8a03-423ce446cf7e]Logo.jpg'
			ELSE AccountLogo
			END
		,PrimaryContactEmail
		,PrimaryContactPhone1
		,PrimaryContactPhone2
		,WebsiteName
		,LocalSiteURL
	FROM Cache_ParentAccounts_IN WITH (NOLOCK)
	WHERE IdAccountGroup IN (
			SELECT IdAccountGroup
			FROM dbo.Cache_VirtualAccount WITH (NOLOCK)
			WHERE IdAccount = 0
			)
		AND IdAccount = IdParentAccountTop -- Use top level account for virutal account information    
		AND IdWebsite = CASE 
			WHEN IdAccountGroup = 526
				THEN 526
			WHEN IdAccountGroup = 680
				THEN 680
			ELSE IdWebsite
			END

	-- Use BrokerName Defined in Cache_VirtualAccount table for Overwrite    
	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET AccountName = b.BrokerName
	FROM Cache_ParentAccounts_IN a
		,dbo.Cache_VirtualAccount b
	WHERE a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Virtual Account Setup Completed')

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Custom Updates Started')

	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET PrimaryContactEmail = 'info@todaysir.com'
	WHERE IdWebsite = 397

	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET AccountName = REPLACE(AccountName, 'Willoughby Realty', 'Water Pointe')
		,WebsiteName = 'Water Pointe'
	WHERE IdWebsite = 483

	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET AccountName = REPLACE(AccountName, 'Willoughby', 'Water Pointe')
	WHERE IdWebsite = 483

	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET AccountName = 'Water Pointe Realty Group'
	WHERE IdWebsite = 483
		AND IdAccount = 484
		AND IdAccountGroup = 483

	UPDATE Cache_ParentAccounts_IN
	SET AccountLogo = 'https://s3.amazonaws.com/gabriels-velocity.media/%5B7b4e8b76-67d4-49a1-9c21-f4874f849acb%5DVenture_Google.jpg'
		,PrimaryContactEmail = 'info@venturesir.com'
		,PrimaryContactPhone1 = '925.359.9600'
	WHERE IdWebSite = 470

	--Override Website URL for Decker and Dreyfus    
	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET WebsiteURL = 'www.goldengatesir.com'
		,IdAccountPrimary = 83246
		,IdWebsite = 561
		,PrimaryContactEmail = 'info@ggsir.com'
	WHERE IdWebsite IN (
			288
			,398
			,395
			,561
			)

	--Override Website URL for HertiageSIR    
	UPDATE Cache_ParentAccounts_IN
	WITH (ROWLOCK)

	SET WebsiteURL = 'www.goldengatesir.com'
		,IdAccountPrimary = 83246
		,IdWebsite = 561
		,PrimaryContactEmail = 'info@ggsir.com'
		,WebsiteName = 'Heritage Sotheby''s International Realty'
	WHERE IdAccountGroup = 10
		AND IdAccount IN (
			786
			,730
			,82899
			,106
			)

	UPDATE Cache_ParentAccounts_IN
	SET ClientIdWebsite = IdWebsite

	UPDATE Cache_ParentAccounts_IN
	SET PrimaryContactEmail = 'info@saunders.com'
	WHERE IdWebsite = 524

	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'info@christiesrealestate.com'
		,PrimaryContactPhone1 = '212 468 7182'
		,localsiteURL = 'www.christiesrealestate.com'
		,AccountLogo = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/custom/Cire/CIRE-logo-black-background-300x300.jpg'
	WHERE ClientIdWebSite = 170
		AND IdAccount = 170
		AND IdAccountGroup = 170

	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'info@christiesrennj.com'
		,PrimaryContactPhone1 = '201-962-9553'
		,localsiteURL = 'christiesrennj.com'
		,AccountLogo = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/custom/Cire/CIRE-NNJ-logo-black-background-300x300.jpg'
	WHERE ClientIdWebSite = 607
		AND IdAccount = 83822
		AND IdAccountGroup = 170

	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'info@christiesrehudsonvalley.com'
		,PrimaryContactPhone1 = '845 205 3521'
		,localsiteURL = 'christiesrehudsonvalley.com'
		,AccountLogo = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/custom/Cire/CIRE-Westchester-logo-black-background-300x300.jpg'
	WHERE ClientIdWebSite = 600
		AND IdAccount = 83772
		AND IdAccountGroup = 170

	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'info@christiesrealestateseattle.com'
		,PrimaryContactPhone1 = '845 205 3521'
		,localsiteURL = 'christiesrealestateseattle.com'
		,AccountLogo = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/custom/Cire/CIRE-Seattle-logo-black-background-300x300.jpg'
	WHERE ClientIdWebSite = 617
		AND IdAccount = 83872
		AND IdAccountGroup = 170
		
	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'fairhaven@christiesrennj.com'
	WHERE ClientIdWebSite = 607
		AND IdAccount = 83950
		AND IdAccountGroup = 170
		
	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'allendale@christiesrennj.com'
	WHERE ClientIdWebSite = 607
		AND IdAccount = 83961
		AND IdAccountGroup = 170
		
	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'ringwood@christiesrennj.com'
	WHERE ClientIdWebSite = 607
		AND IdAccount = 83964
		AND IdAccountGroup = 170
		
	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'tenafly@christiesrennj.com'
	WHERE ClientIdWebSite = 607
		AND IdAccount = 83986
		AND IdAccountGroup = 170
		
	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'chappaqua@christiesrehudsonvalley.com'
	WHERE ClientIdWebSite = 600
		AND IdAccount = 83965
		AND IdAccountGroup = 170
		
	UPDATE Cache_ParentAccounts_IN
	SET Primarycontactemail = 'nyack@christiesrehudsonvalley.com'
	WHERE ClientIdWebSite = 600
		AND IdAccount = 83983
		AND IdAccountGroup = 170

	UPDATE A
	SET A.PrimaryContactEmail = B.EmailAddress
	FROM Cache_ParentAccounts_IN A
	INNER JOIN Configuration_AccountContactEmail B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount

	TRUNCATE TABLE Cache_ParentAccounts_IN_Accounts

	INSERT INTO Cache_ParentAccounts_IN_Accounts (
		IdAccountGroup
		,IdAccount
		)
	SELECT IdAccountGroup
		,IdAccount
	FROM Cache_ParentAccounts_IN

	IF EXISTS (
			SELECT TOP 1 1
			FROM Cache_ParentAccounts_IN_Accounts
			)
	BEGIN
		EXEC usp_Refresh_UpdateAccountHierarchy
	END

	UPDATE Cache_ParentAccounts_IN
	SET IdWebsite = 170
	WHERE IdWebSite IN (
			170
			,600
			,607
			,617
			)

	UPDATE Cache_ParentAccounts_IN
	SET localsiteURL = ISNULL(REPLACE(REPLACE(REPLACE(localsiteURL, 'http://', ''), 'https://', ''), 'www.', ''), '')
	WHERE IdWebsite = 170

	UPDATE Cache_ParentAccounts_IN
	SET IdWebsite = 526
	WHERE IdAccountGroup = 526
	
	UPDATE Cache_ParentAccounts_IN
	SET IdWebsite = 680
	WHERE IdAccountGroup = 680

	UPDATE Cache_ParentAccounts_IN
	SET AccountName = 'New York City'
	WHERE IdAccountGroup = 526
		AND IdAccount = 787

	----------------------------CLM-14004------------------------------    
	UPDATE dbo.Cache_ParentAccounts_IN
	SET PrimaryContactPhone1 = LTRIM(RTRIM(REPLACE(PrimaryContactPhone1, '+1', '')))
		,PrimaryContactPhone2 = LTRIM(RTRIM(REPLACE(PrimaryContactPhone2, '+1', '')))

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Custom Updates Completed')

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - Switch Process Started')

	--Clears the OUT table to preapre it to receive the old data    
	TRUNCATE TABLE Cache_ParentAccounts_OUT;

	BEGIN TRY
		BEGIN TRAN

		--Switch the old data to OUT table    
		ALTER TABLE Cache_ParentAccounts SWITCH TO Cache_ParentAccounts_OUT;

		--Switch the new data to main table    
		ALTER TABLE Cache_ParentAccounts_IN SWITCH TO Cache_ParentAccounts;

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		VALUES ('usp_Cache_RefreshAccount - Switch Process Completed')

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN

		DECLARE @ErrMsg VARCHAR(2000);

		SET @ErrMsg = ERROR_MESSAGE()
		SET @ErrMsg = 'Error: ' + @ErrMsg

		INSERT INTO [ext].[vw_Refresh_Log] (Message)
		SELECT @ErrMsg

		RAISERROR (
				@ErrMsg
				,16
				,1
				)

		RETURN
	END CATCH

	------------------------------------------------------------------------------------------------------------------------------    
	-- Account Website Link    
	------------------------------------------------------------------------------------------------------------------------------    
	--Refreshes Account Website Link data    
	EXEC [ext].[usp_Refresh_InternalAWL];

	TRUNCATE TABLE Admin_Internal_AccountWebsiteLink;

	INSERT INTO Admin_Internal_AccountWebsiteLink
	SELECT *
	FROM [ext].[vw_Admin_Internal_AccountWebsiteLink]

	------------------------------------------------------------------------------------------------------------------------------    
	-- Website Hierarchy    
	------------------------------------------------------------------------------------------------------------------------------    
	TRUNCATE TABLE Cache_Websites_AccountHierarchy

	INSERT INTO Cache_Websites_AccountHierarchy (
		IdWebsite
		,AccountHierarchy
		)
	SELECT b.ClientIdWebSite
		,b.AccountHierarchy
	FROM vw_Admin_AccountWebsiteLink a
	INNER JOIN Cache_ParentAccounts b ON a.IdWebSite = b.ClientIdWebSite
		AND a.IdAccount = b.IdAccount

	UPDATE Cache_Websites_AccountHierarchy
	SET AccountHierarchy = '526/526/1/777'
	WHERE IdWebsite IN (
			527
			,612
			)

	UPDATE CP
	SET CP.AccountHierarchy = CW.AccountHierarchy
	FROM Cache_ParentAccounts CP
	INNER JOIN Cache_Websites_AccountHierarchy CW ON CP.ClientIdWebSite = CW.IdWebsite
	WHERE CP.AccountHierarchy IS NULL

	INSERT INTO [ext].[vw_Refresh_Log] (Message)
	VALUES ('usp_Cache_RefreshAccount - SP Execution Completed')

	DELETE
	FROM [ext].[vw_Refresh_Log]
	WHERE DATEDIFF(dd, LogDateTime, GETDATE()) > 30
END
GO

GRANT EXEC
	ON [dbo].[usp_Cache_RefreshAccount]
	TO [crm]