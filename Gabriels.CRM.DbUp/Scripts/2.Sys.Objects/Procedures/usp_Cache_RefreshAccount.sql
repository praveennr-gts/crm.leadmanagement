SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_RefreshAccount') IS NOT NULL
	DROP PROCEDURE usp_Cache_RefreshAccount
GO

CREATE PROCEDURE [dbo].[usp_Cache_RefreshAccount]
AS
BEGIN
	INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
	VALUES ('usp_Cache_RefreshAccount - SP Execution Started')

	SET NOCOUNT ON

	--01/05/15: CLM-676 - Removed table Cache_AccountWebsiteAssociation and added new fields to table Cache_ParentAccounts
	--01/23/15: CLM-754 - Add agent count history
	--04/24/15: CLM-1048 - Split portfolio refresh section into it's own SP (usp_Cache_RefreshPortfolio)
	--06/05/15: CLM-1162 - Refresh Cache_PipelineInfo on production environment
	--07/10/15: CLM-1252 - Added Cache_Internal_AccountWebsiteLink
	--07/16/15: Added Cache_Listing_AreaDesc
	--09/01/15: CLM-1405 - Add custom agent headshots for Decker Bullock agents
	------------------------------------------------------------------------------------------------------------------------------
	-- Account Group
	------------------------------------------------------------------------------------------------------------------------------
	BEGIN TRY
		BEGIN TRAN

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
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
				,3
				,5
				,8
				,9
				,10
				)

		UPDATE dbo.Cache_AccountGroup
		WITH (ROWLOCK)

		SET Description = 'Douglas Elliman'
		WHERE IdAccountGroup = 520

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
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

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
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

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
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

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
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

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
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

	INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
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

	INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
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
	BEGIN TRY
		BEGIN TRAN

		/*
			Cache_ParentAccounts Field Definitions:
				IdAccountGroup		|	Account Group ID
				IdAccount			|	Account ID
				AccountName			|	Account Name
				IdParentAccount		|	Direct Parent Account
				IdParentAccountTop	|	Account ID Associated to Primary Website
				IdAccountPrimary	|	Primary Account ID (the account itself unless configured otherwise in Configuration_WebsitePrimaryAccount)
				IdWebsite			|	ID of Primary Website (first website discovered traveling up the account tree, excluding specialty websites)
				WebsiteURL			|	Primary URL of Primary Website
		
		*/
		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Accounts Refresh Started')

		TRUNCATE TABLE Cache_ParentAccounts_Process

		--Insert accounts linked to websites (non specialty sites only)
		INSERT INTO Cache_ParentAccounts_Process (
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
		INSERT INTO Cache_ParentAccounts_Process (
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

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Accounts Refresh Completed')

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Custom Updates Started')

		----TTRSIR  Account Update
		DELETE
		FROM Cache_ParentAccounts_Process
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
		FROM Cache_ParentAccounts_Process
		WHERE IdWebsite = 562
			AND IdAccount = 563

		--UPDATE dbo.Cache_ParentAccounts set IdAccountGroup=10 WHERE IdWebsite=279
		--Primary account is the account itself or the config account
		UPDATE a
		SET IdAccountPrimary = ISNULL(b.IdAccountPrimary, a.IdAccount)
		FROM Cache_ParentAccounts_Process a WITH (ROWLOCK)
		LEFT JOIN Configuration_WebsitePrimaryAccount b ON a.IdWebsite = b.IdWebsite

		--Get Primary Website URL
		UPDATE a
		SET WebsiteURL = b.WebsiteUrl
		FROM Cache_ParentAccounts_Process a WITH (ROWLOCK)
		INNER JOIN vw_CMS_WebsiteURLsPerId b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
		WHERE b.IsDefault = 1

		--Override Website URL for BHHS Results
		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET WebsiteURL = 'bhhsresults.com/?'
		WHERE IdWebsite = 530

		--Override Website URL for Mauritius SIR
		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET WebsiteURL = 'sir.mu'
		WHERE IdWebsite = 487

		--Override Website URL for Warburg
		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET WebsiteURL = 'www.warburgrealty.com?'
		WHERE IdWebsite = 533

		--Override Website URL for DE
		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET WebsiteURL = 'www.elliman.com'
		WHERE IdAccountGroup = 526

		-----Dreyfus IdAccount, Idwebsite update
		--update dbo.Cache_ParentAccounts WITH(ROWLOCK)
		--set IdAccountPrimary=3001,IdWebsite=561
		--WHERE IdWebsite IN(561) AND IdAccount in(2795,3001,3002,3003,3006,4201,4297,83462,83464,83623)
		-----Bay IdAccount, Idwebsite update
		--update dbo.Cache_ParentAccounts WITH(ROWLOCK)
		--set IdAccountPrimary=689,IdWebsite=561
		--WHERE IdWebsite=561 AND IdAccount in(94,130,518,621,689,698,932,2000,2984,3052,3151,3351,5012,82509,83476,83478,83480,83482,83484,83486,83488)
		-----Decker IdAccount, Idwebsite update
		--update dbo.Cache_ParentAccounts WITH(ROWLOCK)
		--set IdAccountPrimary=517,IdWebsite=561
		--WHERE IdWebsite=561 AND IdAccount IN(98,517,632,702,907,2152,2196,3266,3313,3501,3927,4019,4208,4381,4887,83362,83363)
		--List SIR IdAccount, Idwebsite update
		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET IdAccountPrimary = 601
			,IdWebsite = 479
			,WebsiteName = 'List Sotheby''s International Realty'
		WHERE IdParentAccount = 76
			OR IdAccount = 76

		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET WebsiteURL = 'www.listsothebysrealty.com'
		WHERE IdWebsite = 479

		DELETE
		FROM Cache_ParentAccounts_Process
		WHERE IdWebsite = 1395

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Custom Updates Completed')

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Contact Info Update Started')

		----Get Contact Info
		UPDATE a
		SET AccountLogo = NULLIF(b.AccountLogo, '')
			,PrimaryContactEmail = NULLIF(c.PrimaryContactEmail, '')
			,PrimaryContactPhone1 = ISNULL(c.PrimaryContactPhone1, ISNULL(bm.BrokerPhonePrimary, ''))
			,PrimaryContactPhone2 = NULLIF(c.PrimaryContactPhone2, '')
			,LocalSiteURL = ISNULL(bm.LocalSiteURL,'')
		FROM dbo.Cache_ParentAccounts_Process a WITH (NOLOCK)
		LEFT JOIN dbo.vw_Admin_Accounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		LEFT JOIN dbo.vw_Admin_Accounts_ContactInfo c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
			AND a.IdAccount = c.IdAccount
		LEFT JOIN Brokers_ManuallyEntered bm WITH (NOLOCK) ON a.IdAccount = bm.IdAccount
			AND a.IdAccountGroup = bm.IdAccountGroup

		--Apply Account Name Change for SIR Corp IdAccoungGroup = 10 / IdAccount = 11
		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET AccountName = 'Sotheby''s International Realty'
		WHERE IdAccount = 11
			AND IdAccountGroup = 10

		----Change the Account name for CORE
		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET AccountName = 'CORE'
		WHERE IdWebsite = 562

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Contact Info Update Completed')

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Virtual Account Setup Started')

		--Apply Account Name for Virtual Account Setup
		INSERT INTO Cache_ParentAccounts_Process (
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
		FROM Cache_ParentAccounts_Process WITH (NOLOCK)
		WHERE IdAccountGroup IN (
				SELECT IdAccountGroup
				FROM dbo.Cache_VirtualAccount WITH (NOLOCK)
				WHERE IdAccount = 0
				)
			AND IdAccount = IdParentAccountTop -- Use top level account for virutal account information
			AND IdWebsite = CASE WHEN IdAccountGroup = 526 THEN 526 ELSE IdWebsite END

		-- Update OfficeLogo, OfficePhone for TTR -- 
		UPDATE a
		WITH (ROWLOCK)

		SET AccountLogo = b.AccountLogo
			,PrimaryContactPhone1 = b.PrimaryContactPhone1
		FROM Cache_ParentAccounts_Process a
		INNER JOIN Cache_ParentAccounts_Process b ON a.IdWebsite = b.IdWebsite
		WHERE b.IdWebsite = 279
			AND b.IdAccount = 905
			AND a.IdAccount = 0

		-- Use BrokerName Defined in Cache_VirtualAccount table for Overwrite
		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET AccountName = b.BrokerName
		FROM Cache_ParentAccounts_Process a
			,dbo.Cache_VirtualAccount b
		WHERE a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Virtual Account Setup Completed')

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Custom Updates Started')

		----Rodeo Primary email update
		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET PrimaryContactEmail = 'crm@rodeore.com'
		WHERE IdWebsite = 546
			AND PrimaryContactEmail IS NULL

		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET PrimaryContactEmail = 'info@atlantafinehomes.com'
		WHERE IdWebsite = 258

		UPDATE Cache_ParentAccounts_Process
		SET OfficeName = 'North Atlanta'
		WHERE idwebsite = 258
			AND idaccount = 913

		UPDATE Cache_ParentAccounts_Process
		SET OfficeName = 'Buckhead'
		WHERE idwebsite = 258
			AND idaccount = 948

		UPDATE Cache_ParentAccounts_Process
		SET OfficeName = 'Intown'
		WHERE idwebsite = 258
			AND idaccount = 1486

		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET PrimaryContactEmail = 'listings@carvillsir.com'
		WHERE IdWebsite = 436

		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET PrimaryContactEmail = 'listinglead@townresidential.com'
		WHERE IdWebsite = 567
			AND ISNULL(PrimaryContactEmail, '') = ''

		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET PrimaryContactEmail = 'info@todaysir.com'
		WHERE IdWebsite = 397

		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET AccountName = REPLACE(AccountName, 'Willoughby Realty', 'Water Pointe')
			,WebsiteName = 'Water Pointe'
		WHERE IdWebsite = 483

		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET AccountName = REPLACE(AccountName, 'Willoughby', 'Water Pointe')
		WHERE IdWebsite = 483

		UPDATE Cache_ParentAccounts_Process
		WITH (ROWLOCK)

		SET AccountName = 'Water Pointe Realty Group'
		WHERE IdWebsite = 483
			AND IdAccount = 484
			AND IdAccountGroup = 483

		UPDATE Cache_ParentAccounts_Process
		SET AccountLogo = 'https://s3.amazonaws.com/xcelerate.media/%5B7b4e8b76-67d4-49a1-9c21-f4874f849acb%5DVenture_Google.jpg'
			,PrimaryContactEmail = 'info@venturesir.com'
			,PrimaryContactPhone1 = '925.359.9600'
		WHERE IdWebSite = 470

		--Override Website URL for Decker and Dreyfus
		UPDATE Cache_ParentAccounts_Process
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
		UPDATE Cache_ParentAccounts_Process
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

		UPDATE Cache_ParentAccounts_Process
		SET PrimaryContactEmail = 'broker@guamhome.com'
			,PrimaryContactPhone1 = '671 649 4361'
		WHERE IdAccountGroup = 558

		UPDATE Cache_ParentAccounts_Process
		SET PrimaryContactEmail = 'info@ttrsir.com'
		WHERE IdAccountGroup = 279

		UPDATE Cache_ParentAccounts_Process
		SET ClientIdWebsite = IdWebsite

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Delta Process Started')

		-- Insert New Accounts 		
		INSERT INTO Cache_ParentAccounts
		SELECT CP.*
		FROM Cache_ParentAccounts_Process CP
		LEFT JOIN Cache_ParentAccounts C ON CP.IdAccountGroup = C.IdAccountGroup
			AND CP.IdWebsite = C.IdWebsite
			AND CP.IdAccount = C.IdAccount
		WHERE C.IdAccount IS NULL

		-- Delete Old Accounts
		DELETE C
		FROM Cache_ParentAccounts C
		LEFT JOIN Cache_ParentAccounts_Process CP ON CP.IdAccountGroup = C.IdAccountGroup
			AND CP.IdWebsite = C.IdWebsite
			AND CP.IdAccount = C.IdAccount
		WHERE CP.IdAccount IS NULL

		-- Update existing accounts if there are any changes
		DECLARE @Delta_Table TABLE (
			IdWebsite INT
			,IdAccountGroup INT
			,IdAccount INT
			)

		INSERT INTO @Delta_Table (
			IdWebsite
			,IdAccountGroup
			,IdAccount
			)
		SELECT IdWebsite
			,IdAccountGroup
			,IdAccount
		FROM (
			SELECT IdAccountGroup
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
				,OfficeName
				,LocalSiteURL
			FROM Cache_ParentAccounts
			
			EXCEPT
			
			SELECT IdAccountGroup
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
				,OfficeName
				,LocalSiteURL
			FROM Cache_ParentAccounts_Process
			) T

		UPDATE C
		SET C.IdAccountGroup = CP.IdAccountGroup
			,C.IdAccount = CP.IdAccount
			,C.IdParentAccount = CP.IdParentAccount
			,C.IdParentAccountTop = CP.IdParentAccountTop
			,C.IdAccountPrimary = CP.IdAccountPrimary
			,C.IdWebsite = CP.IdWebsite
			,C.AccountName = CP.AccountName
			,C.WebsiteURL = CP.WebsiteURL
			,C.AccountLogo = CP.AccountLogo
			,C.PrimaryContactEmail = CP.PrimaryContactEmail
			,C.PrimaryContactPhone1 = CP.PrimaryContactPhone1
			,C.PrimaryContactPhone2 = CP.PrimaryContactPhone2
			,C.WebsiteName = CP.WebsiteName
			,C.OfficeName = CP.OfficeName
			,C.ClientIdWebSite = CP.IdWebsite
			,C.LocalSiteURL = CP.LocalSiteURL
		FROM Cache_ParentAccounts C
		INNER JOIN @Delta_Table D ON C.IdWebsite = D.IdWebsite
			AND C.IdAccountGroup = D.IdAccountGroup
			AND C.IdAccount = D.IdAccount
		INNER JOIN Cache_ParentAccounts_Process CP ON CP.IdWebsite = D.IdWebsite
			AND CP.IdAccountGroup = D.IdAccountGroup
			AND CP.IdAccount = D.IdAccount

		--UPDATE Cache_ParentAccounts
		--SET IdWebsite = 526
		--	,IdAccountPrimary = 537
		--	,IdParentAccount = 1
		--	,IdParentAccountTop = 1
		--WHERE IdAccountGroup = 526
		--	AND IdAccount IN (
		--		564
		--		,643
		--		,704
		--		)
		UPDATE Cache_ParentAccounts
		SET PrimaryContactEmail = 'info@saunders.com'
		WHERE IdWebsite = 524

		UPDATE Cache_ParentAccounts
		SET Primarycontactemail = 'info@christiesrealestate.com'
			,PrimaryContactPhone1 = '212 468 7182'
			,localsiteURL = 'www.christiesrealestate.com'
			,AccountLogo = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/Cire/CIRE-logo-black-background-300x300.jpg'
		WHERE ClientIdWebSite = 170
			AND IdAccount = 170
			AND IdAccountGroup = 170

		UPDATE Cache_ParentAccounts
		SET Primarycontactemail = 'info@christiesrennj.com'
			,PrimaryContactPhone1 = '201-962-9553'
			,localsiteURL = 'christiesrennj.com'
			,AccountLogo = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/Cire/CIRE-NNJ-logo-black-background-300x300.jpg'
		WHERE ClientIdWebSite = 607
			AND IdAccount = 83822
			AND IdAccountGroup = 170

		UPDATE Cache_ParentAccounts
		SET Primarycontactemail = 'info@christiesrehudsonvalley.com'
			,PrimaryContactPhone1 = '845 205 3521'
			,localsiteURL = 'christiesrehudsonvalley.com'
			,AccountLogo = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/Cire/CIRE-Westchester-logo-black-background-300x300.jpg'
		WHERE ClientIdWebSite = 600
			AND IdAccount = 83772
			AND IdAccountGroup = 170

		UPDATE Cache_ParentAccounts
		SET Primarycontactemail = 'info@christiesrealestateseattle.com'
			,PrimaryContactPhone1 = '845 205 3521'
			,localsiteURL = 'christiesrealestateseattle.com'
			,AccountLogo = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/Cire/CIRE-Seattle-logo-black-background-300x300.jpg'
		WHERE ClientIdWebSite = 617
			AND IdAccount = 83872
			AND IdAccountGroup = 170

		UPDATE A
		SET A.PrimaryContactEmail = B.EmailAddress
		FROM Cache_ParentAccounts A
		INNER JOIN Configuration_AccountContactEmail B ON A.IdAccountGroup = B.IdAccountGroup
			AND A.IdAccount = B.IdAccount

		TRUNCATE TABLE Admin_Internal_AccountWebsiteLink

		INSERT INTO Admin_Internal_AccountWebsiteLink
		SELECT *
		FROM [ext].[vw_Admin_Internal_AccountWebsiteLink]

		--UPDATE a
		--SET a.AccountHierarchy = CAST(a.IdAccountGroup AS VARCHAR)+'/'+STUFF((
		--			SELECT '/' + CAST(IdAccount AS VARCHAR)
		--			FROM dbo.[udfEndeca_GetParentAccounts](a.IdAccountGroup, a.IdAccount)
		--			ORDER BY [LEVEL] DESC
		--			FOR XML PATH('')
		--			), 1, 1, '')
		--FROM Cache_ParentAccounts a

		UPDATE a
		SET a.AccountHierarchy = CAST(a.IdAccountGroup AS VARCHAR)+'/'+STUFF((
					SELECT '/' + CAST(IdAccount AS VARCHAR)
					FROM dbo.[udfEndeca_GetParentAccounts](a.IdAccountGroup, a.IdAccount)
					ORDER BY [LEVEL] DESC
					FOR XML PATH('')
					), 1, 1, '')
		FROM Cache_ParentAccounts a
		WHERE IdAccountGroup = 10

		UPDATE a
		SET a.AccountHierarchy = CAST(a.IdAccountGroup AS VARCHAR)+'/'+STUFF((
					SELECT '/' + CAST(IdAccount AS VARCHAR)
					FROM dbo.[udfEndeca_GetParentAccounts](a.IdAccountGroup, a.IdAccount)
					ORDER BY [LEVEL] DESC
					FOR XML PATH('')
					), 1, 1, '')
		FROM Cache_ParentAccounts a
		WHERE IdAccountGroup = 170

		UPDATE a
		SET a.AccountHierarchy = CAST(a.IdAccountGroup AS VARCHAR)+'/'+STUFF((
					SELECT '/' + CAST(IdAccount AS VARCHAR)
					FROM dbo.[udfEndeca_GetParentAccounts](a.IdAccountGroup, a.IdAccount)
					ORDER BY [LEVEL] DESC
					FOR XML PATH('')
					), 1, 1, '')
		FROM Cache_ParentAccounts a
		WHERE IdAccountGroup NOT IN(10,170)

		UPDATE Cache_ParentAccounts
		SET IdWebsite = 170
		WHERE IdWebSite IN (
				170
				,600
				,607
				,617
				)

		UPDATE Cache_ParentAccounts
		SET IdWebsite = 526
		WHERE IdAccountGroup = 526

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

		UPDATE Cache_Websites_AccountHierarchy SET AccountHierarchy = '526/526/1/777'  WHERE IdWebsite IN(527,612)

		UPDATE CP
		SET CP.AccountHierarchy = CW.AccountHierarchy
		FROM Cache_ParentAccounts CP
		INNER JOIN Cache_Websites_AccountHierarchy CW ON CP.ClientIdWebSite = CW.IdWebsite
		WHERE CP.AccountHierarchy IS NULL

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Delta Process Completed')

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Custom Updates Completed')

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Email Process Started')

		INSERT INTO crm.dbo.Queue_Email (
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
			,'Account'
			,'Account'
			,''
			,''
			,GETDATE()
			,100
			)

		IF (
				SELECT count(*)
				FROM Log_KuperSIR_ListingReport_Failed
				) > 10
		BEGIN
			INSERT INTO crm.dbo.Queue_Email (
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
				,'praveen@gabriels.net,ragul@gabriels.net'
				,''
				,''
				,'Kuper Listing report display failed'
				,'Kuper Listing report display failed'
				,''
				,''
				,GETDATE()
				,100
				)
		END

		INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
		VALUES ('usp_Cache_RefreshAccount - Email Process Completed')

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN
		SELECT ERROR_MESSAGE();
		RETURN
	END CATCH

	------------------------------------------------------------------------------------------------------------------------------
	-- Pipeline Info
	------------------------------------------------------------------------------------------------------------------------------
	INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
	VALUES ('usp_Cache_RefreshAccount - Pipeline Info Refresh Started')

	IF dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') = 'Production'
	BEGIN
		BEGIN TRY
			BEGIN TRAN

			TRUNCATE TABLE dbo.Cache_PipelineInfo

			INSERT INTO dbo.Cache_PipelineInfo (
				IdWebsite
				,Host
				,Port
				)
			SELECT IdWebsite
				,Host
				,Port
			FROM dbo.vw_CMS_RENO_Pipelines WITH (NOLOCK)
			WHERE IdPipelineType = 1

			IF NOT EXISTS (
					SELECT *
					FROM Cache_PipelineInfo WITH (NOLOCK)
					WHERE IdWebsite = 493
					)
			BEGIN
				INSERT INTO Cache_PipelineInfo (
					IdWebsite
					,Host
					,Port
					)
				VALUES (
					493
					,'172.20.55.40'
					,10980
					)
			END

			DELETE
			FROM Cache_PipelineInfo
			WHERE IdWebsite IN (
					524
					,514
					)

			INSERT INTO Cache_PipelineInfo (
				IdWebsite
				,Host
				,Port
				)
			VALUES (
				524
				,'172.20.55.40'
				,10980
				)
				,(
				514
				,'172.20.55.40'
				,10980
				)
				,(
				562
				,'172.20.55.40'
				,10980
				)

			UPDATE Cache_PipelineInfo
			WITH (ROWLOCK)

			SET Port = 10940
			WHERE IdWebsite = 170

			UPDATE Cache_PipelineInfo
			WITH (ROWLOCK)

			SET port = 10984
			WHERE IdWebsite = 526

			UPDATE Cache_PipelineInfo
			WITH (ROWLOCK)

			SET port = 10986
			WHERE idwebsite = 567

			INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
			VALUES ('usp_Cache_RefreshAccount - Pipeline Info Refresh Started')

			COMMIT TRAN
		END TRY

		BEGIN CATCH
			ROLLBACK TRAN

			RETURN
		END CATCH
	END

	INSERT INTO CRM_Listings.dbo.Refresh_Log (Message)
	VALUES ('usp_Cache_RefreshAccount - SP Execution Completed')

	DELETE
	FROM CRM_Listings.dbo.Refresh_Log
	WHERE DATEDIFF(dd, LogDateTime, GETDATE()) > 30
END

GO

GRANT EXEC
	ON [dbo].usp_Cache_RefreshAccount
	TO [crm]