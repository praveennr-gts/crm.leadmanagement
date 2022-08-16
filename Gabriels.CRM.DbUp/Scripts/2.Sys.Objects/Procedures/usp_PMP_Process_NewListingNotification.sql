SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_PMP_Process_NewListingNotification]

AS
BEGIN

SET NOCOUNT ON;

DECLARE @Body VARCHAR(MAX),@Subject VARCHAR(500),@SMSBody VARCHAR(MAX)

--Get today added Broker New listings

INSERT INTO Log_PMP_NewListingNotification(IdWebsite,IdAccountGroup,IdAccount,IdListing,Address1,IdAgentList,CoIdAgentList)
SELECT IdWebsite,IdAccountGroup,IdAccount,Convert(Varchar,IdWebsite)+'-l-'+IdListing as IdListing,Address1,IdAgentList,CoIdAgentList
FROM CRM_Listings.dbo.NewListingImport
WHERE Convert(Date,ImportDate)>=Convert(Date,Getdate()-1)
AND Convert(Varchar,IdWebsite)+'-l-'+IdListing NOT IN(
SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9))
AND Convert(Varchar,IdWebsite)+'-l-'+IdListing NOT IN(
SELECT IdListing FROM Log_PMP_NewListingNotification)






SELECT * INTO #Queue_Email FROM Queue_Email WHERE 1=0

ALTER TABLE #Queue_Email add IdListing VARCHAR(30),NotificationType INT


----Notification 1

SELECT @Body=Body,
	@Subject=Subject
FROM EmailTemplate WHERE IdEmailTemplate=14628

INSERT INTO #Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress,IdListing,NotificationType)
SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress=ap.email,
		[Subject]=@Subject+' for '+ISNULL(lp.Address1,''),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		IdListing=lp.IdListing,
		NotificationType=1

	FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.IdAgentList
		INNER JOIN Configuration_Feature cf
		ON lp.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE lp.Notification1 IS NULL

UNION ALL

SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress=ap.email,
		[Subject]=@Subject+' for '+ISNULL(lp.Address1,''),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		IdListing=lp.IdListing,
		NotificationType=1
	FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.CoIdAgentList
		INNER JOIN Configuration_Feature cf
		ON lp.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE  lp.Notification1 IS NULL


	SELECT @SMSBody=Body FROM SMSTemplate WHERE IdSMSTemplate=6

	INSERT INTO Queue_SMSNotification(IdNotificationType,IdAccountGroup,IdAccount,Body,ProcessStatus,ToPhoneNumbers)

	SELECT 140,10,948,
		REPLACE(
		REPLACE(
		REPLACE(@SMSBody,
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),0,ap.PrimaryPhone
		FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.IdAgentList
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE lp.Notification1 IS NULL AND ISNULL(ap.PrimaryPhone,'')<>'' AND ap.IdNotificationPreference>1

	UNION ALL

	SELECT 140,10,948,
		REPLACE(
		REPLACE(
		REPLACE(@SMSBody,
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),0,ap.PrimaryPhone
		FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.CoIdAgentList
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE lp.Notification1 IS NULL AND ISNULL(ap.PrimaryPhone,'')<>'' AND ap.IdNotificationPreference>1



----Notification 2

SELECT @Body=Body,
	@Subject=Subject
FROM EmailTemplate WHERE IdEmailTemplate=14629

INSERT INTO #Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress,IdListing,NotificationType)
SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress=ap.email,
		[Subject]=@Subject+' for '+ISNULL(lp.Address1,''),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		IdListing=lp.IdListing,
		NotificationType=2
	FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.IdAgentList
		INNER JOIN Configuration_Feature cf
		ON lp.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification1,1)) AND lp.notification2 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9))
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'
	
	 

UNION ALL

SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress=ap.email,
		[Subject]=@Subject+' for '+ISNULL(lp.Address1,''),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		IdListing=lp.IdListing,
		NotificationType=2
	FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.CoIdAgentList
		INNER JOIN Configuration_Feature cf
		ON lp.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification1,1)) AND lp.notification2 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9))
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'


	SELECT @SMSBody=Body FROM SMSTemplate WHERE IdSMSTemplate=7

	INSERT INTO Queue_SMSNotification(IdNotificationType,IdAccountGroup,IdAccount,Body,ProcessStatus,ToPhoneNumbers)

	SELECT 140,10,948,
		REPLACE(
		REPLACE(
		REPLACE(@SMSBody,
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),0,ap.PrimaryPhone
		FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.IdAgentList
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification1,1)) AND lp.notification2 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9)) 
	AND ISNULL(ap.PrimaryPhone,'')<>'' AND ap.IdNotificationPreference>1
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'

	UNION ALL

	SELECT 140,10,948,
		REPLACE(
		REPLACE(
		REPLACE(@SMSBody,
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),0,ap.PrimaryPhone
		FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.CoIdAgentList
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification1,1)) AND lp.notification2 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9)) 
	AND ISNULL(ap.PrimaryPhone,'')<>'' AND ap.IdNotificationPreference>1
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'


