SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetContactStatusCount] @IdAppUserContext INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAgent NVARCHAR(50) = NULL
		,@AccountHierarchy NVARCHAR(255)
		,@IdAppUser INT
		,@IdWebsite INT
		,@ClientIdWebsite INT
		,@IdAccount INT
		,@EnableLeadFunctionality BIT;

	SELECT @IdAccountGroup = AC.IdAccountGroup
		,@AccountHierarchy = AC.AccountHierarchy
		,@IdAgent = CA.IdAgent
		,@IdAppUser = AC.IdAppUser
		,@IdAccount = AC.IdAccount
	FROM AppUser_Contexts AC WITH (NOLOCK)
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = AC.IdAgent
		AND CA.IdAccountGroup = AC.IdAccountGroup
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	,@ClientIdWebsite = ClientIdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND AccountHierarchy = @AccountHierarchy

	SELECT @EnableLeadFunctionality = CASE 
			WHEN [dbo].[udf_CRM_GetConfigurationInfoKeyValue]([Configuration], 'enableLeadFunctionality') = 'False'
				THEN 0
			ELSE 1
			END
	FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @ClientIdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)

	DROP TABLE

	IF EXISTS #Result;
		DROP TABLE

	IF EXISTS #TEMP;
		DROP TABLE

	IF EXISTS #TEMP1;
		CREATE TABLE #Result (
			IdContactStatus INT
			,NAME VARCHAR(300)
			,CNT INT
			)

	CREATE TABLE #TEMP (
		IdContactStatus INT
		,[NAME] VARCHAR(200)
		,[KEY] VARCHAR(200)
		,NumOfContacts INT
		)

	INSERT INTO #TEMP
	EXEC usp_Configuration_GetContactStatus @IdAppUserContext

	CREATE TABLE #TEMP1 (
		IdContactStatus INT
		,CNT INT
		)

	IF @EnableLeadFunctionality = 0
	BEGIN
		INSERT INTO #TEMP1
		SELECT IdContactStatus
			,SUM(CNT)
		FROM (
			SELECT IdContactStatus
				,COUNT(*) AS CNT
			FROM dbo.Contact ct WITH (NOLOCK)
			WHERE (IdAgent = ISNULL(@IdAgent, IdAgent))
				AND ct.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND IdAccountGroup = @IdAccountGroup
				AND ct.IdContactStatus > 0
				AND ct.Active = 1
			GROUP BY IdContactStatus
			
			UNION ALL
			
			SELECT IdContactStatus
				,COUNT(*) AS CNT
			FROM dbo.Contact ct WITH (NOLOCK)
			INNER JOIN dbo.Contact_Users cu WITH (NOLOCK) ON ct.IdContact = cu.IdContact
				AND cu.SharedIdAppUser = @IdAppUser
			WHERE (IdAgent = ISNULL(@IdAgent, IdAgent))
				AND ct.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND IdAccountGroup = @IdAccountGroup
				AND ct.IdContactStatus > 0
				AND ct.Active = 1
			GROUP BY IdContactStatus
			) dt
		GROUP BY IdContactStatus;
	END
	ELSE
	BEGIN
		INSERT INTO #TEMP1
		SELECT IdContactStatus
			,SUM(CNT)
		FROM (
			SELECT IdContactStatus
				,COUNT(*) AS CNT
			FROM Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact ct WITH (NOLOCK) ON a.idContact = ct.IdContact
			WHERE (IdAgent = ISNULL(@IdAgent, IdAgent))
				AND ct.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND IdAccountGroup = @IdAccountGroup
				AND ct.IdContactStatus > 0
				AND ct.Active = 1
			GROUP BY IdContactStatus
			
			UNION ALL
			
			SELECT IdContactStatus
				,COUNT(*) AS CNT
			FROM Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact ct WITH (NOLOCK) ON a.idContact = ct.IdContact
			INNER JOIN dbo.Contact_Users cu WITH (NOLOCK) ON ct.IdContact = cu.IdContact
				AND cu.SharedIdAppUser = @IdAppUser
			WHERE (IdAgent = ISNULL(@IdAgent, IdAgent))
				AND ct.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND IdAccountGroup = @IdAccountGroup
				AND ct.IdContactStatus > 0
				AND ct.Active = 1
			GROUP BY IdContactStatus
			) dt
		GROUP BY IdContactStatus;
	END

	INSERT INTO #Result
	SELECT a.IdContactStatus
		,NAME
		,ISNULL(CNT, 0) AS CNT
	FROM #TEMP a
	LEFT JOIN #TEMP1 b ON a.IdContactStatus = b.IdContactStatus
	WHERE a.IdContactStatus > 0
		AND a.IdContactStatus < 1000
	ORDER BY a.IdContactStatus

	SELECT IdContactStatus
		,NAME
		,CNT
	FROM #Result
	ORDER BY IdContactStatus
		,NAME
END
GO
GRANT EXEC
	ON [dbo].usp_Report_GetContactStatusCount
	TO [crm]
	
