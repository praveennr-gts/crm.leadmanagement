SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_GetMonthlyBillingComparisonReport] --434,435,'','2017-08-01','2017-10-01'
	@IdAccountgroup INT = 1
	,@IdAccount INT = 1
	,@IdAppUserContext INT = 1
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	SET @EndDate = DATEADD(DD, 1, @EndDate);

	WITH cteprev
	AS (
		SELECT *
		FROM [Cache_PawCount_ComparisionReport]
		WHERE reportdate = convert(VARCHAR(20), dateadd(mm, - 1, dateadd(dd, - DAY(GETDATE()) + 1, getdate())), 101)
			--Reportdate >=@StartDate
			--AND Reportdate < @EndDate
		)
		,ctecurrent
	AS (
		SELECT *
		FROM [Cache_PawCount_ComparisionReport]
		WHERE reportdate = convert(VARCHAR(20), dateadd(dd, - DAY(GETDATE()) + 1, getdate()), 101)
			AND IdContactStatus = 1000
			--Reportdate >=@StartDate
			--AND Reportdate < @EndDate
		)
	SELECT *
	INTO #TEMP
	FROM (
		SELECT DISTINCT COALESCE(A.[Customer Name], B.[Customer Name]) CustomerName
			,COALESCE(A.idwebsite, B.idwebsite) IdWebsite
			,ISNULL(B.[Agent count], 0) CurrAgentCount
			,ISNULL(A.[Agent count], 0) PrevAgentCount
			,CASE 
				WHEN B.[Agent count] - A.[Agent count] < 0
					THEN '<span style="color:red">' + '<strong>' + CAST((B.[Agent count] - A.[Agent count]) AS VARCHAR) + '</strong>' + '</span>'
				ELSE CASE 
						WHEN B.[Agent count] - A.[Agent count] > 0
							THEN '<span style="color:green">' + '<strong>' + CAST((B.[Agent count] - A.[Agent count]) AS VARCHAR) + '</strong>' + '</span>'
						ELSE '<span style="color:lightgrey">' + '<strong>' + REPLACE(CAST((B.[Agent count] - A.[Agent count]) AS VARCHAR), 0, '-') + '</strong>' + '</span>'
						END
				END Agent_Difference
			,ISNULL(B.[Paw count], 0) CurrPawCount
			,ISNULL(A.[Paw count], 0) PrevPawCount
			,CASE 
				WHEN B.[Paw count] - A.[Paw count] < 0
					THEN '<span style="color:red">' + '<strong>' + CAST((B.[Paw count] - A.[Paw count]) AS VARCHAR) + '</strong>' + '</span>'
				ELSE CASE 
						WHEN B.[Paw count] - A.[Paw count] > 0
							THEN '<span style="color:green">' + '<strong>' + CAST((B.[Paw count] - A.[Paw count]) AS VARCHAR) + '</strong>' + '</span>'
						ELSE '<span style="color:lightgrey">' + '<strong>' + REPLACE(CAST((B.[Paw count] - A.[Paw count]) AS VARCHAR), 0, '-') + '</strong>' + '</span>'
						END
				END PAW_Difference
		FROM cteprev A
		FULL OUTER JOIN ctecurrent B ON B.idwebsite = A.idwebsite
		) dd

	SELECT CustomerName
		,IdWebsite
		,CurrAgentCount
		,Agent_Difference
		,CurrPawCount
		,PAW_Difference
	FROM #temp
END
GO

GRANT EXEC
	ON [usp_Report_GetMonthlyBillingComparisonReport]
	TO CRM