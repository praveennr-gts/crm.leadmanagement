SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Cache_RefreshPortfolio]
AS
BEGIN
	SET NOCOUNT ON

	------Variable Declaration
	DECLARE @IdUser INT
		,@IdWebsite INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@Configuration VARCHAR(MAX)
		,@ClientIdWebsite INT

	-----------------------------------------------------------------------------------------
	BEGIN TRANSACTION

	TRUNCATE TABLE dbo.Cache_MyPortfolio_SavedEntryCount

	INSERT INTO Cache_MyPortfolio_SavedEntryCount (
		IdUser
		,IdWebsite
		,EntryType
		,CNT
		)
	SELECT IdUser
		,IdWebsite
		,EntryType
		,CNT = COUNT(*)
	FROM dbo.vw_Personalization_Saved_Searches_Listings a WITH (NOLOCK)
	WHERE MarkToDelete = 0
		AND EXISTS (
			SELECT 1
			FROM Cache_ParentAccounts WITH (NOLOCK)
			WHERE ClientIdWebSite = a.IdWebsite
			)
	GROUP BY IdUser
		,IdWebsite
		,EntryType

	COMMIT TRANSACTION

	-----------------------------------------------------------------------------------------
	--- GET WEBSITE USER's LAST LOGIN
	------------------------------------------------------------------------------------------
	SELECT IdWebsite
	INTO #SIR_Website
	FROM [ext].[vw_AccountWebsiteLink] a
	INNER JOIN [ext].[vw_AccountGroup] b ON a.IdAccountgroup = b.IdAccountgroup
	WHERE b.AdminGroupID = 1

	SELECT IdWebsite
	INTO #SIR_G1_Website
	FROM [ext].[vw_AccountWebsiteLink] a
	INNER JOIN [ext].[vw_AccountGroup] b ON a.IdAccountgroup = b.IdAccountgroup
	WHERE b.AdminGroupID = 8

	SELECT IdWebsite
	INTO #CIRE_Website
	FROM [ext].[vw_AccountWebsiteLink] a
	INNER JOIN [ext].[vw_AccountGroup] b ON a.IdAccountgroup = b.IdAccountgroup
	WHERE b.AdminGroupID = 3

	SELECT IdWebsite
	INTO #Brokers_Website
	FROM [ext].[vw_AccountWebsiteLink] a
	INNER JOIN [ext].[vw_AccountGroup] b ON a.IdAccountgroup = b.IdAccountgroup
	WHERE b.AdminGroupID = 5

	SELECT IdWebsite
	INTO #Brokers_G2_Website
	FROM [ext].[vw_AccountWebsiteLink] a
	INNER JOIN [ext].[vw_AccountGroup] b ON a.IdAccountgroup = b.IdAccountgroup
	WHERE b.AdminGroupID = 9

	SELECT IdWebsite
	INTO #Brokers_G3_Website
	FROM [ext].[vw_AccountWebsiteLink] a
	INNER JOIN [ext].[vw_AccountGroup] b ON a.IdAccountgroup = b.IdAccountgroup
	WHERE b.AdminGroupID = 10

	SELECT *
	INTO #WEB_USERS
	FROM (
		SELECT b.*
		FROM #SIR_Website a
		INNER JOIN [ext].[vw_User_Registration] b ON a.IdWebsite = b.IdWebsite
		
		UNION
		
		SELECT b.*
		FROM #SIR_G1_Website a
		INNER JOIN [ext].[vw_User_Registration] b ON a.IdWebsite = b.IdWebsite
		
		UNION
		
		SELECT b.*
		FROM #CIRE_Website a
		INNER JOIN [ext].[vw_User_Registration] b ON a.IdWebsite = b.IdWebsite
		
		UNION
		
		SELECT b.*
		FROM #Brokers_Website a
		INNER JOIN [ext].[vw_User_Registration] b ON a.IdWebsite = b.IdWebsite
		
		UNION
		
		SELECT b.*
		FROM #Brokers_G2_Website a
		INNER JOIN [ext].[vw_User_Registration] b ON a.IdWebsite = b.IdWebsite
		
		UNION
		
		SELECT b.*
		FROM #Brokers_G3_Website a
		INNER JOIN [ext].[vw_User_Registration] b ON a.IdWebsite = b.IdWebsite
		) d

	----------------------------------------------------------------------------------------------------------------------
	BEGIN TRANSACTION

	TRUNCATE TABLE dbo.Cache_MyPortfolio

	OPEN SYMMETRIC KEY GDPREncryptKey DECRYPTION BY CERTIFICATE GDPREncryptCertificate

	INSERT INTO dbo.Cache_MyPortfolio (
		IdUser
		,IdWebsite
		,IdAgent
		,Name
		,Email
		,Phone
		,EmailAlert
		,LastLogin
		,DateCreated
		,DateLastLogin
		,DateLastActive
		)
	SELECT B.*
		,DateLastLogin = ISNULL(C.LastLogin, B.DateCreated)
		,DateLastActive = ISNULL(C.LastLogin, B.DateCreated)
	FROM (
		SELECT IdUser
			,IdWebsite
			,IdAgent = NULLIF(REPLACE(AgentAssociationId, CONVERT(VARCHAR, IdWebsite) + '-a-', ''), '')
			,UserName = CONVERT(NVARCHAR(50), DECRYPTBYKEY(UserName_Encrypted))
			,Email = CONVERT(NVARCHAR(150), DECRYPTBYKEY(Email_Encrypted))
			,Phone = CONVERT(NVARCHAR(25), DECRYPTBYKEY(Phone_Encrypted))
			,EmailAlert
			,LastLogin = ISNULL(LastLogin, DateCreated)
			,DateCreated
		FROM dbo.vw_Personalization_User_Registration a WITH (NOLOCK)
		WHERE DateCreated IS NOT NULL
			AND EXISTS (
				SELECT 1
				FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
				WHERE ClientIdWebSite = a.IdWebsite
				)
			AND NOT EXISTS (
				SELECT 1
				FROM (
					SELECT COUNT(*) AS cnt
						,IdUser
					FROM dbo.vw_Personalization_User_Registration WITH (NOLOCK)
					GROUP BY IdUser
					) x
				WHERE cnt > 1
					AND IdUser = a.IdUser
				)
		) B
	LEFT JOIN #WEB_USERS C ON B.Iduser = C.Iduser
		AND B.IdWebsite = C.IdWebsite
	WHERE B.UserName IS NOT NULL

	CLOSE SYMMETRIC KEY GDPREncryptKey

	COMMIT TRANSACTION

	----------------------------------------------------------------------------------------
	IF DATEPART(hour, GETDATE()) = 8 -- Run this following part only during 8th hour of the day
	BEGIN

		TRUNCATE TABLE dbo.Archive_Cache_MyPortfolio_ListingImpression

		INSERT INTO dbo.Archive_Cache_MyPortfolio_ListingImpression (
			Iduser
			,Idlisting
			,ReportDate
			,DetailPageViewCount
			,Title
			,IdWebsite
			,IdAccountGroup
			,IdListing_Endeca
			)
		SELECT Iduser
			,Idlisting
			,ReportDate
			,DetailPageViewCount
			,Title
			,IdWebsite
			,IdAccountGroup
			,IdListing_Endeca
		FROM dbo.Cache_MyPortfolio_ListingImpression

		TRUNCATE TABLE dbo.Cache_MyPortfolio_ListingImpression_IN

		INSERT INTO dbo.Cache_MyPortfolio_ListingImpression_IN (
			Iduser
			,Idlisting
			,ReportDate
			,DetailPageViewCount
			,IdWebsite
			,IdAccountGroup
			,IdListing_Endeca
			)
		SELECT A.Iduser
			,A.Idlisting
			,A.ReportDate
			,A.DetailPageView_Count
			,A.IdWebsite
			,A.IdAccountGroup
			,CAST(A.IdAccountGroup AS VARCHAR(10))+'-l-'+A.IdListing
		FROM [ext].[vw_Report_ListingLevel_Impressions_Daily_ByUser] A
		INNER JOIN dbo.vw_CRM_ActiveWebsites B ON A.IdWebsite = B.IdWebsite
		WHERE A.DetailPageView_Count > 0

		INSERT INTO dbo.Cache_MyPortfolio_ListingImpression_IN (
			Iduser
			,Idlisting
			,ReportDate
			,DetailPageViewCount
			,IdWebsite
			,IdAccountGroup
			,IdListing_Endeca
			)
		SELECT Iduser
			,Idlisting
			,ReportDate
			,DetailPageViewCount
			,526
			,526
			,'526-l-'+IdListing
		FROM dbo.Cache_MyPortfolio_ListingImpression_DE

		UPDATE A
		SET A.Title = B.Title
		FROM dbo.Cache_MyPortfolio_ListingImpression_IN A
		INNER JOIN dbo.Archive_Cache_MyPortfolio_ListingImpression B ON A.IdListing_Endeca = B.IdListing_Endeca		

		UPDATE A
		SET A.Title = B.Title
		FROM dbo.Cache_MyPortfolio_ListingImpression_IN A
		INNER JOIN dbo.RecordLookup B ON A.IdListing_Endeca = B.IdRecord
		WHERE A.Title IS NULL

		UPDATE A
		SET A.Title = ISNULL(B.Address, '') + ISNULL(' $' + CAST(B.Price AS VARCHAR(50)), '') + ISNULL(' ' + CAST(B.BedRoom AS VARCHAR(10)) + ' BD', '') + ISNULL(' / ' + CAST(B.BathsFull AS VARCHAR(10)) + ' BA', '')
		FROM dbo.Cache_MyPortfolio_ListingImpression_IN A
		INNER JOIN ext.vw_CIRE_Endeca_Listings B ON A.IdListing_Endeca = B.IdListing
		WHERE A.Title IS NULL

		UPDATE A
		SET A.Title = ISNULL(B.Address, '') + ISNULL(' $' + CAST(B.Price AS VARCHAR(50)), '') + ISNULL(' ' + CAST(B.BedRoom AS VARCHAR(10)) + ' BD', '') + ISNULL(' / ' + CAST(B.BathsFull AS VARCHAR(10)) + ' BA', '')
		FROM dbo.Cache_MyPortfolio_ListingImpression_IN A
		INNER JOIN ext.vw_IndBrokers_Endeca_Listings B ON A.IdListing_Endeca = B.IdListing
		WHERE A.Title IS NULL

		UPDATE A
		SET A.Title = ISNULL(B.Address, '') + ISNULL(' $' + CAST(B.Price AS VARCHAR(50)), '') + ISNULL(' ' + CAST(B.BedRoom AS VARCHAR(10)) + ' BD', '') + ISNULL(' / ' + CAST(B.BathsFull AS VARCHAR(10)) + ' BA', '')
		FROM dbo.Cache_MyPortfolio_ListingImpression_IN A
		INNER JOIN ext.vw_IndBrokersG2_Endeca_Listings B ON A.IdListing_Endeca = B.IdListing
		WHERE A.Title IS NULL

		UPDATE A
		SET A.Title = ISNULL(B.Address, '') + ISNULL(' $' + CAST(B.Price AS VARCHAR(50)), '') + ISNULL(' ' + CAST(B.BedRoom AS VARCHAR(10)) + ' BD', '') + ISNULL(' / ' + CAST(B.BathsFull AS VARCHAR(10)) + ' BA', '')
		FROM dbo.Cache_MyPortfolio_ListingImpression_IN A
		INNER JOIN ext.vw_NYPortal_Endeca_Listings B ON A.IdListing_Endeca = B.IdListing
		WHERE A.Title IS NULL

		UPDATE A
		SET A.Title = ISNULL(B.Address, '') + ISNULL(' $' + CAST(B.Price AS VARCHAR(50)), '') + ISNULL(' ' + CAST(B.BedRoom AS VARCHAR(10)) + ' BD', '') + ISNULL(' / ' + CAST(B.BathsFull AS VARCHAR(10)) + ' BA', '')
		FROM dbo.Cache_MyPortfolio_ListingImpression_IN A
		INNER JOIN ext.vw_IndBrokersG3_Endeca_Listings B ON A.IdListing_Endeca = B.IdListing
		WHERE A.Title IS NULL

		UPDATE A
		SET A.Title = ISNULL(B.Address, '') + ISNULL(' $' + CAST(B.Price AS VARCHAR(50)), '') + ISNULL(' ' + CAST(B.BedRoom AS VARCHAR(10)) + ' BD', '') + ISNULL(' / ' + CAST(B.BathsFull AS VARCHAR(10)) + ' BA', '')
		FROM dbo.Cache_MyPortfolio_ListingImpression_IN A
		INNER JOIN ext.vw_SIR_Endeca_Listings B ON A.IdListing_Endeca = B.IdListing
		WHERE A.Title IS NULL

		UPDATE A
		SET A.Title = ISNULL(B.Address, '') + ISNULL(' $' + CAST(B.Price AS VARCHAR(50)), '') + ISNULL(' ' + CAST(B.BedRoom AS VARCHAR(10)) + ' BD', '') + ISNULL(' / ' + CAST(B.BathsFull AS VARCHAR(10)) + ' BA', '')
		FROM dbo.Cache_MyPortfolio_ListingImpression_IN A
		INNER JOIN ext.vw_SIRAffG1_Endeca_Listings B ON A.IdListing_Endeca = B.IdListing
		WHERE A.Title IS NULL

		TRUNCATE TABLE Cache_MyPortfolio_ListingImpression;

		ALTER TABLE Cache_MyPortfolio_ListingImpression_IN SWITCH TO Cache_MyPortfolio_ListingImpression;

	END

	----------------------------------------------------------------------------------
	SELECT *
	INTO #Cache_MyPortfolio_temp
	FROM Cache_MyPortfolio a
	WHERE DATEDIFF(dd, a.DateCreated, GETDATE()) <= 1
		AND (
			(
				a.IdWebsite = 180
				AND ISNULL(a.IdAgent, '') <> ''
				)
			OR a.IdWebsite <> 180
			);

	WITH CTE
	AS (
		SELECT *
		FROM Configuration_WebsitePrimaryAccount
		WHERE IdWebsite IN (
				SELECT IdWebsite
				FROM Cache_ParentAccounts
				WHERE IdAccountGroup = 10
				)
		)
	SELECT a.*
		,CASE 
			WHEN (ISNULL(a.Idagent, '') = '')
				THEN b.IdAccountPrimary
			END AS IdAccount
	INTO #Cache_MyPortfolio_temp_IdAccount
	FROM #Cache_MyPortfolio_temp a
	LEFT JOIN CTE b ON a.IdWebsite = b.IdWebsite

	UPDATE #Cache_MyPortfolio_temp_IdAccount
	SET IdAgent = LTRIM(RTRIM(REPLACE(SUBSTRING(IdAgent, CHARINDEX('-a-', IdAgent), LEN(IdAgent)), '-a-', '')))
	WHERE IdAgent LIKE '%-a-%'

	-----------------------------------------------------------------------------------------
	-- Get Barker Realty Site and Lenihan SIR  Registered Portfolio Users for the Last Two Days
	SELECT DISTINCT a.IdUser
		,a.IdWebsite
		,a.DateCreated
		,COALESCE(a.Idaccount, d.idaccount, CWNA.IdAccount, c.IdAccount) AS Idaccount
		,b.IdAccountGroup
	INTO #RegisteredUsers
	FROM #Cache_MyPortfolio_temp_IdAccount a WITH (NOLOCK)
	INNER JOIN dbo.Cache_ParentAccounts b WITH (NOLOCK) ON a.IdWebsite = b.ClientIdWebsite
	INNER JOIN dbo.Configuration_Feature c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
	LEFT JOIN Configuration_WebsitePrimaryAccount w WITH (NOLOCK) ON w.IdWebsite = b.ClientIdWebSite
		AND (
			w.IdAccountPrimary = c.IdAccount
			OR b.IdAccount = c.IdAccount
			OR (c.IdAccount = 0 AND w.IdWebsite IS NULL)
			)
	LEFT JOIN dbo.Cache_Agent d WITH (NOLOCK) ON b.IdAccountGroup = d.IdAccountGroup
		AND a.IdAgent = d.IdAgent
	LEFT JOIN Lead e WITH (NOLOCK) ON a.IdUser = e.IdUser
	LEFT JOIN Configuration_WebsiteNonAgentIdAccount CWNA ON b.IdWebsite = CWNA.IdWebsite
	WHERE e.IdLead IS NULL

	--- Convert To Leads
	SELECT @IdUser = MIN(IdUser)
	FROM #RegisteredUsers

	WHILE ISNULL(@IdUser, 0) > 0
	BEGIN
		SELECT @IdWebsite = a.IdWebsite
			,@IdAccount = a.IdAccount
			,@IdAccountGroup = a.IdAccountGroup
		FROM #RegisteredUsers a
		WHERE a.IdUser = @IdUser
		
		SELECT @ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

		SELECT @Configuration = Configuration
		FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @ClientIdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)
		
		SET @IdAccount = CASE 
				WHEN ISNULL(dbo.udf_CRM_GetConfigurationInfoKeyValue(@Configuration, 'enableSingleAccount'), '') = 'true'
					THEN @IdAccount
				ELSE 0
				END

		EXEC usp_CRM_ConvertMyPortfolioUserToLead @IdUser = @IdUser
			,@IdWebsite = @IdWebsite
			,@IdAccount = @IdAccount
			,@IdAccountGroup = @IdAccountGroup
			,@AutoConvert = 1

		SELECT @IdUser = MIN(IdUser)
		FROM #RegisteredUsers
		WHERE IdUser > @IdUser
	END

	EXEC usp_CRM_Saved_Searches_Listings_Notification
END
GO
GRANT EXEC
	ON [dbo].usp_Cache_RefreshPortfolio
	TO [crm]