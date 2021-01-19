SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Report_GetXcelerateUserAccounts] @IdAccountGroup INT = 1
	,@IdAccount INT = 1
	,@IdAppUserContext INT = 1
	,@Startdate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	DECLARE @CurrMonth DATE
		,@PrevMonth DATE

	SELECT @CurrMonth = convert(VARCHAR(20), dateadd(dd, - DAY(@Startdate) + 1, @Startdate), 101)

	SELECT @PrevMonth = convert(VARCHAR(20), dateadd(mm, - 1, dateadd(dd, - DAY(@CurrMonth) + 1, @CurrMonth)), 101);

	WITH cteprev
	AS (
		SELECT *
		FROM [dbo].[XcelerateClient_UserAccount_SnapShot]
		WHERE DateOfMonth = convert(VARCHAR(20), @PrevMonth, 101)
		)
		,ctecurrent
	AS (
		SELECT *
		FROM [dbo].[XcelerateClient_UserAccount_SnapShot]
		WHERE DateOfMonth = convert(VARCHAR(20), @CurrMonth, 101)
		)
	SELECT *
	INTO #TEMP
	FROM (
		SELECT DISTINCT COALESCE(A.idwebsite, B.idwebsite) IdWebsite
			,COALESCE(A.[WebsiteName], B.[WebsiteName]) ClientName
			,ISNULL(B.[TotalUser], 0) TotalUser
			,ISNULL(B.[ActiveAdminAccount], 0) ActiveAdminCount
			,CASE 
				WHEN B.[ActiveAdminAccount] - A.[ActiveAdminAccount] < 0
					THEN '<span style="color:red">' + '<strong>' + CAST((B.[ActiveAdminAccount] - A.[ActiveAdminAccount]) AS VARCHAR) + '</strong>' + '</span>'
				ELSE CASE 
						WHEN B.[ActiveAdminAccount] - A.[ActiveAdminAccount] > 0
							THEN '<span style="color:green">' + '<strong>' + CAST((B.[ActiveAdminAccount] - A.[ActiveAdminAccount]) AS VARCHAR) + '</strong>' + '</span>'
						ELSE '<span style="color:lightgrey">' + '<strong>' + REPLACE(CAST((B.[ActiveAdminAccount] - A.[ActiveAdminAccount]) AS VARCHAR), 0, '-') + '</strong>' + '</span>'
						END
				END ActiveAdminDifference
			,ISNULL(B.[ActiveAgentAccount], 0) ActiveAgentCount
			,CASE 
				WHEN B.[ActiveAgentAccount] - A.[ActiveAgentAccount] < 0
					THEN '<span style="color:red">' + '<strong>' + CAST((B.[ActiveAgentAccount] - A.[ActiveAgentAccount]) AS VARCHAR) + '</strong>' + '</span>'
				ELSE CASE 
						WHEN B.[ActiveAgentAccount] - A.[ActiveAgentAccount] > 0
							THEN '<span style="color:green">' + '<strong>' + CAST((B.[ActiveAgentAccount] - A.[ActiveAgentAccount]) AS VARCHAR) + '</strong>' + '</span>'
						ELSE '<span style="color:lightgrey">' + '<strong>' + REPLACE(CAST((B.[ActiveAgentAccount] - A.[ActiveAgentAccount]) AS VARCHAR), 0, '-') + '</strong>' + '</span>'
						END
				END ActiveAgentDifference
			,
			--ISNULL(B.[InActiveAdminAccount],0) InActiveAdminCount,
			--CASE WHEN B.[InActiveAdminAccount] - A.[InActiveAdminAccount] < 0 THEN 
			--'<span style="color:red">' + '<strong>' + CAST((B.[InActiveAdminAccount]- A.[InActiveAdminAccount])  AS VARCHAR) +'</strong>' +'</span>'
			--ELSE 
			-- CASE WHEN B.[InActiveAdminAccount] - A.[InActiveAdminAccount] > 0 THEN 
			--'<span style="color:green">' + '<strong>' + CAST((B.[InActiveAdminAccount]- A.[InActiveAdminAccount])  AS VARCHAR) + '</strong>' +'</span>' 
			--ELSE  
			--'<span style="color:lightgrey">' + '<strong>' + REPLACE(CAST((B.[InActiveAdminAccount]- A.[InActiveAdminAccount])  AS VARCHAR),0,'-') +'</strong>' +'</span>' END END InActiveAdminDifference,
			--ISNULL(B.[InActiveAgentAccount],0) InActiveAgentCount,
			--CASE WHEN B.[InActiveAgentAccount] - A.[InActiveAgentAccount] < 0 THEN 
			--'<span style="color:red">' + '<strong>' + CAST((B.[InActiveAgentAccount]- A.[InActiveAgentAccount])  AS VARCHAR) +'</strong>' +'</span>'
			--ELSE 
			-- CASE WHEN B.[InActiveAgentAccount] - A.[InActiveAgentAccount] > 0 THEN 
			--'<span style="color:green">' + '<strong>' + CAST((B.[InActiveAgentAccount]- A.[InActiveAgentAccount])  AS VARCHAR) + '</strong>' +'</span>' 
			--ELSE  
			--'<span style="color:lightgrey">' + '<strong>' + REPLACE(CAST((B.[InActiveAgentAccount]- A.[InActiveAgentAccount])  AS VARCHAR),0,'-') +'</strong>' +'</span>' END END InActiveAgentDifference,
			ISNULL(B.[LaunchDate], A.[LaunchDate]) LaunchDate
		FROM cteprev A
		FULL OUTER JOIN ctecurrent B ON B.idwebsite = A.idwebsite
		) dd

	SELECT IdWebsite
		,--as IdWebsite,
		ClientName
		,TotalUser AS 'TotalUsers'
		,ActiveAdminCount AS 'No.Of Active AdminUsers'
		,ActiveAdminDifference AS 'AdminUsers Difference'
		,ActiveAgentCount AS 'No.Of Active AgentUsers'
		,ActiveAgentDifference AS 'AgentUsers Difference'
		,
		--InActiveAdminCount,
		--InActiveAdminDifference,
		--InActiveAgentCount,
		--InActiveAgentDifference,
		CONVERT(VARCHAR(10), LaunchDate, 101) AS 'Xcelerate Launch Date'
	FROM #temp
	WHERE TotalUser <> 0
	ORDER BY ClientName
END
GO

GRANT EXEC
	ON usp_Report_GetXcelerateUserAccounts
	TO CRM