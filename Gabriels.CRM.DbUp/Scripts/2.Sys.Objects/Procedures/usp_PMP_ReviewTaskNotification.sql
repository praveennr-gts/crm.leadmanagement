SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_ReviewTaskNotification') IS NOT NULL
BEGIN

DROP PROCEDURE usp_PMP_ReviewTaskNotification

END
GO

CREATE PROCEDURE [dbo].[usp_PMP_ReviewTaskNotification]
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @Body VARCHAR(MAX),@Subject VARCHAR(500),@Logo VARCHAR(500)

	SELECT * INTO #Queue_Email FROM Queue_Email WHERE 1=0

	ALTER TABLE #Queue_Email add NotificationType INT,IdLog INT


----Notification 1

SELECT @Body=Body,
	@Subject=Subject
FROM EmailTemplate WHERE IdEmailTemplate=17569

INSERT INTO #Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress,NotificationType,Idlog)
SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress=ap.email,
		[Subject]=REPLACE(REPLACE(@Subject,'{Address}',pt.address),'{task type}',ISNULL(ptt.Name,'')),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{Address}',pt.address),
		'{package title}',pt1.Title),
		'{{TemplateHeaderLogoDark}}',REPLACE(cf.TemplateHeaderLogo,'/bright/','/dark/')),
		'{task type}',ISNULL(ptt.Name,'')),
		'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{recipient_name}',ISNULL(ap.FirstName,'')),
		'{URL}',ISNULL('http://'+ca.WebsiteUrl+'/ProjectDetail/'+CONVERT(varchar,lp.IdTask),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		NotificationType=1,
		Idlog=lp.Idlog

	FROM dbo.vw_AppUser_AppUserContexts ap
		INNER JOIN Log_PMP_TaskReviewNotification lp
		ON ap.IdAppUser=lp.IdAssignee
		INNER JOIN Configuration_Feature cf
		ON ap.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(ap.IdAccountGroup,ap.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON ap.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(ap.IdAccountGroup,ap.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
		INNER JOIN Project_Tasks pt
		ON lp.IdTask=pt.IdTask
		INNER JOIN Project_TaskTypes ptt
		ON pt.IdTaskType=ptt.IdProjectTaskType
		LEFT JOIN Project_Tasks pt1
		ON pt.IdParentTask=pt1.IdTask
	WHERE lp.Notification1 IS NULL 
	AND Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.ReviewSubmitDate,1)) AND lp.notification1 IS NULL
	AND lp.Active=1
	AND pt.IdStatus IN(4,15)
	AND ap.Active = 'Y' AND ap.DefaultContext = 1



	----Notification 2

SELECT @Body=Body,
	@Subject=Subject
FROM EmailTemplate WHERE IdEmailTemplate=17569

INSERT INTO #Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress,NotificationType,Idlog)
SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress=ap.email,
		[Subject]=REPLACE(REPLACE(@Subject,'{Address}',pt.address),'{task type}',ISNULL(ptt.Name,'')),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{Address}',pt.address),
		'{package title}',pt1.Title),
		'{{TemplateHeaderLogoDark}}',REPLACE(cf.TemplateHeaderLogo,'/bright/','/dark/')),
		'{task type}',ISNULL(ptt.Name,'')),
		'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{recipient_name}',ISNULL(ap.FirstName,'')),
		'{URL}',ISNULL('http://'+ca.WebsiteUrl+'/ProjectDetail/'+CONVERT(varchar,lp.IdTask),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		NotificationType=2,
		Idlog=lp.Idlog

	FROM dbo.vw_AppUser_AppUserContexts ap
		INNER JOIN Log_PMP_TaskReviewNotification lp
		ON ap.IdAppUser=lp.IdAssignee
		INNER JOIN Configuration_Feature cf
		ON ap.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(ap.IdAccountGroup,ap.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON ap.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(ap.IdAccountGroup,ap.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
		INNER JOIN Project_Tasks pt
		ON lp.IdTask=pt.IdTask
		INNER JOIN Project_TaskTypes ptt
		ON pt.IdTaskType=ptt.IdProjectTaskType
		LEFT JOIN Project_Tasks pt1
		ON pt.IdParentTask=pt1.IdTask
	WHERE lp.Notification2 IS NULL 
	AND Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification1,1)) AND lp.notification2 IS NULL
	AND lp.Active=1
	AND pt.IdStatus IN(4,15)
	AND ap.Active = 'Y' AND ap.DefaultContext = 1



	----Notification 3

SELECT @Body=Body,
	@Subject=Subject
FROM EmailTemplate WHERE IdEmailTemplate=17569

INSERT INTO #Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress,NotificationType,Idlog)
SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress=ap.email,
		[Subject]=REPLACE(REPLACE(@Subject,'{Address}',pt.address),'{task type}',ISNULL(ptt.Name,'')),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{Address}',pt.address),
		'{package title}',pt1.Title),
		'{{TemplateHeaderLogoDark}}',REPLACE(cf.TemplateHeaderLogo,'/bright/','/dark/')),
		'{task type}',ISNULL(ptt.Name,'')),
		'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{recipient_name}',ISNULL(ap.FirstName,'')),
		'{URL}',ISNULL('http://'+ca.WebsiteUrl+'/ProjectDetail/'+CONVERT(varchar,lp.IdTask),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		NotificationType=3,
		Idlog=lp.Idlog

	FROM dbo.vw_AppUser_AppUserContexts ap
		INNER JOIN Log_PMP_TaskReviewNotification lp
		ON ap.IdAppUser=lp.IdAssignee
		INNER JOIN Configuration_Feature cf
		ON ap.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(ap.IdAccountGroup,ap.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON ap.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(ap.IdAccountGroup,ap.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
		INNER JOIN Project_Tasks pt
		ON lp.IdTask=pt.IdTask
		INNER JOIN Project_TaskTypes ptt
		ON pt.IdTaskType=ptt.IdProjectTaskType
		LEFT JOIN Project_Tasks pt1
		ON pt.IdParentTask=pt1.IdTask
	WHERE lp.Notification3 IS NULL 
	AND Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification2,1)) AND lp.notification3 IS NULL
	AND lp.Active=1
	AND pt.IdStatus IN(4,15)
	AND ap.Active = 'Y' AND ap.DefaultContext = 1	

	 
	----Notification 4

SELECT @Body=Body,
	@Subject=Subject
FROM EmailTemplate WHERE IdEmailTemplate=17570

INSERT INTO #Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress,NotificationType,Idlog)
SELECT FromAddress='"Xcelerate CRM <crm@gabriels.net>"',
		ToAddress='Ashley@atlantafinehomes.com',
		[Subject]=REPLACE(REPLACE(@Subject,'{Address}',pt.address),'{task type}',ISNULL(ptt.Name,'')),
		Body=
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(
		REPLACE(@Body,'{Address}',pt.address),
		'{package title}',pt1.Title),
		'{{TemplateHeaderLogoDark}}',REPLACE(cf.TemplateHeaderLogo,'/bright/','/dark/')),
		'{task type}',ISNULL(ptt.Name,'')),
		'{{TemplateHeaderLogo}}',ISNULL(cf.TemplateHeaderLogo,'')),
		'{recipient_name}',ISNULL('Admin','')),
		'{URL}',ISNULL('http://'+ca.WebsiteUrl+'/ProjectDetail/'+CONVERT(varchar,lp.IdTask),'')),
		DateCreated=GETDATE(),
		IdSMTPConfig=0,
		CCAddress='',
		BCCAddress='',
		NotificationType=4,
		Idlog=lp.Idlog

	FROM dbo.vw_AppUser_AppUserContexts ap
		INNER JOIN Log_PMP_TaskReviewNotification lp
		ON ap.IdAppUser=lp.IdAssignee
		INNER JOIN Configuration_Feature cf
		ON ap.IdAccountGroup=cf.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(ap.IdAccountGroup,ap.IdAccount)=cf.IdAccount OR cf.IdAccount=0)
		INNER JOIN Configuration_AccountGroupCRMUrlAssociation ca
		ON ap.IdAccountGroup=ca.IdAccountGroup AND (dbo.udf_CRM_GetPrimaryAccount(ap.IdAccountGroup,ap.IdAccount)=ca.IdAccount OR ca.IdAccount=0)
		INNER JOIN Project_Tasks pt
		ON lp.IdTask=pt.IdTask
		INNER JOIN Project_TaskTypes ptt
		ON pt.IdTaskType=ptt.IdProjectTaskType
		LEFT JOIN Project_Tasks pt1
		ON pt.IdParentTask=pt1.IdTask
	WHERE lp.Notification4 IS NULL 
	AND Convert(Date,Getdate())=convert(date,dbo.udf_CRM_DateAddWeekdays(lp.notification3,1)) AND lp.notification4 IS NULL
	AND lp.Active=1
	AND pt.IdStatus IN(4,15)
	AND ap.Active = 1 AND ap.DefaultContext = 1

UPDATE Log_PMP_TaskReviewNotification SET Notification1=GETDATE()
WHERE IdLog in(SELECT IdLog FROM #Queue_Email WHERE NotificationType=1)

UPDATE Log_PMP_TaskReviewNotification SET Notification2=GETDATE()
WHERE IdLog in(SELECT IdLog FROM #Queue_Email WHERE NotificationType=2)

UPDATE Log_PMP_TaskReviewNotification SET Notification3=GETDATE()
WHERE IdLog in(SELECT IdLog FROM #Queue_Email WHERE NotificationType=3)

UPDATE Log_PMP_TaskReviewNotification SET Notification4=GETDATE()
WHERE IdLog in(SELECT IdLog FROM #Queue_Email WHERE NotificationType=4)


INSERT INTO Queue_Email(FromAddress,ToAddress,[Subject],Body,DateCreated,IdSMTPConfig,CCAddress,BCCAddress)
SELECT 'Breeze PMP <PMP@atlantafinehomes.com>',ToAddress,[Subject],Body,DateCreated,60,CCAddress,'praveen@gabriels.net'
FROM #Queue_Email

END
GO

GRANT EXEC
	ON [dbo].[usp_PMP_ReviewTaskNotification]
	TO [crm]
