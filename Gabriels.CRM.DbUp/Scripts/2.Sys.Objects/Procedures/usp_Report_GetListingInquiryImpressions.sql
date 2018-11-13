
/****** Object:  StoredProcedure [dbo].[usp_Report_GetListingInquiryImpressions]    Script Date: 11/01/2018 05:22:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetListingInquiryImpressions') IS NOT NULL
    DROP PROCEDURE usp_Report_GetListingInquiryImpressions
GO

CREATE PROCEDURE [dbo].[usp_Report_GetListingInquiryImpressions] -- 10,913,'913-tcb3qd',4
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdListing VARCHAR(110)
	,@ReportMode INT = 1
	,@IncludeArchive INT = 0
AS
BEGIN
	/*
		@ReportMode:
			1 (Yearly)
			2 (Monthly)
			3 (Weekly)
		Yearly reports return impressions from the beginning. Monthly and Weekly only returns the last few months/weeks,
		due to the way that impressions are stored on the admin reporting databases.
	*/
	DECLARE @IdWebsite INT

	--------------------------------------------------------------------
	-- Temp Tables
	--------------------------------------------------------------------
	CREATE TABLE #ListingsByIdWebsite (
		IdWebsite INT
		,WebsiteName VARCHAR(300)
		,WebsiteURL VARCHAR(300)
		,IdListing_Web VARCHAR(110)
		)

	CREATE TABLE #ListingImpressions (
		IdWebsite INT
		,WebsiteName VARCHAR(300)
		,WebsiteURL VARCHAR(300)
		,ReportDate DATE
		,ResultPageViews INT
		,DetailsPageViews INT
		,ClickThroughs INT
		)

	--IF EXISTS(SELECT 1 FROM Log_PropertyWebsiteImpression where
	--substring(idlisting,(charindex('-l-',idlisting)+3),(LEN(idlisting)- CHARINDEX('-l-',idlisting)))=@IdListing)
	--BEGIN
	--IF @ReportMode=2
	--BEGIN
	--CREATE TABLE #ListingImpressions1
	--(
	--	IdWebsite INT,
	--	WebsiteName VARCHAR(300),
	--	WebsiteURL VARCHAR(300),
	--	ReportDate DATE,
	--	ResultPageViews INT,
	--	DetailsPageViews INT,
	--	ClickThroughs INT
	--)
	--INSERT INTO #ListingImpressions
	--		(
	--			IdWebsite, WebsiteName, WebsiteURL, ReportDate, ResultPageViews, DetailsPageViews, ClickThroughs
	--		)
	--		SELECT
	--			IdWebsite			= left(idlisting,charindex('-l-',idlisting)-1),
	--			WebsiteName			= 'Property Website',
	--			WebsiteUrl,
	--			ReportDate			= cast(DATEADD(month, DATEDIFF(month, 0, datecreated), 0) as date),
	--			ResultPageViews		= 0,
	--			DetailsPageViews	= count(*),
	--			ClickThroughs		= 0
	--		FROM Log_PropertyWebsiteImpression
	--		WHERE substring(idlisting,(charindex('-l-',idlisting)+3),(LEN(idlisting)- CHARINDEX('-l-',idlisting)))=@IdListing
	--			group by IdListing,DATEADD(month, DATEDIFF(month, 0, datecreated), 0),WebsiteUrl
	--END
	--END
	--------------------------------------------------------------------
	-- Get All Possible IdListing Variations
	--------------------------------------------------------------------
	INSERT INTO #ListingsByIdWebsite (
		IdWebsite
		,WebsiteName
		,WebsiteURL
		,IdListing_Web
		)
	SELECT IdWebsite = a.IdWebsite
		,WebsiteName = ISNULL(b.WebsiteName, '')
		,WebsiteURL = ISNULL(c.WebsiteUrl, '')
		,IdListing_Web = LOWER(CONVERT(VARCHAR, b.IdWebsite) + '-l-' + @IdListing)
	FROM dbo.Cache_Internal_AccountWebsiteLink a WITH (NOLOCK)
	INNER JOIN dbo.vw_Admin_Website b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
	LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId c WITH (NOLOCK) ON b.IdWebsite = c.IdWebsite
		AND c.IsDefault = 1
	WHERE (
			a.IdAccountGroup = @IdAccountGroup
			OR (
				@IdAccountGroup = 279
				AND a.IdWebsite = 180
				)
			)
		AND (
			a.IdAccount = @IdAccount
			OR (
				@IdAccountGroup = 10
				AND @IdAccount = 11
				)
			)

	-- allow listing impressino data for SIR Corp
	/*
	Manual insertion of idwebsites for client BHHSNJ (Relator.com, Trulia, Zillow, StreetEasy)
	900001 Realtor.com
	900002 Trulia
	900003 Zillow
	900004 StreetEasy
	*/
	INSERT INTO #ListingsByIdWebsite (
		IdWebsite
		,WebsiteName
		,WebsiteURL
		,IdListing_Web
		)
	SELECT '900001' Idwebsite
		,'Realtor.com' Websitename
		,'' WebsiteURL
		,'900001-l-' + @IdListing
	
	UNION
	
	SELECT '900002' Idwebsite
		,'Trulia' Websitename
		,'' WebsiteURL
		,'900002-l-' + @IdListing
	
	UNION
	
	SELECT '900003' Idwebsite
		,'Zillow' Websitename
		,'' WebsiteURL
		,'900003-l-' + @IdListing
	
	UNION
	
	SELECT '900004' Idwebsite
		,'StreetEasy' Websitename
		,'' WebsiteURL
		,'900004-l-' + @IdListing
	
	UNION
	
	SELECT '900005' Idwebsite
		,'NYTimes' Websitename
		,'' WebsiteURL
		,'900005-l-' + @IdListing
	
	UNION
	
	SELECT '900006' Idwebsite
		,'Samaki' Websitename
		,'' WebsiteURL
		,'900006-l-' + @IdListing

	--------------------------------------------------------------------
	-- Get Listing Impressions (Yearly)
	--------------------------------------------------------------------
	IF @ReportMode = 1
	BEGIN
		INSERT INTO #ListingImpressions (
			IdWebsite
			,WebsiteName
			,WebsiteURL
			,ReportDate
			,ResultPageViews
			,DetailsPageViews
			,ClickThroughs
			)
		SELECT IdWebsite = a.IdWebsite
			,WebsiteName = b.WebsiteName
			,WebsiteURL = b.WebsiteURL
			,ReportDate = a.ReportDate
			,ResultPageViews = a.ResultPageView_Count
			,DetailsPageViews = a.DetailPageView_Count
			,ClickThroughs = a.ClickThroughListingDetail_Count
		FROM vw_Report_ListingImpressions_Yearly a WITH (NOLOCK)
		INNER JOIN #ListingsByIdWebsite b ON a.IdWebsite = b.IdWebsite
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = @IdAccount
				OR (
					@IdAccountGroup = 10
					AND @IdAccount = 11
					)
				)
			AND a.IdListing = @IdListing
	END

	--------------------------------------------------------------------
	-- Get Listing Impressions (Monthly)
	--------------------------------------------------------------------
	IF @ReportMode = 2
	BEGIN
		INSERT INTO #ListingImpressions (
			IdWebsite
			,WebsiteName
			,WebsiteURL
			,ReportDate
			,ResultPageViews
			,DetailsPageViews
			,ClickThroughs
			)
		SELECT IdWebsite = a.IdWebsite
			,WebsiteName = b.WebsiteName
			,WebsiteURL = b.WebsiteURL
			,ReportDate = a.ReportDate
			,ResultPageViews = a.ResultPageView_Count
			,DetailsPageViews = a.DetailPageView_Count
			,ClickThroughs = a.ClickThroughListingDetail_Count
		FROM vw_Report_ListingImpressions_Monthly a WITH (NOLOCK)
		INNER JOIN #ListingsByIdWebsite b ON a.IdWebsite = b.IdWebsite
		WHERE (
				a.IdAccountGroup = @IdAccountGroup
				OR (
					a.IdWebsite = 180
					AND @IdAccountGroup = 279
					)
				OR (
					a.IdWebsite LIKE '900%'
					AND @IdAccountGroup = 279
					AND a.IdAccountGroup <> 10
					)
				)
			AND (
				a.IdAccount = @IdAccount
				OR (
					@IdAccountGroup = 10
					AND @IdAccount = 11
					)
				)
			AND a.IdListing = @IdListing
		
		UNION
		
		SELECT IdWebsite = left(idlisting, charindex('-l-', idlisting) - 1)
			,WebsiteName = 'Property Website'
			,WebsiteUrl
			,ReportDate = cast(DATEADD(month, DATEDIFF(month, 0, datecreated), 0) AS DATE)
			,ResultPageViews = 0
			,DetailsPageViews = count(*)
			,ClickThroughs = 0
		FROM Log_PropertyWebsiteImpression WITH (NOLOCK)
		WHERE substring(idlisting, (charindex('-l-', idlisting) + 3), (LEN(idlisting) - CHARINDEX('-l-', idlisting))) = @IdListing
		GROUP BY IdListing
			,DATEADD(month, DATEDIFF(month, 0, datecreated), 0)
			,WebsiteUrl
	END

	--------------------------------------------------------------------
	-- Get Listing Impressions (Weekly)
	--------------------------------------------------------------------
	IF @ReportMode = 3
	BEGIN
		DECLARE @LastAvailableDate DATETIME
			,@CurrWeekStartDate DATETIME

		SET @LastAvailableDate = (
				SELECT MAX(ReportDate)
				FROM vw_Report_ListingImpressions_Weekly
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
					AND IdListing = @IdListing
				)
		SET @CurrWeekStartDate = DATEADD(DAY, 1 - DATEPART(WEEKDAY, getdate()), CAST(getdate() AS DATE))

		INSERT INTO #ListingImpressions (
			IdWebsite
			,WebsiteName
			,WebsiteURL
			,ReportDate
			,ResultPageViews
			,DetailsPageViews
			,ClickThroughs
			)
		SELECT IdWebsite = a.IdWebsite
			,WebsiteName = b.WebsiteName
			,WebsiteURL = b.WebsiteURL
			,ReportDate = a.ReportDate
			,ResultPageViews = a.ResultPageView_Count
			,DetailsPageViews = a.DetailPageView_Count
			,ClickThroughs = a.ClickThroughListingDetail_Count
		FROM vw_Report_ListingImpressions_Weekly a
		INNER JOIN #ListingsByIdWebsite b ON a.IdWebsite = b.IdWebsite
		WHERE (
				a.IdAccountGroup = @IdAccountGroup
				OR (
					a.IdWebsite = 180
					AND @IdAccountGroup = 279
					)
				OR (
					a.IdWebsite LIKE '900%'
					AND @IdAccountGroup = 279
					AND a.IdAccountGroup <> 10
					)
				)
			AND (
				a.IdAccount = @IdAccount
				OR (
					@IdAccountGroup = 10
					AND @IdAccount = 11
					)
				)
			AND a.IdListing = @IdListing
			AND a.ReportDate >= CASE 
				WHEN (@IncludeArchive = 0)
					THEN DATEADD(Week, - 6, @LastAvailableDate)
				ELSE a.ReportDate
				END
			-- Max weekly report of 6 weeks
			AND DATEADD(DAY, 1 - DATEPART(WEEKDAY, a.ReportDate), CAST(a.ReportDate AS DATE)) <> @CurrWeekStartDate
		--To ignore current week
		
		UNION
		
		SELECT IdWebsite = left(idlisting, charindex('-l-', idlisting) - 1)
			,WebsiteName = 'Property Website'
			,WebsiteUrl
			,ReportDate = DATEADD(DAY, 1 - DATEPART(WEEKDAY, datecreated), CAST(datecreated AS DATE))
			,ResultPageViews = 0
			,DetailsPageViews = count(*)
			,ClickThroughs = 0
		FROM Log_PropertyWebsiteImpression
		WHERE substring(idlisting, (charindex('-l-', idlisting) + 3), (LEN(idlisting) - CHARINDEX('-l-', idlisting))) = @IdListing
		GROUP BY IdListing
			,DATEADD(DAY, 1 - DATEPART(WEEKDAY, datecreated), CAST(datecreated AS DATE))
			,WebsiteUrl
	END

	--------------------------------------------------------------------
	-- Get Listing Impressions (Daily)
	--------------------------------------------------------------------
	IF @ReportMode = 4
	BEGIN
		INSERT INTO #ListingImpressions (
			IdWebsite
			,WebsiteName
			,WebsiteURL
			,ReportDate
			,ResultPageViews
			,DetailsPageViews
			,ClickThroughs
			)
		SELECT IdWebsite = a.IdWebsite
			,WebsiteName = b.WebsiteName
			,WebsiteURL = b.WebsiteURL
			,ReportDate = a.ReportDate
			,ResultPageViews = a.ResultPageView_Count
			,DetailsPageViews = a.DetailPageView_Count
			,ClickThroughs = a.ClickThroughListingDetail_Count
		FROM vw_Report_ListingImpressions_daily a
		INNER JOIN #ListingsByIdWebsite b ON a.IdWebsite = b.IdWebsite
		WHERE (
				a.IdAccountGroup = @IdAccountGroup
				OR (
					a.IdWebsite = 180
					AND @IdAccountGroup = 279
					)
				OR (
					a.IdWebsite LIKE '900%'
					AND @IdAccountGroup = 279
					AND a.IdAccountGroup <> 10
					)
				)
			AND (
				a.IdAccount = @IdAccount
				OR (
					@IdAccountGroup = 10
					AND @IdAccount = 11
					)
				)
			AND a.IdListing = @IdListing
			AND convert(DATE, a.reportdate) > convert(DATE, getdate() - 3)
		
		UNION
		
		SELECT IdWebsite = left(idlisting, charindex('-l-', idlisting) - 1)
			,WebsiteName = 'Property Website'
			,WebsiteUrl
			,ReportDate = convert(DATE, datecreated)
			,ResultPageViews = 0
			,DetailsPageViews = count(*)
			,ClickThroughs = 0
		FROM Log_PropertyWebsiteImpression
		WHERE substring(idlisting, (charindex('-l-', idlisting) + 3), (LEN(idlisting) - CHARINDEX('-l-', idlisting))) = @IdListing
			AND convert(DATE, DateCreated) > convert(DATE, getdate() - 3)
		GROUP BY IdListing
			,convert(DATE, datecreated)
			,WebsiteUrl
	END

	--------------------------------------------------------------------
	-- Return Listing Impressions Details
	--------------------------------------------------------------------
	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	SELECT IdWebsite = IdWebsite
		,CASE 
			WHEN (
					@IdWebsite = 280
					AND WebsiteName = 'GLS Dataset'
					)
				THEN 'SIR Affiliates'
			WHEN WebsiteName = 'GLS Dataset'
				THEN 'Affiliate Network (GLS)'
			ELSE WebsiteName
			END AS WebsiteName
		,
		--WebsiteName			= WebsiteName,
		WebsiteURL = WebsiteURL
		,ReportDate = CONVERT(VARCHAR, ReportDate, 101)
		,ResultPageViews = ResultPageViews
		,DetailsPageViews = DetailsPageViews
		,ClickThroughs = ClickThroughs
	FROM #ListingImpressions
	ORDER BY IdWebsite
		,ReportDate

	--------------------------------------------------------------------
	-- Return Listing Inquiry Details
	--------------------------------------------------------------------
	SELECT IdWebsite = b.IdWebsite
		,CASE 
			WHEN b.WebsiteName = 'GLS Dataset'
				THEN 'Affiliate Network (GLS)'
			ELSE b.WebsiteName
			END AS WebsiteName
		,
		--WebsiteName			= b.WebsiteName,
		WebsiteURL = b.WebsiteURL
		,IdContact = d.IdContact
		,NAME = d.NAME + CASE 
			WHEN ISNULL(dbo.udf_CRM_GetExtraInfoKeyValue(d.ExtraInfo, 'otherreferralagents'), '') <> ''
				THEN '<br/>' + dbo.udf_CRM_GetExtraInfoKeyValue(d.ExtraInfo, 'otherreferralagents')
			ELSE ''
			END
		,Email = ce.Email
		,Phone = cp.Phone
		,LeadStatus = c.IdLeadStatus
		,InquiryDate = a.DateCreated
		,InquiryMessage = a.[Message]
		,RequestDateTime = a.RequestDateTime
		,ReferrerURL = a.ReferrerURL
	FROM dbo.LeadRecordAssociation a
	INNER JOIN #ListingsByIdWebsite b ON a.IdRecord = b.IdListing_Web
	INNER JOIN dbo.Lead c ON a.IdLead = c.IdLead
	INNER JOIN dbo.Contact d ON c.IdContact = d.IdContact
	LEFT JOIN ContactEmails ce ON d.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp ON d.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	WHERE a.RecordType = 1 --Listing Type	
	ORDER BY b.IdWebsite
		,a.DateCreated
END
GO

GRANT EXEC ON [dbo].usp_Report_GetListingInquiryImpressions TO [crm]