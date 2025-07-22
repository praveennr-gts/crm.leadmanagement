SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetPropertyWebsites] @IdWebsite INT
	,@LastRunTime DATETIME = NULL
AS
BEGIN
	---return;
	/*DECLARE @LogDate DATETIME

	SET @LogDate = GETDATE()

	INSERT INTO Expired_Listing_PropertyWebsite (
		IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,WebsiteURL
		,DedicatedDomain
		,Username
		,Password
		,ResponseLog
		,Datecreated
		,DateExpired
		,IdTemplate
		,IncludeBilling
		,InitialDedicatedDomain
		,RenewedDate
		,RedirectURL
		,DateAddedInitialDedicatedDomain
		,LogDate
		,IdWebsite
		,PrimaryColor
		)
	SELECT DISTINCT a.IdPropertyWebsite
		,a.IdListing
		,a.ProcessStatus
		,a.WebsiteURL
		,a.DedicatedDomain
		,a.Username
		,a.Password
		,a.ResponseLog
		,a.Datecreated
		,a.DateExpired
		,a.IdTemplate
		,a.IncludeBilling
		,a.InitialDedicatedDomain
		,a.RenewedDate
		,a.RedirectURL
		,a.DateAddedInitialDedicatedDomain
		,@LogDate
		,a.IdWebsite
		,a.PrimaryColor
	FROM Listing_PropertyWebsite a
	INNER JOIN Cache_ParentAccounts b ON a.IdWebsite = b.ClientIdWebSite
	LEFT JOIN Expired_Listing_PropertyWebsite c ON a.IdPropertyWebsite = c.IdPropertyWebsite
	WHERE a.IdWebsite = @IdWebsite
		AND a.ProcessStatus = 1
		AND CONVERT(VARCHAR(10), a.DateExpired, 121) = DATEADD(day, - 1, CAST(GETDATE() AS DATE))
		AND c.IdPropertyWebsite IS NULL*/

	--AND NOT EXISTS (
	--	SELECT 
	--	FROM Expired_Listing_PropertyWebsite
	--	WHERE IdPropertyWebsite = a.IdPropertyWebsite
	--	)
	SELECT *
	INTO #Active_Inactive_PropertyWebsites
	FROM (
		SELECT DISTINCT a.WebsiteUrl
			,IdListing
			,ISNULL(DedicatedDomain, '') AS DedicatedDomain
			,a.DateCreated
			,NULLIF(RedirectURL, '') AS RedirectURL
			,ISNULL(IdTemplate, '') AS IdTemplate
			,0 AS IsDeleted
			,AC.IdAppUserContext
			,a.IdPropertyWebsite
			,a.IdWebsite
			,ISNULL(a.PrimaryColor, '') AS PrimaryColor
			,c.DateCreated AS RequestDate 
		FROM Listing_PropertyWebsite a
		INNER JOIN Cache_ParentAccounts b ON a.IdWebsite = b.ClientIdWebSite
		INNER JOIN (
			SELECT IdPropertyWebsite
				,IdAppUser
				,DateCreated
				,ROW_NUMBER() OVER (
					PARTITION BY IdPropertyWebsite ORDER BY IdRequest DESC
					) AS RowNo
			FROM PropertyWebsiteRequest WITH (NOLOCK)
			) C ON A.IdPropertyWebsite = C.IdPropertyWebsite
			AND RowNo = 1
		INNER JOIN vw_AppUser_AppUserContexts AC ON AC.IdAppUser = C.IdAppUser
			AND AC.DefaultContext = 1
		LEFT JOIN PropertyWebsiteEdits PWE ON A.IdPropertyWebsite = PWE.IdPropertyWebsite
		WHERE (b.IdWebsite = @IdWebsite OR(@IdWebsite=5000 AND b.IdWebsite>=5000))
			AND ProcessStatus = 1
			AND DateExpired > Getdate()
			AND (
				@LastRunTime IS NULL
				OR RenewedDate > cast(@LastRunTime AS DATETIME)
				OR a.DateCreated > cast(@LastRunTime AS DATETIME)
				OR C.DateCreated > cast(@LastRunTime AS DATETIME)
				OR PWE.DateCreated > cast(@LastRunTime AS DATETIME)
				OR PWE.DateModified > cast(@LastRunTime AS DATETIME)
				)
		/*
		UNION
		
		SELECT DISTINCT a.WebsiteUrl
			,IdListing
			,ISNULL(DedicatedDomain, '') AS DedicatedDomain
			,a.DateCreated
			,NULLIF(RedirectURL, '') AS RedirectURL
			,ISNULL(IdTemplate, '') AS IdTemplate
			,1 AS IsDeleted
			,AC.IdAppUserContext
			,a.IdPropertyWebsite
			,a.IdWebsite
			,ISNULL(a.PrimaryColor, '') AS PrimaryColor
		FROM Expired_Listing_PropertyWebsite a
		INNER JOIN (
			SELECT IdPropertyWebsite
				,IdAppUser
				,ROW_NUMBER() OVER (
					PARTITION BY IdPropertyWebsite ORDER BY IdRequest DESC
					) AS RowNo
			FROM PropertyWebsiteRequest WITH (NOLOCK)
			) B ON A.IdPropertyWebsite = B.IdPropertyWebsite
			AND RowNo = 1
		INNER JOIN vw_AppUser_AppUserContexts AC ON AC.IdAppUser = B.IdAppUser
			AND AC.DefaultContext = 1
		WHERE CONVERT(VARCHAR(10), LogDate, 121) = CONVERT(VARCHAR(10), @LogDate, 121)*/
		
		--UNION
		
		--SELECT DISTINCT a.WebsiteUrl
		--	,IdListing
		--	,ISNULL(DedicatedDomain, '') AS DedicatedDomain
		--	,a.DateCreated
		--	,NULLIF(RedirectURL, '') AS RedirectURL
		--	,ISNULL(IdTemplate, '') AS IdTemplate
		--	,1 AS IsDeleted
		--	,'' AS IdAppUserContext
		--	,a.IdPropertyWebsite
		--	,'' AS IdWebsite
		--	,ISNULL(a.PrimaryColor, '') AS PrimaryColor
		--FROM Archive_Listing_PropertyWebsite a
		--WHERE a.DateDeleted > cast(@LastRunTime AS DATETIME)
		) dd

	SELECT a.*
		,b.PropertyDetails
		,b.HomeScreenVideo AS HomeScreenVideo
		,b.PropertyDetails_Override AS PropertyDetails_Override
	FROM #Active_Inactive_PropertyWebsites a
	LEFT JOIN PropertyWebsiteEdits b ON a.IdPropertyWebsite = b.IdPropertyWebsite
	ORDER BY a.RequestDate
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsites
	TO [crm]