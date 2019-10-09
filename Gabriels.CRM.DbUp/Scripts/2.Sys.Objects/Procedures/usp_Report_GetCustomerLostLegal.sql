SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetCustomerLostLegal') IS NOT NULL
	DROP PROCEDURE usp_Report_GetCustomerLostLegal
GO

CREATE PROCEDURE [dbo].[usp_Report_GetCustomerLostLegal]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT,
	@StartDate DATETIME,
	@EndDate DATETIME
	---@IdAgent VARCHAR(50) = NULL	
AS
BEGIN

	---------------------------------------------------------------------------------------------------------------------------------
		-- GET THE OVERALL DATA BASED LEAD STATUS
	---------------------------------------------------------------------------------------------------------------------------------	
	
	CREATE TABLE #TEMP(IdLead INT, CustomerName VARCHAR(500), [Status] VARCHAR(500), Powering_Affinity INT, Powering_Xcelerate INT, IdContactStatus INT)
	
	DECLARE @IdWebsite_Status INT = 0 	

	SELECT @IdWebsite_Status = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
	
	IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite_Status
		)
	SET @IdWebsite_Status = 0
	
	INSERT INTO #TEMP(IdLead, CustomerName, [Status], Powering_Affinity, Powering_Xcelerate,IdContactStatus )
	SELECT DISTINCT B.IdLead, A.FirstName +' '+A.LastName, C.NAME, 
	Powering_Affinity, Powering_Xcelerate, C.IdContactStatus
	FROM CONTACT A	WITH(NOLOCK)
	INNER JOIN LEAD B WITH(NOLOCK)
	ON A.IdContact = B.IdContact
	INNER JOIN Configuration_ContactStatus C WITH(NOLOCK)
	ON A.IdContactStatus = C.IdContactStatus AND C.IdWebsite = @IdWebsite_Status
	LEFT JOIN LeadActivity D WITH(NOLOCK)
	ON B.IdLead = D.IdLead
	LEFT JOIN GTS_CustomerInfo E WITH(NOLOCK)
	ON B.IdLead = E.IdLead
	LEFT JOIN GTS_CustomerLaunch F WITH(NOLOCK)
	ON B.IdLead = F.IdLead
	Inner Join ContactTag ct
	ON a.IdContact=ct.IdContact
	WHERE A.IdAccountGroup = @IdAccountGroup
	AND A.IdAccount = @IdAccount
	AND F.DateCreated BETWEEN @StartDate AND @EndDate AND a.Active = 1 AND F.IdLaunchStatus in(1300,1400)
	AND A.IdContactStatus IN(1100,1300,1500,1600) 
	AND ct.TAG LIKE '%BROKER CUSTOMER%' AND ct.Active=1

	
	-------------------------------------------------------------------------------------------------------------------------------------
		-- GET THE NOTES BASED ON LEAD ACTIVITY
	-------------------------------------------------------------------------------------------------------------------------------------	
	
	CREATE TABLE #TEMP1(Idlead INT, IdleadActivity INT, [STATUS1] VARCHAR(500), Notes VARCHAR(MAX))
	
	INSERT INTO #TEMP1(Idlead, IdleadActivity, [STATUS1])
	SELECT DISTINCT a.IdLead, MAX(D.IdleadActivity), B.NAME
	FROM #TEMP A	WITH(NOLOCK)
	INNER JOIN Configuration_ContactStatus B WITH(NOLOCK)
	ON A.IdContactStatus = B.IdContactStatus AND B.IdWebsite = @IdWebsite_Status
	LEFT JOIN LeadActivity D WITH(NOLOCK)
	ON A.IdLead = D.IdLead
	WHERE ActivityType in (2910,2920)
	GROUP BY A.IdLead,  B.NAME
	ORDER BY IdLead
	
	UPDATE #temp1 SET Notes = B.Comments FROM #TEMP1 A INNER JOIN LeadActivity B ON A.IdleadActivity = B.IdLeadActivity 
	
	
	----------------------------------------------------------------------------------------------------------------------------------------
		-- GET THE FINAL RESULTS DATA
	----------------------------------------------------------------------------------------------------------------------------------------	
	CREATE TABLE #TEMP2 ( CustomerName VARCHAR(500), [Status] VARCHAR(500), [Notes] VARCHAR(MAX), PoweringAffinity INT, PoweringXcelerate INT)
	
	INSERT INTO #TEMP2
	SELECT CustomerName, A.[Status],  [Notes], ISNULL(Powering_Affinity,0), ISNULL(Powering_Xcelerate,0)
	FROM #TEMP A
	LEFT JOIN #TEMP1 B
	ON A.IdLead = B.Idlead
	
	
	SELECT CustomerName,Status,Notes,PoweringAffinity,PoweringXcelerate FROM #TEMP2

	
END	
GO

GRANT EXEC 
	ON [dbo].[usp_Report_GetCustomerLostLegal]
	TO [crm]