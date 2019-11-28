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

	IF @IdWebsite = 258
	BEGIN
		IF ISNULL(@IdAgent, '') <> ''
		BEGIN
			DECLARE @TotalAssigned INT
			DECLARE @TotalSaleAssigned INT
			DECLARE @TotalRentalAssigned INT

			SELECT @TotalAssigned = COUNT(DISTINCT IdContact)
			FROM dbo.Contact WITH (NOLOCK)
			WHERE IdAgent = @IdAgent
				AND AccountHierarchy LIKE @AccountHierarchy + '%'
				AND IdAccountGroup = @IdAccountGroup
				AND Active = 1

			SELECT @TotalSaleAssigned = COUNT(DISTINCT b.IdContact)
			FROM dbo.Contact b WITH (NOLOCK)
			INNER JOIN dbo.ContactTag ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
			INNER JOIN dbo.Configuration_Tags cts WITH (NOLOCK) ON cts.IdTag = ct.IdTag
			WHERE IdAgent = @IdAgent
				AND b.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND b.IdAccountGroup = @IdAccountGroup
				AND cts.NAME = 'Sales'
				AND b.Active = 1
				AND ct.Active = 1

			SELECT @TotalRentalAssigned = COUNT(DISTINCT b.IdContact)
			FROM dbo.Contact b WITH (NOLOCK)
			INNER JOIN dbo.ContactTag ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
			INNER JOIN dbo.Configuration_Tags cts WITH (NOLOCK) ON cts.IdTag = ct.IdTag
			WHERE IdAgent = @IdAgent
				AND b.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND b.IdAccountGroup = @IdAccountGroup
				AND cts.NAME = 'Rentals'
				AND b.Active = 1
				AND ct.Active = 1

			INSERT INTO #Result (
				IdContactStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdContactStatus - int
				'Assigned'
				,@TotalAssigned
				)

			INSERT INTO #Result (
				IdContactStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdContactStatus - int
				'Assigned_Sales'
				,@TotalSaleAssigned
				)

			INSERT INTO #Result (
				IdContactStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdContactStatus - int
				'Assigned_Rentals'
				,@TotalRentalAssigned
				)
		END
		ELSE
		BEGIN
			---TRUNCATE TABLE #Result
			DECLARE @TotalUnassigned INT
			DECLARE @TotalSaleUnassigned INT
			DECLARE @TotalRentalUnassigned INT

			SELECT @TotalUnassigned = COUNT(DISTINCT IdContact)
			FROM dbo.Contact b WITH (NOLOCK)
			WHERE isnull(IdAgent, '') = ''
				AND b.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND IdAccountGroup = @IdAccountGroup
				AND Active = 1

			SELECT @TotalSaleUnassigned = COUNT(DISTINCT b.IdContact)
			FROM dbo.Contact b WITH (NOLOCK)
			INNER JOIN dbo.ContactTag ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
			INNER JOIN dbo.Configuration_Tags cts WITH (NOLOCK) ON cts.IdTag = ct.IdTag
			WHERE isnull(IdAgent, '') = ''
				AND b.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND b.IdAccountGroup = @IdAccountGroup
				AND cts.NAME = 'Sales'
				AND b.Active = 1
				AND ct.Active = 1

			SELECT @TotalRentalUnassigned = COUNT(DISTINCT b.IdContact)
			FROM dbo.Contact b WITH (NOLOCK)
			INNER JOIN dbo.ContactTag ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
			INNER JOIN dbo.Configuration_Tags cts WITH (NOLOCK) ON cts.IdTag = ct.IdTag
			WHERE isnull(IdAgent, '') = ''
				AND b.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND b.IdAccountGroup = @IdAccountGroup
				AND cts.NAME = 'Rentals'
				AND b.Active = 1
				AND ct.Active = 1

			INSERT INTO #Result (
				IdContactStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdContactStatus - int
				'Unassigned'
				,@TotalUnassigned
				)

			INSERT INTO #Result (
				IdContactStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdContactStatus - int
				'Unassigned_Sales'
				,@TotalSaleUnassigned
				)

			INSERT INTO #Result (
				IdContactStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdContactStatus - int
				'Unassigned_Rentals'
				,@TotalRentalUnassigned
				)
		END
	END
	ELSE
	BEGIN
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
		WHERE IdAgent = ISNULL(@IdAgent, IdAgent)
			AND ct.AccountHierarchy LIKE @AccountHierarchy + '%'
			AND IdAccountGroup = @IdAccountGroup
			AND ct.IdContactStatus > 0
			AND ct.Active = 1
			AND 1 = CASE 
				WHEN ct.IdAccountGroup = 10
					AND ct.IdAccount = 874
					AND ISNULL(@IdAgent, '') = ''
					AND ISNULL(a.LeadFlag, '') <> 'Company Lead'
					THEN 0
				ELSE 1
				END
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
	END

	IF @IdWebsite = 452
		SELECT IdContactStatus
			,NAME
			,CNT
		FROM #Result
		ORDER BY CASE IdContactStatus
				WHEN 30
					THEN 40
				WHEN 40
					THEN 30
				ELSE IdContactStatus
				END
			,NAME
	ELSE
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