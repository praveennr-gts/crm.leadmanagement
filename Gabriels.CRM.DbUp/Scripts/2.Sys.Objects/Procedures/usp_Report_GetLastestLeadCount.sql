SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetLastestLeadCount') IS NOT NULL
	DROP PROCEDURE usp_Report_GetLastestLeadCount
GO

CREATE PROCEDURE [dbo].[usp_Report_GetLastestLeadCount] @IdAccount INT = NULL
	,@IdAgent NVARCHAR(50) = NULL
	,@TimeUnit INT = 0
	,-- 0 for DAY, 1 for Week, 2 for Month
	@IdAccountGroup INT
	,@LeadSatusKey NVARCHAR(400) = NULL
AS
BEGIN
	DECLARE @NumDataPoint INT
		,@IdLeadStatus INT = 0

	SET @NumDataPoint = 10;

	SELECT @IdLeadStatus = IdLeadStatus
	FROM Configuration_LeadStatus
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
						IdAccount = @IdAccount
						OR @IdAccount = 0
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						(
							IdLeadStatus > CASE 
								WHEN @IdLeadstatus = 0
									THEN @IdLeadstatus
								END
							)
						OR (
							IdLeadStatus = CASE 
								WHEN @IdLeadstatus <> 0
									THEN @IdLeadstatus
								END
							)
						)
					AND DateCreated > DATEADD(DAY, - @NumDataPoint, GETDATE())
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
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						(
							IdLeadStatus > CASE 
								WHEN @IdLeadstatus = 0
									THEN @IdLeadstatus
								END
							)
						OR (
							IdLeadStatus = CASE 
								WHEN @IdLeadstatus <> 0
									THEN @IdLeadstatus
								END
							)
						)
					AND DateCreated > DATEADD(WEEK, - (@NumDataPoint - 1), @FirstDayOfWeek)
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
						)
					AND IdAccountGroup = @IdAccountGroup
					AND (
						(
							IdLeadStatus > CASE 
								WHEN @IdLeadstatus = 0
									THEN @IdLeadstatus
								END
							)
						OR (
							IdLeadStatus = CASE 
								WHEN @IdLeadstatus <> 0
									THEN @IdLeadstatus
								END
							)
						)
					AND DateCreated > DATEADD(MONTH, - (@NumDataPoint - 1), @FirstDayOfMonth)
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