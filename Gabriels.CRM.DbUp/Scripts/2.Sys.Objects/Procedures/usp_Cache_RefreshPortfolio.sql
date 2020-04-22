SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_RefreshPortfolio') IS NOT NULL
	DROP PROCEDURE usp_Cache_RefreshPortfolio
GO

CREATE PROCEDURE [dbo].[usp_Cache_RefreshPortfolio]
AS
BEGIN
	SET NOCOUNT ON

	------Variable Declaration
	DECLARE @IdUser INT
		,@IdWebsite INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@Configuration VARCHAR(MAX)

	-----------------------------------------------------------------------------------------
	BEGIN TRAN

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
			WHERE IdWebsite = a.IdWebsite
			)
	GROUP BY IdUser
		,IdWebsite
		,EntryType

	COMMIT TRAN

	-----------------------------------------------------------------------------------------
	--- GET WEBSITE USER's LAST LOGIN
	------------------------------------------------------------------------------------------
	SELECT *
	INTO #SIR_Website
	FROM OPENQUERY([172.20.20.20], 'SELECT IdWebsite FROM [REALESTATE_ADMIN].[dbo].[AccountWebsiteLink] a
	INNER JOIN [REALESTATE_ADMIN].[dbo].[AccountGroup] b
	ON a.IdAccountgroup = b.IdAccountgroup
	WHERE b.AdminGroupID=1')

	SELECT *
	INTO #CIRE_Website
	FROM OPENQUERY([172.20.20.20], 'SELECT IdWebsite FROM [REALESTATE_ADMIN].[dbo].[AccountWebsiteLink] a
	INNER JOIN [REALESTATE_ADMIN].[dbo].[AccountGroup] b
	ON a.IdAccountgroup = b.IdAccountgroup
	WHERE b.AdminGroupID=3')

	SELECT *
	INTO #Brokers_Website
	FROM OPENQUERY([172.20.20.20], 'SELECT IdWebsite FROM [REALESTATE_ADMIN].[dbo].[AccountWebsiteLink] a
	INNER JOIN [REALESTATE_ADMIN].[dbo].[AccountGroup] b
	ON a.IdAccountgroup = b.IdAccountgroup
	WHERE b.AdminGroupID=5')

	SELECT *
	INTO #WEB_USERS
	FROM (
		SELECT b.*
		FROM #SIR_Website a
		INNER JOIN (
			SELECT *
			FROM OPENQUERY([172.20.29.29], 'select * from RE_SIR_Reports.dbo.Website_Users')
			) b ON a.IdWebsite = b.IdWebsite
		
		UNION
		
		SELECT b.*
		FROM #CIRE_Website a
		INNER JOIN (
			SELECT *
			FROM OPENQUERY([172.20.29.29], 'select * from RE_CIRE_Reports.dbo.Website_Users')
			) b ON a.IdWebsite = b.IdWebsite
		
		UNION
		
		SELECT b.*
		FROM #Brokers_Website a
		INNER JOIN (
			SELECT *
			FROM OPENQUERY([172.20.29.29], 'select * from RE_Independent_Brokers_Reports.dbo.Website_Users')
			) b ON a.IdWebsite = b.IdWebsite
		) d

	----------------------------------------------------------------------------------------------------------------------
	BEGIN TRAN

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
		,DateLastLogin = ISNULL(C.LastLogin, DateCreated)
		,DateLastActive = ISNULL(C.LastActiveOn, DateCreated)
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
				WHERE IdWebsite = a.IdWebsite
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

	COMMIT TRAN

	----------------------------------------------------------------------------------------
	BEGIN TRAN

	TRUNCATE TABLE dbo.Cache_MyPortfolio_ListingImpression

	INSERT INTO dbo.Cache_MyPortfolio_ListingImpression (
		Iduser
		,Idlisting
		,ReportDate
		,DetailPageViewCount
		)
	SELECT A.*
	FROM (
		SELECT Iduser
			,Idlisting
			,ReportDate
			,DetailPageView_Count
		FROM [172.20.29.29].RE_SIR_Reports.dbo.Report_ListingLevel_Impressions_Daily_ByUser WITH (NOLOCK)
		WHERE DetailPageView_Count > 0
		
		UNION
		
		SELECT Iduser
			,Idlisting
			,ReportDate
			,DetailPageView_Count
		FROM [172.20.29.29].RE_CIRE_Reports.dbo.Report_ListingLevel_Impressions_Daily_ByUser WITH (NOLOCK)
		WHERE DetailPageView_Count > 0
		
		UNION
		
		SELECT Iduser
			,Idlisting
			,ReportDate
			,DetailPageView_Count
		FROM [172.20.29.29].RE_Independent_Brokers_Reports.dbo.Report_ListingLevel_Impressions_Daily_ByUser WITH (NOLOCK)
		WHERE DetailPageView_Count > 0
		
		UNION
		
		SELECT Iduser
			,Idlisting
			,ReportDate
			,DetailPageViewCount
		FROM Cache_MyPortfolio_ListingImpression_DE
		) A

	COMMIT TRAN

	-----------------------------------------------------------------------------------------
	-- Get Barker Realty Site and Lenihan SIR  Registered Portfolio Users for the Last Two Days
	SELECT DISTINCT a.IdUser
		,a.IdWebsite
		,a.DateCreated
		,COALESCE(d.idaccount,CWNA.IdAccount,c.IdAccount) AS Idaccount
		,b.IdAccountGroup
	INTO #RegisteredUsers
	FROM dbo.Cache_MyPortfolio a WITH (NOLOCK)
	INNER JOIN dbo.Cache_ParentAccounts b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
	INNER JOIN dbo.Configuration_Feature c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND (
			b.IdAccount = c.IdAccount
			OR c.IdAccount = 0
			)
	LEFT JOIN dbo.Cache_Agent d WITH (NOLOCK) ON a.IdWebsite = d.IdWebsite
		AND a.IdAgent = d.IdAgent
	LEFT JOIN Lead e WITH (NOLOCK) ON a.IdUser = e.IdUser
	LEFT JOIN Configuration_WebsiteNonAgentIdAccount CWNA ON b.IdWebsite = CWNA.IdWebsite
	WHERE ---a.IdWebsite in(333,223,452,483,493,537,558,279,470,567) AND 
		DATEDIFF(dd, a.DateCreated, GETDATE()) <= 1
		AND e.IdLead IS NULL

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

		SELECT @Configuration = Configuration
		FROM dbo.Configuration_Feature WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				idaccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
				OR idaccount = 0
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
END
GRANT EXEC
	ON [dbo].usp_Cache_RefreshPortfolio
	TO [crm]

