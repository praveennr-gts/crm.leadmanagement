SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetListingInquirySummary') IS NOT NULL
	DROP PROCEDURE usp_Report_GetListingInquirySummary
GO

CREATE PROCEDURE [dbo].[usp_Report_GetListingInquirySummary]
	
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdListing VARCHAR(110),
	@ReportMode INT = 1

AS
BEGIN

	-------------------------------------------------------------------------
	--- TEMP TABLE
	-------------------------------------------------------------------------
	
		CREATE TABLE #ListingsByIdWebsite
	(
		IdWebsite INT,
		WebsiteName VARCHAR(300),
		WebsiteURL VARCHAR(300),
		IdListing_Web VARCHAR(110)
	)
	
		CREATE TABLE #ListingInquiries
	(
		IdWebsite INT,
		WebsiteName VARCHAr(300),
		WebsiteURL VARCHAR(500),
		IdLead INT,
		Name VARCHAR(300),
		Email VARCHAR(300),
		Phone VARCHAR(100),
		ContactStatus VARCHAR(300),
		InquiryDate DATETIME,
		InquiryMessage VARCHAR(MAX),
		RequestDateTime DATETIME,
		ReferrerURL VARCHAR(300)
	)	
	
	
		CREATE TABLE #Final_Results
	(
		Reportdate Datetime,
		CountOfListingInquiries INT
	)		
	
	------------------------------------------------------------------------
	--- Insert Data into the Temp Table
	------------------------------------------------------------------------
	
	INSERT INTO #ListingsByIdWebsite

	(

		IdWebsite, WebsiteName, WebsiteURL, IdListing_Web

	)

	SELECT

		IdWebsite		= a.IdWebsite,

		WebsiteName		= ISNULL(b.WebsiteName,''),

		WebsiteURL		= ISNULL(c.WebsiteUrl,''),

		IdListing_Web	= LOWER(CONVERT(VARCHAR,b.IdWebsite) + '-l-' + @IdListing)

	FROM dbo.Cache_Internal_AccountWebsiteLink a WITH (NOLOCK)

		INNER JOIN dbo.vw_Admin_Website b WITH (NOLOCK)

			ON a.IdWebsite = b.IdWebsite

		LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId c WITH (NOLOCK)

			ON b.IdWebsite = c.IdWebsite

				AND c.IsDefault = 1

	WHERE a.IdAccountGroup = @IdAccountGroup

		AND (a.IdAccount = @IdAccount OR (@IdAccountGroup = 10 AND @IdAccount = 11))

	-- allow listing impressino data for SIR Corp


	/*
	Manual insertion of idwebsites for client BHHSNJ (Relator.com, Trulia, Zillow, StreetEasy)
	900001 Realtor.com
	900002 Trulia
	900003 Zillow
	900004 StreetEasy
	*/
	
	INSERT INTO #ListingsByIdWebsite

	(

		IdWebsite, WebsiteName, WebsiteURL, IdListing_Web

	)
	SELECT '900001' Idwebsite,'Realtor.com' Websitename,''WebsiteURL,'Realtor-l-'+@IdListing
	UNION 
	SELECT '900002' Idwebsite,'Trulia' Websitename,''WebsiteURL,'trulia-l-'+@IdListing
	UNION
	SELECT '900003' Idwebsite,'Zillow' Websitename,''WebsiteURL,'zillow-l-'+@IdListing
	UNION
	SELECT '900004' Idwebsite,'StreetEasy' Websitename,''WebsiteURL,'StreetEasy-l-'+@IdListing
	
	
	
	--update #ListingsByIdWebsite set Idlisting_web  = 'trulia-l-$179,000' where idwebsite = 900002

	----------------------------------------------------------------------------------------------------------------------------------------------------
		-- Get Yearly Listing Inquiry Details
	-----------------------------------------------------------------------------------------------------------------------------------------------------
	
	IF @ReportMode = 1

		BEGIN

			INSERT INTO #ListingInquiries

			(

				IdWebsite, WebsiteName, WebsiteURL, IdLead, Name, Email, Phone, ContactStatus, InquiryDate, InquiryMessage, RequestDateTime, ReferrerURL

			)

	SELECT

		IdWebsite			= b.IdWebsite,
		
		CASE WHEN b.WebsiteName='GLS Dataset' THEN 'Affiliate Network (GLS)' 
			 ELSE b.WebsiteName END as WebsiteName,

		WebsiteURL			= b.WebsiteURL,

		IdLead				= a.IdLead,

		Name				= d.FirstName+' '+d.LastName+CASE WHEN ISNULL(dbo.udf_CRM_GetExtraInfoKeyValue(d.ExtraInfo,'otherreferralagents'),'')<>'' THEN '<br/>'+dbo.udf_CRM_GetExtraInfoKeyValue(d.ExtraInfo,'otherreferralagents') ELSE '' END,

		Email				= d.Email,

		Phone				= d.Phone,

		ContactStatus			= d.IdContactStatus,

		InquiryDate			= a.DateCreated,

		InquiryMessage		= a.[Message],

		RequestDateTime		= a.RequestDateTime,

		ReferrerURL			= a.ReferrerURL

	FROM dbo.LeadRecordAssociation a

		INNER JOIN #ListingsByIdWebsite b

			ON a.IdRecord = b.IdListing_Web

		INNER JOIN dbo.Lead c

			ON a.IdLead = c.IdLead

		INNER JOIN dbo.Contact d

			ON c.IdContact = d.IdContact

	WHERE a.RecordType = 1	
	
	ORDER BY b.IdWebsite, a.DateCreated	
	
	END
	
	----------------------------------------------------------------------------------------------------------------------------------------------------------------
		-- Get Monthly Listing Inquiry Details
	-----------------------------------------------------------------------------------------------------------------------------------------------------------------
	
	IF @ReportMode = 2

		BEGIN

			INSERT INTO #ListingInquiries

			(

				IdWebsite, WebsiteName, WebsiteURL, IdLead, Name, Email, Phone, ContactStatus, InquiryDate, InquiryMessage, RequestDateTime, ReferrerURL

			)

	SELECT

		IdWebsite			= b.IdWebsite,
		
		CASE WHEN b.WebsiteName='GLS Dataset' THEN 'Affiliate Network (GLS)' 
			 ELSE b.WebsiteName END as WebsiteName,

		WebsiteURL			= b.WebsiteURL,

		IdLead				= a.IdLead,

		Name				= d.FirstName+' '+d.LastName+CASE WHEN ISNULL(dbo.udf_CRM_GetExtraInfoKeyValue(d.ExtraInfo,'otherreferralagents'),'')<>'' THEN '<br/>'+dbo.udf_CRM_GetExtraInfoKeyValue(d.ExtraInfo,'otherreferralagents') ELSE '' END,

		Email				= d.Email,

		Phone				= d.Phone,

		ContactStatus			= d.IdContactStatus,

		InquiryDate			= a.DateCreated,

		InquiryMessage		= a.[Message],

		RequestDateTime		= a.RequestDateTime,

		ReferrerURL			= a.ReferrerURL

	FROM dbo.LeadRecordAssociation a

		INNER JOIN #ListingsByIdWebsite b

			ON a.IdRecord = b.IdListing_Web

		INNER JOIN dbo.Lead c

			ON a.IdLead = c.IdLead

		INNER JOIN dbo.Contact d

			ON c.IdContact = d.IdContact

	WHERE a.RecordType = 1	
	
	ORDER BY b.IdWebsite, a.DateCreated	
	
	END
	
	------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	--- Get Weekly Listing Inquiry Details
	-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	
	IF @ReportMode = 3

		BEGIN

			INSERT INTO #ListingInquiries

			(

				IdWebsite, WebsiteName, WebsiteURL, IdLead, Name, Email, Phone, ContactStatus, InquiryDate, InquiryMessage, RequestDateTime, ReferrerURL

			)
			

	SELECT

		IdWebsite			= b.IdWebsite,
		
		CASE WHEN b.WebsiteName='GLS Dataset' THEN 'Affiliate Network (GLS)' 
			 ELSE b.WebsiteName END as WebsiteName,

		WebsiteURL			= b.WebsiteURL,

		IdLead				= a.IdLead,

		Name				= d.FirstName+' '+d.LastName+CASE WHEN ISNULL(dbo.udf_CRM_GetExtraInfoKeyValue(d.ExtraInfo,'otherreferralagents'),'')<>'' THEN '<br/>'+dbo.udf_CRM_GetExtraInfoKeyValue(d.ExtraInfo,'otherreferralagents') ELSE '' END,

		Email				= d.Email,

		Phone				= d.Phone,

		ContactStatus			= d.IdContactStatus,

		InquiryDate			= a.DateCreated,

		InquiryMessage		= a.[Message],

		RequestDateTime		= a.RequestDateTime,

		ReferrerURL			= a.ReferrerURL

	FROM dbo.LeadRecordAssociation a

		INNER JOIN #ListingsByIdWebsite b

			ON a.IdRecord = b.IdListing_Web

		INNER JOIN dbo.Lead c

			ON a.IdLead = c.IdLead

		INNER JOIN dbo.Contact d

			ON c.IdContact = d.IdContact

	WHERE a.RecordType = 1	
	
	--AND CONVERT(VARCHAR(10),a.DateCreated) > = CONVERT(varchar(10),dateadd(wk, datediff(wk, 0, getdate()), 0))
	
	--AND CONVERT(VARCHAR(10),a.DateCreated) < = convert(varchar(10),dateadd(wk, datediff(wk, 0, getdate()), 0) + 6)
	
	ORDER BY b.IdWebsite, a.DateCreated	
	
	END
	
	--------------------------------------------------------------------------------------------------------
		-- Final Results
	--------------------------------------------------------------------------------------------------------	
	
	IF @ReportMode = 1
	BEGIN
		INSERT INTO #Final_Results(Reportdate,CountOfListingInquiries)
		
		SELECT CONVERT(VARCHAR(10),CAST(YEAR(InquiryDate)AS VARCHAR)+'-'+'01'+'-'+'01') as Reportdate,
		COUNT(*) as CountOfListingInquiries
		FROM #ListingInquiries
		GROUP BY CONVERT(VARCHAR(10),CAST(YEAR(InquiryDate)AS VARCHAR)+'-'+'01'+'-'+'01')
		ORDER BY CONVERT(VARCHAR(10),CAST(YEAR(InquiryDate)AS VARCHAR)+'-'+'01'+'-'+'01')
		
		SELECT * FROM #Final_Results
	END	
	
	-----------------------------------------------------------------------------------------------------------
	IF @ReportMode = 2
	BEGIN
	INSERT INTO #Final_Results
	(Reportdate,CountOfListingInquiries)
	SELECT 
		CONVERT(VARCHAR(10),CAST(YEAR(InquiryDate)AS VARCHAR)+'-'+CAST(MONTH(InquiryDate) AS VARCHAR)+'-'+'01') as Reportdate,
		COUNT(*) as CountOfListingInquiries
		FROM #ListingInquiries	
		GROUP BY CONVERT(VARCHAR(10),CAST(YEAR(InquiryDate)AS VARCHAR)+'-'+CAST(MONTH(InquiryDate) AS VARCHAR)+'-'+'01')
		ORDER BY CONVERT(VARCHAR(10),CAST(YEAR(InquiryDate)AS VARCHAR)+'-'+CAST(MONTH(InquiryDate) AS VARCHAR)+'-'+'01')
		
		SELECT * from #Final_Results
		END
		
	-----------------------------------------------------------------------------------------------------------------	
	IF @ReportMode = 3
	BEGIN
	INSERT INTO #Final_Results
	(Reportdate,CountOfListingInquiries)
	
	SELECT 
		CONVERT(DATE,DATEADD(DD,-DATEPART(WEEKDAY,InquiryDate)+1,InquiryDate),103) as Reportdate,
		--CONVERT(VARCHAR(10),InquiryDate) as Reportdate,		
		COUNT(*) as CountOfListingInquiries	
		FROM #ListingInquiries	
		GROUP BY CONVERT(DATE,DATEADD(DD,-DATEPART(WEEKDAY,InquiryDate)+1,InquiryDate),103)		
		ORDER BY CONVERT(DATE,DATEADD(DD,-DATEPART(WEEKDAY,InquiryDate)+1,InquiryDate),103)
		
		SELECT * FROM #Final_Results
	END	
		
END	

GO

GRANT EXEC
	ON [dbo].usp_Report_GetListingInquirySummary
	TO [crm]
