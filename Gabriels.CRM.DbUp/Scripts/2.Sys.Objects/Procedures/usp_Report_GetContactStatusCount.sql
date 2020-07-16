SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetContactStatusCount') IS NOT NULL
	DROP PROCEDURE usp_Report_GetContactStatusCount
GO

CREATE PROCEDURE [dbo].[usp_Report_GetContactStatusCount] @IdAppUserContext INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAgent NVARCHAR(50) = NULL
		,@AccountHierarchy NVARCHAR(255)
		,@IdAppUser INT
		,@IdWebsite INT

	SELECT @IdAccountGroup = AC.IdAccountGroup
		,@AccountHierarchy = A.AccountHierarchy
		,@IdAgent = CA.IdAgent
		,@IdAppUser = AC.IdAppUser
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser A WITH (NOLOCK) ON AC.IdAppUser = A.IdAppUser
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = AC.IdAgent
		AND CA.IdAccountGroup = AC.IdAccountGroup
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND AccountHierarchy = @AccountHierarchy

	CREATE TABLE #Result (
		IdContactStatus INT
		,NAME VARCHAR(300)
		,CNT INT
		)

		CREATE TABLE #TEMP (
			IdContactStatus INT
			,[NAME] VARCHAR(200)
			,[KEY] VARCHAR(200)
			)

		INSERT INTO #TEMP
		EXEC usp_Configuration_GetContactStatus @IdAppUser

		CREATE TABLE #TEMP1 (
			IdContactStatus INT
			,CNT INT
			)

		INSERT INTO #TEMP1
		SELECT IdContactStatus
			,COUNT(*) AS CNT
		FROM Lead a WITH (NOLOCK)
		INNER JOIN dbo.Contact ct WITH (NOLOCK) ON a.idContact = ct.IdContact
		LEFT JOIN dbo.Contact_Users cu WITH (NOLOCK) ON ct.IdContact = cu.IdContact AND cu.SharedIdAppUser = @IdAppUser
		WHERE ( IdAgent = ISNULL(@IdAgent, IdAgent) OR cu.IdContact IS NOT NULL)
			AND ct.AccountHierarchy LIKE @AccountHierarchy + '%'
			AND IdAccountGroup = @IdAccountGroup
			AND ct.IdContactStatus > 0
			AND ct.Active = 1
		GROUP BY IdContactStatus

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