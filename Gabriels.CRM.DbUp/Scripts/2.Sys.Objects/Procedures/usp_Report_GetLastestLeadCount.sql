SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetLastestLeadCount] @IdAppUserContext INT
	,@IdAgent NVARCHAR(50) = NULL
	,@TimeUnit INT = 0 -- 0 for DAY, 1 for Week, 2 for Month	
	,@IdContactStatus INT = 0
AS
BEGIN
	DECLARE @NumDataPoint INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@AccountHierarchy NVARCHAR(400)
		,@IdAppUser INT
		,@FirstDayOfMonth DATETIME

	SELECT @FirstDayOfMonth = DATEADD(dd, - (DAY(GETDATE()) - 1), GETDATE());

	SELECT @IdAccountGroup = IdAccountGroup
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF (ISNULL(@IdAgent, '') = '')
		SELECT @AccountHierarchy = AccountHierarchy
			,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
			,@IdAgent = CASE 
				WHEN RecordType > 2
					THEN NULL
				ELSE IdAgent
				END
			,@IdAppUser = IdAppUser
		FROM dbo.vw_AppUser_AppUserContexts
		WHERE IdAppUserContext = @IdAppUserContext
	ELSE
		SELECT @AccountHierarchy = A.AccountHierarchy
			,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)
			,@IdAppUser = A.IdAppUser
		FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
		WHERE A.IdAgent = @IdAgent
			AND A.IdAccountGroup = @IdAccountGroup

	SET @NumDataPoint = 10;

	IF @TimeUnit = 3
	BEGIN
		SET @TimeUnit = 0
		SET @NumDataPoint = 7
	END

	IF @TimeUnit = 4
	BEGIN
		SET @TimeUnit = 0
		SET @NumDataPoint = 14
	END

	IF @TimeUnit = 5
	BEGIN
		SET @TimeUnit = 1
		SET @NumDataPoint = 4
	END

	IF @TimeUnit = 6
	BEGIN
		SET @TimeUnit = 2
		SET @NumDataPoint = 4
	END

	IF @TimeUnit = 7
	BEGIN
		SET @TimeUnit = 2
		SET @NumDataPoint = 7
	END

	IF @TimeUnit = 8
	BEGIN
		SET @TimeUnit = 2
		SET @NumDataPoint = 13
	END

	IF @TimeUnit = 9
	BEGIN
		SET @TimeUnit = 1
		SET @NumDataPoint = (DAY(DATEDIFF(d, 0, GETDATE()) / 7 * 7) - 1) / 7 + 1
	END

	IF @TimeUnit = 10
	BEGIN
		SET @TimeUnit = 2
		SET @NumDataPoint = MONTH(GETDATE())
	END

	IF @TimeUnit = 11
	BEGIN
		SET @TimeUnit = 2
		SET @NumDataPoint = 12
		SET @FirstDayOfMonth = DATEADD(MS, - 2, DATEADD(YEAR, 0, DATEADD(YEAR, DATEDIFF(YEAR, 0, GETDATE()), 0))) - 30
	END

	IF @TimeUnit = 0
	BEGIN
		WITH MyCTE
		AS (
			SELECT DATEADD(DAY, - (@NumDataPoint - 1), GETDATE()) DateValue
			
			UNION ALL
			
			SELECT DateValue + 1
			FROM MyCTE
			WHERE DateValue < GETDATE()
			)
		SELECT CONVERT(VARCHAR, DateValue, 101) AS RefDate
		INTO #T
		FROM MyCTE
		OPTION (MAXRECURSION 0)

		SELECT a.RefDate AS ReportDate
			,ISNULL(b.ReportCount, 0) AS ReportCount
		FROM #T a
		LEFT JOIN (
			SELECT DateUnit AS [ReportDate]
				,COUNT(*) AS [ReportCount]
			FROM (
				SELECT CONVERT(VARCHAR, DateCreated, 101) AS DateUnit
				FROM dbo.Lead a WITH (NOLOCK)
				INNER JOIN dbo.Contact ct WITH (NOLOCK) ON a.idContact = ct.IdContact
				LEFT JOIN dbo.Contact_Users cu WITH (NOLOCK) ON ct.IdContact = cu.IdContact
					AND cu.SharedIdAppUser = @IdAppUser
				WHERE (
						IdAgent = ISNULL(@IdAgent, IdAgent)
						OR Cu.IdContact IS NOT NULL
						)
					AND (
						ct.IdAccount = @IdAccount
						OR @IdAccount = 0
						OR ct.AccountHierarchy LIKE @AccountHierarchy + '%'
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						(IdContactStatus = @IdContactStatus)
						OR (
							@IdContactStatus = 0
							AND IdContactStatus > @IdContactStatus
							)
						)
					AND DateCreated > DATEADD(DAY, - @NumDataPoint, GETDATE())
					AND ct.Active = 1
				) a
			GROUP BY DateUnit
			) b ON a.RefDate = b.ReportDate
		ORDER BY YEAR(a.RefDate)
			,MONTH(a.RefDate)
			,DAY(a.RefDate) ASC
	END

	IF @TimeUnit = 1
	BEGIN
		DECLARE @FirstDayOfWeek DATETIME

		SELECT @FirstDayOfWeek = DATEADD(WEEK, DATEDIFF(DAY, '20000103', GETDATE()) / 7, '20000103');

		WITH MyCTE
		AS (
			SELECT DATEADD(WEEK, - (@NumDataPoint - 1), @FirstDayOfWeek) AS DateValue
			
			UNION ALL
			
			SELECT DateValue + 7
			FROM MyCTE
			WHERE DateValue < @FirstDayOfWeek
			)
		SELECT CONVERT(VARCHAR, DateValue, 101) AS RefDate
		INTO #W
		FROM MyCTE
		OPTION (MAXRECURSION 0)

		SELECT a.RefDate AS ReportDate
			,ISNULL(b.ReportCount, 0) AS ReportCount
		FROM #W a
		LEFT JOIN (
			SELECT DateUnit AS [ReportDate]
				,COUNT(*) AS [ReportCount]
			FROM (
				SELECT CONVERT(VARCHAR, DATEADD(WEEK, DATEDIFF(DAY, '20000103', DateCreated) / 7, '20000103'), 101) AS DateUnit
				FROM dbo.Lead a WITH (NOLOCK)
				INNER JOIN dbo.Contact ct WITH (NOLOCK) ON a.idContact = ct.IdContact
				LEFT JOIN dbo.Contact_Users cu WITH (NOLOCK) ON ct.IdContact = cu.IdContact
					AND cu.SharedIdAppUser = @IdAppUser
				WHERE (
						IdAgent = ISNULL(@IdAgent, IdAgent)
						OR Cu.IdContact IS NOT NULL
						)
					AND (
						IdAccount = @IdAccount
						OR @IdAccount = 0
						OR ct.AccountHierarchy LIKE @AccountHierarchy + '%'
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						(IdContactStatus = @IdContactStatus)
						OR (
							@IdContactStatus = 0
							AND IdContactStatus > @IdContactStatus
							)
						)
					AND DateCreated > DATEADD(WEEK, - (@NumDataPoint - 1), @FirstDayOfWeek)
					AND ct.Active = 1
				) a
			GROUP BY DateUnit
			) b ON a.RefDate = b.ReportDate
		ORDER BY YEAR(a.RefDate)
			,MONTH(a.RefDate)
			,DAY(a.RefDate) ASC
	END

	IF @TimeUnit = 2
	BEGIN
		WITH MyCTE
		AS (
			SELECT DATEADD(MONTH, - (@NumDataPoint - 1), @FirstDayOfMonth) AS DateValue
			
			UNION ALL
			
			SELECT DATEADD(MONTH, 1, DateValue)
			FROM MyCTE
			WHERE DateValue < @FirstDayOfMonth
			)
		SELECT CONVERT(VARCHAR, DateValue, 101) AS RefDate
		INTO #M
		FROM MyCTE
		OPTION (MAXRECURSION 0)

		SELECT a.RefDate AS ReportDate
			,ISNULL(b.ReportCount, 0) AS ReportCount
		FROM #M a
		LEFT JOIN (
			SELECT DateUnit AS [ReportDate]
				,COUNT(*) AS [ReportCount]
			FROM (
				SELECT CONVERT(VARCHAR, DATEADD(dd, - (DAY(DateCreated) - 1), DateCreated), 101) AS DateUnit
				FROM dbo.Lead a WITH (NOLOCK)
				INNER JOIN dbo.Contact ct WITH (NOLOCK) ON a.idContact = ct.IdContact
				LEFT JOIN dbo.Contact_Users cu WITH (NOLOCK) ON ct.IdContact = cu.IdContact
					AND cu.SharedIdAppUser = @IdAppUser
				WHERE (
						IdAgent = ISNULL(@IdAgent, IdAgent)
						OR Cu.IdContact IS NOT NULL
						)
					AND (
						IdAccount = @IdAccount
						OR @IdAccount = 0
						OR ct.AccountHierarchy LIKE @AccountHierarchy + '%'
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						(IdContactStatus = @IdContactStatus)
						OR (
							@IdContactStatus = 0
							AND IdContactStatus > @IdContactStatus
							)
						)
					AND DateCreated > DATEADD(MONTH, - (@NumDataPoint - 1), @FirstDayOfMonth)
					AND ct.Active = 1
				) a
			GROUP BY DateUnit
			) b ON a.RefDate = b.ReportDate
		ORDER BY YEAR(a.RefDate)
			,MONTH(a.RefDate)
			,DAY(a.RefDate) ASC
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetLastestLeadCount
	TO [crm]