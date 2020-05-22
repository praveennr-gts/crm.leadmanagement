SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetEmailTemplate_ListingSearch') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetEmailTemplate_ListingSearch
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetEmailTemplate_ListingSearch]
AS
BEGIN
	--08/31/15: Adjust dates with UTC offset for display 
	SELECT a.IdEmailTemplate
		,IdAccount
		,IdAccountGroup
		,NAME
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,ISNULL(b.Subject, a.Subject) AS 'Subject'
		,Body
		,DateModified = dbo.udf_CRM_GetUTCAdjustedDateTime(IdAccountGroup, IdAccount, DateModified, NULL)
		,IdEmailTemplateType
		,Active
		,CreatedBy
		,5 AS AlertType
	INTO #TMP_ListingAlertTemplates
	FROM [172.20.21.21].CRM.dbo.EmailTemplate a
	LEFT JOIN EmailTemplateListingAlertSubject b ON a.IdEmailTemplate = b.IdEmailTemplate
	WHERE a.IdAccountGroup <> 526
		AND IdEmailTemplateType IN (
			10
			,11
			,12
			)
		AND a.IdEmailTemplate IN (
			5
			,40
			,57
			,4083
			,4090
			,4083
			,8001
			,9228
			,12704
			,4511
			,13729
			,13734
			,13739
			,20340
			,24448
			,21631
			,51610
			,52433
			,53036
			,53037	
			,54861
			,54862
			) -- For Default,Soleil,Unlimited,Lenihan SIR,HG Christie,Lenihan SIR,Artisan SIR,Peace SIR,TTR SIR, GGSIR,DE 

	INSERT INTO #TMP_ListingAlertTemplates
	SELECT a.IdEmailTemplate
		,c.IdAccount
		,a.IdAccountGroup
		,NAME
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,ISNULL(b.Subject, a.Subject) AS 'Subject'
		,Body
		,DateModified = dbo.udf_CRM_GetUTCAdjustedDateTime(a.IdAccountGroup, a.IdAccount, DateModified, NULL)
		,IdEmailTemplateType
		,Active
		,CreatedBy
		,5 AS AlertType --HARDCODE for New Listing / Price Reduced  
	FROM [172.20.21.21].CRM.dbo.Cache_ParentAccounts c
	LEFT JOIN [172.20.21.21].CRM.dbo.EmailTemplate a ON a.IdAccountGroup = c.IdAccountGroup
	LEFT JOIN EmailTemplateListingAlertSubject b ON a.IdEmailTemplate = b.IdEmailTemplate
	WHERE c.IdAccountGroup = 526
		AND IdEmailTemplateType IN (
			10
			,11
			,12
			)
		AND a.IdEmailTemplate IN (51610) -- For Default,Soleil,Unlimited,Lenihan SIR,HG Christie,Lenihan SIR,Artisan SIR,Peace SIR,TTR SIR, GGSIR,DE  



		INSERT INTO #TMP_ListingAlertTemplates
	SELECT a.IdEmailTemplate
		,c.IdAccount
		,a.IdAccountGroup
		,NAME
		,DefaultFrom
		,DefaultCC
		,DefaultBCC
		,ISNULL(b.Subject, a.Subject) AS 'Subject'
		,Body
		,DateModified = dbo.udf_CRM_GetUTCAdjustedDateTime(a.IdAccountGroup, a.IdAccount, DateModified, NULL)
		,IdEmailTemplateType
		,Active
		,CreatedBy
		,5 AS AlertType --HARDCODE for New Listing / Price Reduced  
	FROM [172.20.21.21].CRM.dbo.Cache_ParentAccounts c
	LEFT JOIN [172.20.21.21].CRM.dbo.EmailTemplate a ON a.IdAccountGroup = c.IdAccountGroup
	LEFT JOIN EmailTemplateListingAlertSubject b ON a.IdEmailTemplate = b.IdEmailTemplate
	WHERE c.IdAccountGroup = 170 AND c.IdAccount != 82278
		AND IdEmailTemplateType IN (
			10
			,11
			,12
			)
		AND a.IdEmailTemplate IN (46332)


	SELECT DISTINCT *
	FROM #TMP_ListingAlertTemplates
	ORDER BY IdEmailTemplateType DESC
		,NAME ASC
END
GRANT EXEC
	ON [dbo].usp_Utility_GetEmailTemplate_ListingSearch
	TO [crm]
