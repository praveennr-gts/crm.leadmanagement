SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetLastestLeadCount') IS NOT NULL
	DROP PROCEDURE usp_Report_GetLastestLeadCount
GO

CREATE PROCEDURE [dbo].[usp_Report_GetLastestLeadCount] @IdAppUserContext INT 
	,@IdAgent NVARCHAR(50) = NULL
	,@TimeUnit INT = 0
	-- 0 for DAY, 1 for Week, 2 for Month	
	,@LeadSatusKey NVARCHAR(400) = NULL
AS
BEGIN
	DECLARE @NumDataPoint INT
		,@IdContactStatus INT = 0
		,@IdAccountGroup INT
		,@IdAccount INT
		,@AccountHierarchy NVARCHAR(400)

	SELECT @IdAccountGroup = IdAccountGroup FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext

	IF(ISNULL(@IdAgent,'')='')
	SELECT @AccountHierarchy = A.AccountHierarchy
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)
		,@IdAgent = CASE WHEN a.recordtype>2 THEN NULL ELSE a.IdRecord END
	FROM AppUser A WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	WHERE AC.IdAppUserContext = @IdAppUserContext 

	ELSE
	SELECT @AccountHierarchy = A.AccountHierarchy
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)
	FROM AppUser A WITH (NOLOCK)
	WHERE A.IdRecord = @IdAgent AND A.IdAccountGroup = @IdAccountGroup

	SET @NumDataPoint = 10;

	SELECT @IdContactStatus = IdContactStatus
	FROM Configuration_ContactStatus WITH(NOLOCK)
	WHERE [Key] = @LeadSatusKey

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
				WHERE IdAgent = ISNULL(@IdAgent, IdAgent)
					AND (
						ct.IdAccount = @IdAccount
						OR @IdAccount = 0
						OR ct.AccountHierarchy LIKE @AccountHierarchy +'%'
						)
					AND IdAccountGroup = @IdAccountGroup
					AND ((IdContactStatus=@IdContactStatus) OR (@IdContactStatus=0 AND IdContactStatus>@IdContactStatus))
					AND DateCreated > DATEADD(DAY, - @NumDataPoint, GETDATE())
					AND ct.Active=1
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

		SELECT @FirstDayOfWeek = DATEADD(WEEK, DATEDIFF(DAY, '20000107', GETDATE()) / 7, '20000107');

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
				SELECT CONVERT(VARCHAR, DATEADD(WEEK, DATEDIFF(DAY, '20000107', DateCreated) / 7, '20000107'), 101) AS DateUnit
				FROM dbo.Lead a WITH (NOLOCK)
				INNER JOIN dbo.Contact ct WITH (NOLOCK) ON a.idContact = ct.IdContact
				WHERE IdAgent = ISNULL(@IdAgent, IdAgent)
					AND (
						IdAccount = @IdAccount
						OR @IdAccount = 0
						OR ct.AccountHierarchy LIKE @AccountHierarchy +'%'
						)
					AND IdAccountGroup = @IdAccountGroup
					AND ((IdContactStatus=@IdContactStatus) OR (@IdContactStatus=0 AND IdContactStatus>@IdContactStatus))
					AND DateCreated > DATEADD(WEEK, - (@NumDataPoint - 1), @FirstDayOfWeek)
					AND ct.Active=1
				) a
			GROUP BY DateUnit
			) b ON a.RefDate = b.ReportDate
		ORDER BY YEAR(a.RefDate)
			,MONTH(a.RefDate)
			,DAY(a.RefDate) ASC
	END

	IF @TimeUnit = 2
	BEGIN
		DECLARE @FirstDayOfMonth DATETIME

		SELECT @FirstDayOfMonth = DATEADD(dd, - (DAY(GETDATE()) - 1), GETDATE());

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
				WHERE IdAgent = ISNULL(@IdAgent, IdAgent)
					AND (
						IdAccount = @IdAccount
						OR @IdAccount = 0
						OR ct.AccountHierarchy LIKE @AccountHierarchy +'%'
						)
					AND IdAccountGroup = @IdAccountGroup
					AND ((IdContactStatus=@IdContactStatus) OR (@IdContactStatus=0 AND IdContactStatus>@IdContactStatus))
					AND DateCreated > DATEADD(MONTH, - (@NumDataPoint - 1), @FirstDayOfMonth)
					AND ct.Active=1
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