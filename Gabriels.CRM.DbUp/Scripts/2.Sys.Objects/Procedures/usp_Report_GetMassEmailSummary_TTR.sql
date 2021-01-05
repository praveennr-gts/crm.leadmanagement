SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetMassEmailSummary_TTR') IS NOT NULL
	DROP PROCEDURE usp_Report_GetMassEmailSummary_TTR
GO

CREATE PROCEDURE [dbo].[usp_Report_GetMassEmailSummary_TTR]
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	DECLARE @AuthenticationToken TABLE (AuthenticationToken VARCHAR(1000))

	INSERT INTO @AuthenticationToken
	SELECT AuthenticationToken
	FROM dbo.vw_AppUser_AppUserContexts AU
	INNER JOIN @IdAgent T ON AU.IdAgent = T.Value
	WHERE AU.IdAccountGroup = @IdAccountGroup		

	DECLARE @AuthenticationTokenFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @AuthenticationToken
			)
		SET @AuthenticationTokenFlag = 1

	DECLARE @MassEmail TABLE (
		Datecreated VARCHAR(50)
		,ClientName VARCHAR(300)
		,SentBy VARCHAR(300)
		,[Mass Email Campaign Name] VARCHAR(MAX)
		,TotalRecipients VARCHAR(100)
		,[Open] VARCHAR(100)
		,ValidationStatus INT
		,Click VARCHAR(100)
		,Bounce VARCHAR(100)
		,Unsubscribe VARCHAR(100)
		)

	SELECT IdCampaign = a.IdCampaign
		,ValidationStatus = a.ValidationStatus
		,Createdby = b.createdby
		,Idaccountgroup = ISNULL(CONVERT(VARCHAR, b.Idaccountgroup), '')
		,Datecreated = CONVERT(DATE, b.DateCreated)
		,CNT = COUNT(*)
		,MarketingDesigner = LTRIM(RTRIM(ISNULL(e.FirstName, '') + ' ' + ISNULL(e.LastName, '')))
	INTO #T
	FROM CampaignEmail a WITH (NOLOCK)
	INNER JOIN Campaign b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
		AND IdAccountGroup = 279
	INNER JOIN Queue_DripEmail c WITH (NOLOCK) ON b.IdCampaign = c.IdCampaign
	INNER JOIN vw_AppUser_AppUserContexts d WITH (NOLOCK) ON c.AuthenticationToken = d.AuthenticationToken
	LEFT JOIN Appuser e WITH (NOLOCK) ON c.IdAppuser = e.IdAppUser
	LEFT JOIN @AuthenticationToken AT ON c.AuthenticationToken = AT.AuthenticationToken
	WHERE b.IdCampaignType = 1000
		AND d.IdAccountGroup = 279
		AND dbo.udf_CRM_GetPrimaryAccount(d.IdAccountGroup, d.IdAccount) = @IdAccount
		AND b.Active = 'Y'
		AND CONVERT(DATE, b.DateCreated) >= CONVERT(DATE, @StartDate)
		AND CONVERT(DATE, b.DateCreated) <= CONVERT(DATE, @EndDate)
		AND (
			@AuthenticationTokenFlag = 0
			OR AT.AuthenticationToken IS NOT NULL
			)
		AND d.DefaultContext = 1
	GROUP BY a.IdCampaign
		,a.ValidationStatus
		,b.createdby
		,b.Idaccountgroup
		,CONVERT(DATE, b.Datecreated)
		,LTRIM(RTRIM(ISNULL(e.FirstName, '') + ' ' + ISNULL(e.LastName, '')))

	SELECT DISTINCT Sentby = CASE 
			WHEN A.Createdby LIKE '%admin%'
				THEN 'Admin'
			ELSE (b.firstname + ' ' + b.lastname)
			END
		,IdCampaign = a.IdCampaign
		,ValidationStatus = a.ValidationStatus
		,CNT = a.CNT
		,IdAccountGroup = b.IdAccountGroup
		,IdAccount = b.IdAccount
		,ISNULL(a.MarketingDesigner, '') AS MarketingDesigner
	INTO #U
	FROM #T a
	LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.CreatedBy = b.IdAgent
		AND a.IdAccountGroup = b.IdAccountGroup
	WHERE b.IdAccountGroup IS NOT NULL

	SELECT X.IdCampaign
		,X.Idwebsite
		,X.IdAccount
		,X.IdAccountGroup
		,Y.Websitename
		,x.ValidationStatus
		,X.MarketingDesigner
	INTO #V
	FROM (
		SELECT A.IdCampaign
			,B.Idwebsite
			,b.IdAccount
			,b.IdAccountGroup
			,A.ValidationStatus
			,A.MarketingDesigner
		FROM #U A
		INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON A.IdAccount = b.IdAccount
			AND A.IdAccountGroup = b.IdAccountGroup
		) X
	INNER JOIN dbo.vw_Admin_Website Y WITH (NOLOCK) ON X.Idwebsite = Y.Idwebsite

	--INSERT INTO @MassEmail (Datecreated,
	--                        ClientName,
	--                        SentBy, 
	--                        [Mass Email Campaign Name], 
	--                        TotalRecipients, 
	--                        [Open],
	--                        Click, 
	--                        Bounce, 
	--                        Unsubscribe)
	SELECT a.Datecreated AS [Date Created]
		,a.CampaignName AS [EBlast Name]
		,
		--a.Clientname,
		a.SentBy AS [Sent By]
		,
		---'<a href="http://stmservice.crm.gabriels.net/viewInBrowser?accesstoken='+b.PublicAccessToken+'" target="_blank" style="text-decoration:none;">'+a.CampaignName+'</a>',
		a.EmailSent AS [Email Sent]
		,a.EmailOpened AS [Email Opened]
		,CONVERT(VARCHAR(100), CONVERT(DECIMAL(20, 2), (((a.EmailOpened + a.EmailClicked) * 100) / (a.EmailSent + .00)))) + '%' AS [Opened Percentage]
		,a.EmailClicked AS [Email Clicked]
		,a.EmailBounced AS [Email Bounced]
		,a.EmailUnsubscribed AS [Email Unsubscribed]
		,a.MarketingDesigner AS [Marketing Designer]
	INTO #Percentage
	FROM (
		SELECT DISTINCT IdCampaign = a.IdCampaign
			,Clientname = i.Websitename
			,Datecreated = CONVERT(DATETIME, a.Datecreated)
			,CampaignName = a.NAME
			,SentBy = h.sentBy
			,EmailSent = ISNULL(c.CNT, 0) + ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0) + ISNULL(g.CNT, 0)
			,EmailOpened = ISNULL(d.CNT, 0)
			,EmailClicked = ISNULL(e.CNT, 0)
			,EmailBounced = ISNULL(c.CNT, 0)
			,EmailUnsubscribed = ISNULL(f.CNT, 0)
			,MarketingDesigner = i.MarketingDesigner
		FROM Campaign a WITH (NOLOCK)
		LEFT JOIN #T c ON a.IdCampaign = c.IdCampaign
			AND c.ValidationStatus = - 100
		LEFT JOIN #T d ON a.IdCampaign = d.IdCampaign
			AND d.ValidationStatus = 1
		LEFT JOIN #T e ON a.IdCampaign = e.IdCampaign
			AND e.ValidationStatus = 10
		LEFT JOIN #T f ON a.IdCampaign = f.IdCampaign
			AND f.ValidationStatus = - 1
		LEFT JOIN #T g ON a.IdCampaign = g.IdCampaign
			AND g.ValidationStatus = 0
		LEFT JOIN #U h ON a.IdCampaign = h.IdCampaign
		LEFT JOIN #v i ON a.IdCampaign = i.IdCampaign
		) a
	LEFT JOIN Campaign_MassEmail b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
	WHERE a.Clientname IS NOT NULL
	ORDER BY a.Datecreated

	SELECT CONVERT(VARCHAR(100), [Date Created]) AS [Date Created]
		,[EBlast Name]
		,[Sent By]
		,[Email Sent]
		,[Email Opened]
		,[Opened Percentage]
		,[Email Clicked]
		,[Email Bounced]
		,[Email Unsubscribed]
		,[Marketing Designer]
	FROM #Percentage
	
	UNION ALL
	
	SELECT 'Total' AS [Date Created]
		,'' [EBlast Name]
		,'' [Sent By]
		,sum([Email Sent]) [Email Sent]
		,sum([Email Opened]) [Email Opened]
		,CONVERT(VARCHAR(100), CONVERT(DECIMAL(20, 2), (((sum([Email Opened]) + sum([Email Clicked])) * 100) / (sum([Email Sent]) + .00)))) + '%' AS [Opened Percentage]
		,sum([Email Clicked]) [Email Clicked]
		,sum([Email Bounced]) [Email Bounced]
		,sum([Email Unsubscribed]) [Email Unsubscribed]
		,'' [Marketing Designer]
	FROM #Percentage
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetMassEmailSummary_TTR
	TO [crm]