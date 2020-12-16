SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_KuperSIR_GetAgentProfileMissingInfo]  
 @IdAccountGroup INT,  
 @IdAccount INT,  
 @IdAppUserContext INT  
AS  
BEGIN  
  
 CREATE TABLE #TEMP(Name VARCHAR(300),ContactPhone VARCHAR(300),ContactEmail VARCHAR(300),LeadNotificationPreference VARCHAR(300))  
   
   
 INSERT INTO #TEMP  
 SELECT  FirstName+' '+LastName, ContactMobile, ContactEmail, IdNotificationPreference  
 FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)  
 WHERE IdAccount IN(select IdAccount from Cache_ParentAccounts where IdWebsite = 452) AND IdAccountGroup=10   AND DefaultContext = 1
   
   
 SELECT   
  Name,  
  ContactPhone as 'Contact Phone',  
  ContactEmail as 'Contact Email',  
  CASE WHEN (LeadNotificationPreference = 1) THEN 'Email'  
    WHEN (LeadNotificationPreference = 2) THEN 'Phone'  
    WHEN (LeadNotificationPreference = 3) THEN 'Email & Phone'  
    ELSE '' END AS 'Lead Notification Preference'  
 FROM #TEMP   
 WHERE ISNULL(ContactPhone,'') = '' OR ISNULL(ContactEmail,'') = '' OR ISNULL(LeadNotificationPreference,0)<>3  
   
END   
GO

GRANT EXEC
	ON [dbo].usp_Report_KuperSIR_GetAgentProfileMissingInfo
	TO [crm] 
   
   