----Notification 3

SELECT @Body=Body,
	@Subject=Subject
FROM EmailTemplate WHERE IdEmailTemplate=14630

INSERT INTO #Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress,IdListing,NotificationType)
SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress=ap.email,
		[Subject]=@Subject+' for '+ISNULL(lp.Address1,''),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		IdListing=lp.IdListing,
		NotificationType=3
	FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.IdAgentList
		INNER JOIN Configuration_Feature cf
		ON lp.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification2,1)) AND lp.notification3 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9))
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'

	

UNION ALL

SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress=ap.email,
		[Subject]=@Subject+' for '+ISNULL(lp.Address1,''),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		IdListing=lp.IdListing,
		NotificationType=3
	FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.CoIdAgentList
		INNER JOIN Configuration_Feature cf
		ON lp.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification2,1)) AND lp.notification3 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9))
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'


	SELECT @SMSBody=Body FROM SMSTemplate WHERE IdSMSTemplate=8

	INSERT INTO Queue_SMSNotification(IdNotificationType,IdAccountGroup,IdAccount,Body,ProcessStatus,ToPhoneNumbers)

	SELECT 140,10,948,
		REPLACE(
		REPLACE(
		REPLACE(@SMSBody,
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),0,ap.PrimaryPhone
		FROM dbo.[vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.IdAgentList
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification2,1)) AND lp.notification3 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9)) 
	AND ISNULL(ap.PrimaryPhone,'')<>'' AND ap.IdNotificationPreference>1
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'

	UNION ALL

	SELECT 140,10,948,
		REPLACE(
		REPLACE(
		REPLACE(@SMSBody,
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),0,ap.PrimaryPhone
		FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.CoIdAgentList
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification2,1)) AND lp.notification3 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9)) 
	AND ISNULL(ap.PrimaryPhone,'')<>'' AND ap.IdNotificationPreference>1
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'



----Notification 4
SELECT @Body=Body,
	@Subject=Subject
FROM EmailTemplate WHERE IdEmailTemplate=14631

INSERT INTO #Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress,IdListing,NotificationType)
SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress='PMP@atlantafinehomes.com',
		[Subject]=@Subject+' for '+ISNULL(lp.Address1,''),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{{AgentName}}',ISNULL('Admin','')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		IdListing=lp.IdListing,
		NotificationType=4
	FROM Log_PMP_NewListingNotification lp
			INNER JOIN Configuration_Feature cf
		ON lp.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification3,1)) AND lp.notification4 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9))
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'
	
	


	SELECT @SMSBody=Body FROM SMSTemplate WHERE IdSMSTemplate=9

	INSERT INTO Queue_SMSNotification(IdNotificationType,IdAccountGroup,IdAccount,Body,ProcessStatus,ToPhoneNumbers)

	SELECT 140,10,948,
		REPLACE(
		REPLACE(
		REPLACE(@SMSBody,
		'{{AgentName}}',ISNULL(ap.FirstName,'')),
		'{{ListingURL}}',ISNULL('http://'+ca.WebsiteUrl+'/ListingDetail/'+lp.IdListing,'')),
		'{{Address}}',ISNULL(LTRIM(RTRIM(lp.Address1)),'')),0,'4044068849'
		FROM [vw_AppUser_AppUserContexts] ap
		INNER JOIN Log_PMP_NewListingNotification lp
		ON ap.IdAgent=lp.IdAgentList
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON lp.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(lp.IdAccountGroup,lp.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
	WHERE Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification3,1)) AND lp.notification4 IS NULL
	AND lp.IdListing NOT IN(SELECT IdListing FROM Project_Tasks WHERE IdTaskType IN(3,9)) 
	AND ISNULL(ap.PrimaryPhone,'')<>'' AND ap.IdNotificationPreference>1
	AND CONVERT(VARCHAR(10), GETDATE(), 108)>'08:59:00'




UPDATE Log_PMP_NewListingNotification SET Notification1=GETDATE()
WHERE IdListing in(SELECT IdListing FROM #Queue_Email WHERE NotificationType=1)

UPDATE Log_PMP_NewListingNotification SET Notification2=GETDATE()
WHERE IdListing in(SELECT IdListing FROM #Queue_Email WHERE NotificationType=2)

UPDATE Log_PMP_NewListingNotification SET Notification3=GETDATE()
WHERE IdListing in(SELECT IdListing FROM #Queue_Email WHERE NotificationType=3)

UPDATE Log_PMP_NewListingNotification SET Notification4=GETDATE()
WHERE IdListing in(SELECT IdListing FROM #Queue_Email WHERE NotificationType=4)


INSERT INTO Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress)
SELECT 'Breeze PMP <PMP@atlantafinehomes.com>',ToAddress,[Subject],Body,DateCreated,60,CCAddress,'praveen@gabriels.net,gudeanu@GABRIELS.NET'
FROM #Queue_Email


END
GO

GRANT EXEC ON usp_PMP_Process_NewListingNotification TO crm
GO
