SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO  
CREATE OR ALTER PROCEDURE [dbo].[usp_Cache_RefreshAgent]  
AS  
BEGIN  
 SET NOCOUNT ON;  
  
 ------------------------------------------------------------------------------------------------------------------------------  
 -- Agents  
 ------------------------------------------------------------------------------------------------------------------------------  
 ----------- Variables -----------  
 DECLARE @ChangeThreshold INT = - 50  
  ,@TRID INT  
  
 ----------- Insert Afterloading Agents Into Internal Processing Table -----------  
 TRUNCATE TABLE dbo.InternalProcessing_Cache_Agent  
  
 INSERT INTO dbo.InternalProcessing_Cache_Agent (  
  AdminGroup  
  ,IdAccount  
  ,IdAccountGroup  
  ,IdAgent  
  ,IdWebsite  
  ,AgentNameFirst  
  ,AgentNameLast  
  ,AgentEmail
  ,AgentEmail2
  ,AgentPhoto  
  ,AgentPhonePrimary  
  ,AgentPhoneOffice  
  ,AgentPhoneMobile  
  ,AgentUrl  
  ,AgentProfile  
  ,AgentTitle  
  ,AgentDesignation  
  ,AgentFax  
  ,AgentDecodeSpokenLanguages  
  ,GTSAgentId  
  ,ExternalLinkHandler  
  ,IdTeam  
  ,CodeAgentType  
  ,IdAgentForeignKey  
  ,AgentPhoneBroker  
  ,AgentAddressCity   
  ,AgentAddressState  
  ,AgentCountry  
  ,AgentLogo,AgentAddress1,AgentAddress2,AgentAddressZip,AgentAddressNeighborhood,AgentPhoneHome  
  ) (  
  SELECT AdminGroup  
  ,IdAccount  
  ,IdAccountGroup  
  ,IdAgent  
  ,IdWebsite  
  ,LTRIM(RTRIM(AgentNameFirst))  
  ,LTRIM(RTRIM(AgentNameLast))  
  ,AgentEmail
  ,AgentEmail2
  ,AgentPhoto  
  ,AgentPhonePrimary  
  ,AgentPhoneOffice  
  ,AgentPhoneMobile  
  ,AgentUrl  
  ,AgentProfile  
  ,AgentTitle  
  ,AgentDesignation  
  ,AgentFax  
  ,AgentDecodeSpokenLanguages  
  ,GTSAgentId  
  ,ExternalLinkHandler  
  ,IdTeam  
  ,CodeAgentType  
  ,IdAgentForeignKey  
  ,AgentPhoneBroker   
  ,AgentAddressCity   
  ,AgentAddressState  
  ,AgentCountry,AgentLogo,AgentAddress1,AgentAddress2,AgentAddressZip,AgentAddressNeighborhood,AgentPhoneHome 
  FROM vw_Afterloading_Agents a WITH (NOLOCK) 
  WHERE EXISTS (  
   SELECT 1  
   FROM Cache_AccountGroup WITH (NOLOCK)  
   WHERE IdAccountGroup = a.IdAccountGroup  
   )  
    
 UNION ALL  
     
  SELECT AdminGroup  
  ,IdAccount  
  ,IdAccountGroup  
  ,IdAgent  
  ,IdWebsite  
  ,AgentNameFirst  
  ,AgentNameLast  
  ,AgentEmail 
  ,''
  ,AgentPhoto  
  ,AgentPhonePrimary  
  ,AgentPhoneOffice  
  ,AgentPhoneMobile  
  ,AgentUrl  
  ,AgentProfile  
  ,AgentTitle  
  ,AgentDesignation  
  ,''  
  ,''  
  ,''  
  ,''  
  ,NULL  
  ,NULL  
  ,NULL  
  ,NULL   
  ,''  
  ,''  
  ,'',NULL,NULL,NULL,NULL,NULL,NULL FROM Auxiliary_Agent WITH (NOLOCK) WHERE Active = 'Y'  
  )  
    
 ----------------------------CLM-14004------------------------------  
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentPhonePrimary = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhonePrimary, ''), '+1', '')))  
  ,AgentPhoneOffice = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhoneOffice, ''), '+1', '')))  
  ,AgentPhoneMobile = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhoneMobile, ''), '+1', '')))  
  ,AgentPhoneHome = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhoneHome, ''), '+1', '')))  
  
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentPhonePrimary = AgentPhoneMobile  
 WHERE IdWebSite = 561  
  AND ISNULL(AgentPhonePrimary, '') = ''  
  
 ----------- List SIR - Cache_Agent - Phone Format Update -----------  
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentPhonePrimary = CASE   
   WHEN AgentPhoneMobile IS NOT NULL  
    AND LEN(AgentPhoneMobile) = 15  
    AND SUBSTRING(AgentPhoneMobile, 1, 3) = '+1 '  
    THEN SUBSTRING(AgentPhoneMobile, 4, 3) + ' ' + SUBSTRING(AgentPhoneMobile, 8, 3) + '-' + SUBSTRING(AgentPhoneMobile, 12, 4)  
   WHEN AgentPhonePrimary IS NOT NULL  
    AND LEN(AgentPhonePrimary) = 15  
    AND SUBSTRING(AgentPhonePrimary, 1, 3) = '+1 '  
    THEN SUBSTRING(AgentPhonePrimary, 4, 3) + ' ' + SUBSTRING(AgentPhonePrimary, 8, 3) + '-' + SUBSTRING(AgentPhonePrimary, 12, 4)  
   ELSE AgentPhonePrimary  
   END  
 WHERE IdWebSite = 479  
  
 ---------------British Virgin Islands Office Phone Number Update for this Format +1 ###.###.####-------------------------  
 ---------------https://workflow.gabriels.net/browse/CLM-3107-------------------------------------------------------------  
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentPhoneOffice = CASE   
   WHEN AgentPhoneOffice IS NOT NULL  
    AND LEN(AgentPhoneOffice) = 11  
    THEN REPLACE(SUBSTRING(AgentPhoneOffice, 1, 1), '1', '+1') + ' ' + SUBSTRING(AgentPhoneOffice, 2, 3) + '.' + SUBSTRING(AgentPhoneOffice, 5, 3) + '.' + SUBSTRING(AgentPhoneOffice, 8, 4)  
   ELSE AgentPhoneOffice  
   END  
 WHERE IdWebSite = 437  
  
 -------List SIR Agent Title Replace---------  
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentTitle = REPLACE(AgentTitle, 'HI License ', '')  
 WHERE IdWebsite = 479  
  
   
 ----------------------------------------------------------------------------------  
 --LIST SIR Agent Designation Converted to Abbreviation  
 ----------------------------------------------------------------------------------  
 UPDATE a  
 SET a.AgentDesignation = b.AgentDesignation  
 FROM dbo.InternalProcessing_Cache_Agent a  
 INNER JOIN dbo.AgentDesignation b ON a.IdAgent = b.Idagent  
  AND a.IdWebsite = b.IdWebsite  
  
 ----Today SIR Agent Jane Longley-Martins Photo update  
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentPhoto = 'https://s3.amazonaws.com/gtsmedia/[1b691a02-b4b1-459c-b607-2c6997c0f082]Jane.jpg'  
  ,AgentTitle = 'CA BRE #01038422'  
 WHERE IdWebsite = 397  
  AND IdAgent = '887-4019103'  
  
 -------------- DECKER BULLOCK SIR - EMAIL CHANGE ---------------------------------   
 UPDATE a  
 SET AgentEmail = REPLACE(AgentEmail, '@sothebysrealty.com', '@sir.com')  
 FROM dbo.InternalProcessing_Cache_Agent a  
 WHERE IdWebsite IN (  
   561  
   ,198  
   )  
  
 -------------- ST Martin SIR - Email Change --------------------------------------  
 UPDATE a  
 SET AgentEmail = 'michele@stmartinsothebysrealty.com'  
 FROM dbo.InternalProcessing_Cache_Agent a  
 WHERE IdWebsite = 474  
  AND IdAgent = '83146-68953664'  
     
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentEmail = 'dvanwynen@hgchristie.com'  
 WHERE IdAgent = '82278-me44142'  
  AND IdWebsite = 529  
  
 ---DECRMDEV-1239   
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentEmail = 'deniroteam@elliman.com'  
 WHERE GTSAgentId = 'df1810121758526556189'  
  AND IdAccountGroup = 526  
  
 UPDATE InternalProcessing_Cache_Agent  
 WITH (ROWLOCK)  
 SET IdWebsite = 398  
 WHERE IdAccount = 83623  
  AND IdWebsite = 288  
  
 UPDATE InternalProcessing_Cache_Agent  
 WITH (ROWLOCK)  
 SET AgentUrl = ''  
 WHERE IdWebsite = 198  
   
 DELETE  
 FROM InternalProcessing_Cache_Agent  
 WHERE IdWebsite = 561  
 AND CodeAgentType = 6  
  
 ---https://workflow.gabriels.net/browse/CLM-10289  
 DELETE CA  
 FROM InternalProcessing_Cache_Agent CA  
 INNER JOIN vw_AppUser_AppUserContexts AU ON CA.AgentNameFirst = AU.FirstName  
  AND CA.AgentNameLast = AU.LastName  
  AND CA.IdAccountGroup = AU.IdAccountGroup  
  AND AU.DefaultContext = 1  
 INNER JOIN AppUser_Context_Roles AR ON AU.IdAppUserContext = AR.IdAppUserContext  
 INNER JOIN Roles R ON AR.IdRole = R.IdRole  
 WHERE R.RoleName IN (  
   'City Realty Manager'  
   ,'Clearing Center Manager'  
   )  
  AND R.IdWebsite = 526  
  AND CA.IdAccountGroup = 526  
  
 --https://workflow.gabriels.net/browse/CLM-11722  
 DELETE  
 FROM InternalProcessing_Cache_Agent  
 WHERE IdWebsite = 539  
  
 ---https://workflow.gabriels.net/browse/CLM-12314  
 Update InternalProcessing_Cache_Agent  
 Set AgentEmail=LEFT(AgentEmail, CHARINDEX('^',AgentEmail) - 1)  
 Where AgentEmail LIKE '%^%'  
  
 --Update Account Hierarchy  
 UPDATE a  
 SET a.AccountHierarchy = b.AccountHierarchy  
 FROM InternalProcessing_Cache_Agent a WITH (NOLOCK)  
 INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.idaccount = b.idaccount  
  AND a.IdAccountGroup = b.IdAccountGroup  
  
 UPDATE a  
 SET A.AccountHierarchy = CP.AccountHierarchy  
 FROM InternalProcessing_Cache_Agent A  
 INNER JOIN Cache_ParentAccounts CP ON A.IdAccountGroup = CP.IdAccountGroup  
  AND CP.IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)  
 INNER JOIN Configuration_WebsitePrimaryAccount CW ON CP.IdWebsite = CW.IdWebsite  
  
 --Custom Updates  
 ---Saunders Email Case Change  
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentEmail = REPLACE(UPPER(LEFT(AgentEmail, 2)) + LOWER(SUBSTRING(AgentEmail, 3, LEN(AgentEmail))), '@saunders.com', '@Saunders.com')  
 WHERE IdWebsite = 524  
  
 --ArtisanSIR mobile number format change---CLM-2987  
 UPDATE dbo.InternalProcessing_Cache_Agent  
 SET AgentPhonePrimary = REPLACE(AgentPhonePrimary, '.', ' ')  
  ,AgentPhoneMobile = REPLACE(AgentPhoneMobile, '.', ' ')  
  ,AgentPhoneOffice = REPLACE(AgentPhoneOffice, '.', ' ')  
  ,AgentPhoneHome = REPLACE(AgentPhoneHome, '.', ' ')  
 WHERE IdWebsite = 346  
  
 -- Update Email to Proper case -- CLM-6516  
 UPDATE InternalProcessing_Cache_Agent  
 SET AgentEmail = CASE   
   WHEN AgentEmail LIKE '%@%'  
    THEN dbo.initcap(LEFT(AgentEmail, CHARINDEX('@', AgentEmail) - 1)) + REPLACE(REPLACE(SUBSTRING(AgentEmail, CHARINDEX('@', AgentEmail), LEN(AgentEmail)), '@sothebysrealty.com', '@SIR.com'), '@sir.com', '@SIR.com')  
   END  
 WHERE IdWebsite = 198  
  
 -- Update AgentURL for #1 Properties  
 UPDATE InternalProcessing_Cache_Agent  
 SET AgentUrl = CASE   
   WHEN AgentUrl NOT LIKE '%http%'  
    THEN 'http://' + AgentUrl + '.cheyennehomes.com/eng'  
   ELSE Agenturl  
   END  
 WHERE IdWebsite = 506  
  
 -- Update AgentDesignation for 198 -- CLM-6515  
 UPDATE InternalProcessing_Cache_Agent  
 SET AgentDesignation = 'Estate Agent'  
 WHERE IdWebsite = 198  
  AND IdAgent NOT IN (  
   '1144-184140'  
   ,'1145-1466046'  
   ,'1148-12122968'  
   ,'1145-732314'  
   ,'1148-12122973'  
   )  
  
 UPDATE InternalProcessing_Cache_Agent  
 SET AgentDesignation = 'Managing Broker'  
 WHERE IdWebsite = 198  
  AND IdAgent IN (  
   '1144-184140'  
   ,'1145-1466046'  
   ,'1148-12122968'  
   ,'1145-732314'  
   ,'1148-12122973'  
   )  
  
 UPDATE InternalProcessing_Cache_Agent  
 SET AgentNameLast = ''  
 WHERE AgentNameLast IS NULL  
  
 ----------- Compare Old And New Agent Counts -----------  
 SELECT AdminGroup  
  ,COUNT(*) AS Num  
 INTO #OldCounts  
 FROM Cache_Agent WITH (NOLOCK)  
 GROUP BY AdminGroup  
  
 SELECT AdminGroup  
  ,COUNT(*) AS Num  
 INTO #NewCounts  
 FROM InternalProcessing_Cache_Agent WITH (NOLOCK)  
 GROUP BY AdminGroup  
  
 SELECT AdminGroup = ISNULL(a.AdminGroup, b.AdminGroup)  
  ,OldNum = ISNULL(a.Num, 0)  
  ,NewNum = ISNULL(b.Num, 0)  
  ,Change = CASE   
   WHEN ISNULL(a.Num, 0) = 0  
    AND ISNULL(b.Num, 0) > 0  
    THEN 100.00  
   WHEN ISNULL(a.Num, 0) > 0  
    AND ISNULL(b.Num, 0) = 0  
    THEN - 100.00  
   WHEN ISNULL(a.Num, 0) = 0  
    AND ISNULL(b.Num, 0) = 0  
    THEN 0.00  
   ELSE CONVERT(DECIMAL(5, 2), ((ISNULL(b.Num, 0) - ISNULL(a.Num, 0)) * 100.0) / (ISNULL(a.Num, 1) * 1.0))  
   END  
 INTO #CountSummary  
 FROM #OldCounts a  
 FULL OUTER JOIN #NewCounts b ON a.AdminGroup = b.AdminGroup  
  
 ----------- Replace Old Agents With New If No Drastic Drops Occurred -----------  
 BEGIN TRY  
  BEGIN TRAN  
  
   DELETE a  
   FROM Cache_Agent a  
   WHERE EXISTS (  
     SELECT *  
     FROM #CountSummary  
     WHERE AdminGroup = a.AdminGroup  
      AND Change > @ChangeThreshold  
     )  
  
   INSERT INTO dbo.Cache_Agent (  
    AdminGroup  
    ,IdAccount  
    ,IdAccountGroup  
    ,IdAgent  
    ,IdWebsite  
    ,AgentNameFirst  
    ,AgentNameLast  
    ,AgentEmail
	,AgentEmail2
    ,AgentPhoto  
    ,AgentPhonePrimary  
    ,AgentPhoneOffice  
    ,AgentPhoneMobile  
    ,AgentUrl  
    ,AgentProfile  
    ,AgentTitle  
    ,AgentDesignation  
    ,GTSAgentId  
    ,ExternalLinkHandler  
    ,IdTeam  
    ,CodeAgentType  
    ,IdAgentForeignKey  
    ,AgentPhoneBroker  
    ,AgentAddressCity   
    ,AgentAddressState  
    ,AgentCountry  
    ,AccountHierarchy  
    ,AgentLogo,AgentAddress1,AgentAddress2,AgentAddressZip,AgentAddressNeighborhood,AgentPhoneHome  
    )  
   SELECT AdminGroup  
    ,IdAccount  
    ,IdAccountGroup  
    ,LOWER(IdAgent)  
    ,IdWebsite  
    ,AgentNameFirst  
    ,AgentNameLast  
    ,LOWER(LTRIM(RTRIM(AgentEmail)))
	,LOWER(LTRIM(RTRIM(AgentEmail2))) 
    ,AgentPhoto  
    ,AgentPhonePrimary  
    ,AgentPhoneOffice  
    ,AgentPhoneMobile  
    ,AgentUrl  
    ,AgentProfile  
    ,AgentTitle  
    ,AgentDesignation  
    ,GTSAgentId  
    ,ExternalLinkHandler  
    ,IdTeam  
    ,CodeAgentType  
    ,IdAgentForeignKey  
    ,AgentPhoneBroker  
    ,AgentAddressCity   
    ,AgentAddressState  
    ,AgentCountry  
    ,AccountHierarchy  
    ,AgentLogo,AgentAddress1,AgentAddress2,AgentAddressZip,AgentAddressNeighborhood,AgentPhoneHome  
   FROM InternalProcessing_Cache_Agent a WITH (NOLOCK)  
   WHERE EXISTS (  
     SELECT *  
     FROM #CountSummary  
     WHERE AdminGroup = a.AdminGroup  
      AND Change > @ChangeThreshold  
     )    
  COMMIT TRAN  
 END TRY  
 BEGIN CATCH  
  ROLLBACK TRAN  
    
  DECLARE @ErrMsg VARCHAR(2000);  
  SET @ErrMsg = ERROR_MESSAGE()   
  SET @ErrMsg = 'Error: ' + @ErrMsg  
  
  RAISERROR(@ErrMsg, 16, 1)   
  
  RETURN  
 END CATCH  
  
 TRUNCATE TABLE InternalProcessing_Agent_ContactInfo;  
  
 INSERT INTO dbo.InternalProcessing_Agent_ContactInfo (  
  AdminGroup  
  ,IdAccount  
  ,IdAccountGroup  
  ,IdAgent  
  ,IdWebsite  
  ,AgentNameFirst  
  ,AgentNameLast  
  ,AgentEmail
  ,AgentEmail2
  ,AgentPhoto  
  ,AgentPhonePrimary  
  ,AgentPhoneOffice  
  ,AgentPhoneMobile  
  ,AgentUrl  
  ,AgentProfile  
  ,AgentTitle  
  ,AgentDesignation  
  ,AccountAddress1  
  ,AccountAddress2  
  ,AccountAddressCity  
  ,AccountAddressState  
  ,AccountAddressZip  
  ,AccountAddressCountry  
  ,PrimaryContactPhone1  
  ,PrimaryContactEmail  
  ,AgentFax  
  ,AgentDecodeSpokenLanguages  
  ,GTSAgentId  
  ,AccountHierarchy  
  ,AgentLogo  
  ,AgentPhoneHome  
  )  
 SELECT DISTINCT a.AdminGroup  
  ,a.IdAccount  
  ,a.IdAccountGroup  
  ,LOWER(a.IdAgent)  
  ,a.IdWebsite  
  ,a.AgentNameFirst  
  ,a.AgentNameLast  
  ,LOWER(LTRIM(RTRIM(a.AgentEmail))) 
  ,LOWER(LTRIM(RTRIM(a.AgentEmail2))) 
  ,a.AgentPhoto  
  ,a.AgentPhonePrimary  
  ,a.AgentPhoneOffice  
  ,a.AgentPhoneMobile  
  ,a.AgentUrl  
  ,a.AgentProfile  
  ,a.AgentTitle  
  ,a.AgentDesignation  
  ,ISNULL(b.AccountAddress1, bm.BrokerAddress1)  
  ,ISNULL(b.AccountAddress2, bm.BrokerAddress2)  
  ,ISNULL([dbo].[udf_InitCap](b.AccountAddressCity), [dbo].[udf_InitCap](bm.BrokerAddressCity))  
  ,ISNULL(b.AccountAddressState, bm.BrokerAddressState)  
  ,ISNULL(b.AccountAddressZip, bm.BrokerAddressZip)  
  ,ISNULL(b.AccountAddressCountry, bm.BrokerAddressCountry)  
  ,c.PrimaryContactPhone1  
  ,c.PrimaryContactEmail  
  ,a.AgentFax  
  ,a.AgentDecodeSpokenLanguages  
  ,GTSAgentId  
  ,AccountHierarchy  
  ,a.AgentLogo  
  ,a.AgentPhoneHome  
 FROM InternalProcessing_Cache_Agent a WITH (NOLOCK)  
 LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] b WITH (NOLOCK) ON b.IdAccount = a.IdAccount  
  AND b.IdAccountGroup = a.IdAccountGroup  
 LEFT JOIN [ext].[vw_Brokers_ManuallyEntered] bm WITH (NOLOCK) ON a.IdAccount = bm.IdAccount  
  AND a.IdAccountGroup = bm.IdAccountGroup  
 LEFT JOIN dbo.vw_Admin_Accounts_ContactInfo c WITH (NOLOCK) ON a.IdAccount = c.IdAccount  
  AND a.IdAccountGroup = c.IdAccountGroup  
 WHERE EXISTS (  
   SELECT *  
   FROM #CountSummary  
   WHERE AdminGroup = a.AdminGroup  
    AND Change > @ChangeThreshold  
   )  
  
 ----------------------------CLM-14004------------------------------  
 UPDATE dbo.InternalProcessing_Agent_ContactInfo  
 SET AgentPhonePrimary = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhonePrimary, ''), '+1', '')))  
  ,AgentPhoneOffice = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhoneOffice, ''), '+1', '')))  
  ,AgentPhoneMobile = LTRIM(RTRIM(REPLACE(ISNULL(AgentPhoneMobile, ''), '+1', '')))  
     
 UPDATE InternalProcessing_Agent_ContactInfo  
 SET PrimaryContactEmail = 'info@venturesir.com'  
 WHERE IdWebsite = 470  
  
 UPDATE InternalProcessing_Agent_ContactInfo  
 SET AgentEmail = CASE   
   WHEN AgentEmail LIKE '%@%'  
    THEN dbo.initcap(LEFT(AgentEmail, CHARINDEX('@', AgentEmail) - 1)) + REPLACE(REPLACE(SUBSTRING(AgentEmail, CHARINDEX('@', AgentEmail), LEN(AgentEmail)), '@sothebysrealty.com', '@SIR.com'), '@sir.com', '@SIR.com')  
   END  
 WHERE IdWebsite = 198  
  
 UPDATE InternalProcessing_Agent_ContactInfo  
 SET AgentDesignation = 'Estate Agent'  
 WHERE IdWebsite = 198  
  AND IdAgent NOT IN (  
   '1144-184140'     
   ,'1145-1466046'  
   ,'1148-12122968'  
   ,'1145-732314'  
   ,'1148-12122973'  
   )  
  
 UPDATE InternalProcessing_Agent_ContactInfo  
 SET AgentDesignation = 'Managing Broker'  
 WHERE IdWebsite = 198  
  AND IdAgent IN (  
   '1144-184140'  
   ,'1145-1466046'  
   ,'1148-12122968'  
   ,'1145-732314'  
   ,'1148-12122973'  
   )  
  
 --Saunders Email Case Change  
 UPDATE dbo.InternalProcessing_Agent_ContactInfo  
 SET AgentEmail = REPLACE(UPPER(LEFT(AgentEmail, 2)) + LOWER(SUBSTRING(AgentEmail, 3, LEN(AgentEmail))), '@saunders.com', '@Saunders.com')  
 WHERE IdWebsite = 524  
  
 -- Update AgentURL for #1 Properties  
 UPDATE dbo.InternalProcessing_Agent_ContactInfo  
 SET AgentUrl = CASE   
   WHEN AgentUrl NOT LIKE '%http%'  
    THEN 'http://' + AgentUrl + '.cheyennehomes.com/eng'  
   ELSE Agenturl  
   END  
 WHERE IdWebsite = 506  
  
 --ArtisanSIR mobile number format change---CLM-2987  
 UPDATE dbo.InternalProcessing_Agent_ContactInfo  
 SET AgentPhonePrimary = REPLACE(AgentPhonePrimary, '.', ' ')  
  ,AgentPhoneMobile = REPLACE(AgentPhoneMobile, '.', ' ')  
  ,AgentPhoneOffice = REPLACE(AgentPhoneOffice, '.', ' ')  
 WHERE IdWebsite = 346  
  
 ---Today SIR Agent Request  
 UPDATE dbo.InternalProcessing_Agent_ContactInfo  
 SET AgentUrl = 'http://www.christinebeard.com'  
 WHERE IdWebsite = 397  
  AND IdAgent = '887-4019064'  
  
 ---St.Martin SIR - Lesley Reed Accounts  
 ---https://workflow.gabriels.net/browse/CLM-3480  
 DELETE  
 FROM Cache_Agent  
 WHERE IdWebsite = 474  
  AND IdAgent = '3989-67357256'  
  
 DELETE  
 FROM InternalProcessing_Agent_ContactInfo  
 WHERE IdWebsite = 474  
  AND IdAgent = '3989-67357256'  
  
 UPDATE InternalProcessing_Agent_ContactInfo  
 SET PrimaryContactEmail = 'marketing@todaysir.com'  
 WHERE idwebsite = 397  
  
 UPDATE Cache_Agent  
 SET AgentUrl = 'http://' + AgentUrl  
 WHERE IdWebsite = 561  
  AND AgentUrl NOT LIKE 'http://%'  
  AND ISNULL(AgentUrl, '') <> ''  
  
 UPDATE InternalProcessing_Agent_ContactInfo  
 SET AgentUrl = 'http://' + AgentUrl  
 WHERE IdWebsite = 561  
  AND AgentUrl NOT LIKE 'http://%'  
  AND ISNULL(AgentUrl, '') <> ''  
  
 UPDATE Cache_Agent  
 SET AgentUrl = AgentUrl + '.goldengatesir.com'  
 WHERE IdWebsite = 561  
  AND AgentUrl LIKE 'http://%'  
  AND ISNULL(AgentUrl, '') <> ''  
  AND AgentUrl NOT LIKE '%.goldengatesir.com'  
  
 UPDATE InternalProcessing_Agent_ContactInfo  
 SET AgentUrl = AgentUrl + '.goldengatesir.com'  
 WHERE IdWebsite = 561  
  AND AgentUrl LIKE 'http://%'  
  AND ISNULL(AgentUrl, '') <> ''  
  AND AgentUrl NOT LIKE '%.goldengatesir.com'  
  
 SELECT IdAccountGroup  
  ,GTSAgentId  
  ,F.Id  
  ,F.value  
 INTO #Temp_Agents_SocialMediaLinks  
 FROM Cache_Agent WITH (NOLOCK)  
 CROSS APPLY dbo.fn_Split(ExternalLinkHandler, '^') F  
 WHERE ISNULL(ExternalLinkHandler, '') <> ''  
  AND F.value <> ''  
  
 UPDATE AC  
 SET AC.FaceBookURL = C.value  
 FROM InternalProcessing_Agent_ContactInfo AC WITH (NOLOCK)  
 INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup  
  AND A.GTSAgentId = AC.GTSAgentId  
  AND A.value = 'facebook'  
 INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup  
  AND C.GTSAgentId = AC.GTSAgentId  
  AND C.Id = A.Id + 1  
  
 UPDATE AC  
 SET AC.InstagramUrl = C.value  
 FROM InternalProcessing_Agent_ContactInfo AC WITH (NOLOCK)  
 INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup  
  AND A.GTSAgentId = AC.GTSAgentId  
  AND A.value = 'instagram'  
 INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup  
  AND C.GTSAgentId = AC.GTSAgentId  
  AND C.Id = A.Id + 1  
  
 UPDATE AC  
 SET AC.TwitterUrl = C.value  
 FROM InternalProcessing_Agent_ContactInfo AC WITH (NOLOCK)  
 INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup  
  AND A.GTSAgentId = AC.GTSAgentId  
  AND A.value = 'Twitter'  
 INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup  
  AND C.GTSAgentId = AC.GTSAgentId  
  AND C.Id = A.Id + 1  
  
 UPDATE AC  
 SET AC.LinkedInUrl = C.value  
 FROM InternalProcessing_Agent_ContactInfo AC WITH (NOLOCK)  
 INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup  
  AND A.GTSAgentId = AC.GTSAgentId  
  AND A.value = 'LinkedIn'  
 INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup  
  AND C.GTSAgentId = AC.GTSAgentId  
  AND C.Id = A.Id + 1  
  
 UPDATE AC  
 SET AC.YoutubeUrl = C.value  
 FROM InternalProcessing_Agent_ContactInfo AC WITH (NOLOCK)  
 INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup  
  AND A.GTSAgentId = AC.GTSAgentId  
  AND A.value = 'Youtube'  
 INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup  
  AND C.GTSAgentId = AC.GTSAgentId  
  AND C.Id = A.Id + 1;  
    
 UPDATE AC  
 SET AC.VimeoUrl = C.value  
 FROM InternalProcessing_Agent_ContactInfo AC WITH (NOLOCK)  
 INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup  
  AND A.GTSAgentId = AC.GTSAgentId  
  AND A.value = 'vimeo'  
 INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup  
  AND C.GTSAgentId = AC.GTSAgentId  
  AND C.Id = A.Id + 1;  
    
 UPDATE AC  
 SET AC.PinterestUrl = C.value  
 FROM InternalProcessing_Agent_ContactInfo AC WITH (NOLOCK)  
 INNER JOIN #Temp_Agents_SocialMediaLinks A ON A.IdAccountGroup = AC.IdAccountGroup  
  AND A.GTSAgentId = AC.GTSAgentId  
  AND A.value = 'pinterest'  
 INNER JOIN #Temp_Agents_SocialMediaLinks C ON C.IdAccountGroup = AC.IdAccountGroup  
  AND C.GTSAgentId = AC.GTSAgentId  
  AND C.Id = A.Id + 1;  
  
 BEGIN TRY  
  BEGIN TRAN  
  
   DELETE a  
   FROM Cache_Agent_ContactInfo a  
   WHERE EXISTS (  
     SELECT *  
     FROM #CountSummary  
     WHERE AdminGroup = a.AdminGroup  
      AND Change > @ChangeThreshold  
     )  
  
   INSERT INTO Cache_Agent_ContactInfo(  
    AdminGroup  
    ,IdAccount  
    ,IdAccountGroup  
    ,IdAgent  
    ,IdWebsite  
    ,AgentNameFirst  
    ,AgentNameLast  
    ,AgentEmail
	,AgentEmail2
    ,AgentPhoto  
    ,AgentPhonePrimary  
    ,AgentPhoneOffice  
    ,AgentPhoneMobile  
    ,AgentUrl  
    ,AgentProfile  
    ,AgentTitle  
    ,AgentDesignation  
    ,AccountAddress1  
    ,AccountAddress2  
    ,AccountAddressCity  
    ,AccountAddressState  
    ,AccountAddressZip  
    ,AccountAddressCountry  
    ,PrimaryContactPhone1  
    ,PrimaryContactEmail  
    ,AgentFax  
    ,AgentDecodeSpokenLanguages  
    ,GTSAgentId  
    ,AccountHierarchy  
    ,FacebookUrl  
    ,TwitterUrl  
    ,InstagramUrl  
    ,LinkedInUrl  
    ,YoutubeUrl  
    ,TeamName  
    ,AgentLogo  
    ,AgentPhoneHome  
    ,VimeoUrl  
    ,PinterestUrl  
   )  
   SELECT  
    AdminGroup  
    ,IdAccount  
    ,IdAccountGroup  
    ,IdAgent  
    ,IdWebsite  
    ,AgentNameFirst  
    ,AgentNameLast  
    ,AgentEmail 
	,AgentEmail2
    ,AgentPhoto  
    ,AgentPhonePrimary  
    ,AgentPhoneOffice  
    ,AgentPhoneMobile  
    ,AgentUrl  
    ,AgentProfile  
    ,AgentTitle  
    ,AgentDesignation  
    ,AccountAddress1  
    ,AccountAddress2  
    ,AccountAddressCity  
    ,AccountAddressState  
    ,AccountAddressZip  
    ,AccountAddressCountry  
    ,PrimaryContactPhone1  
    ,PrimaryContactEmail  
    ,AgentFax  
    ,AgentDecodeSpokenLanguages  
    ,GTSAgentId  
    ,AccountHierarchy  
    ,FacebookUrl  
    ,TwitterUrl  
    ,InstagramUrl  
    ,LinkedInUrl  
    ,YoutubeUrl  
    ,TeamName  
    ,AgentLogo  
    ,AgentPhoneHome  
    ,VimeoUrl  
    ,PinterestUrl  
   FROM InternalProcessing_Agent_ContactInfo;  
  
  COMMIT TRAN  
 END TRY  
 BEGIN CATCH  
  ROLLBACK TRAN  
    
  DECLARE @ErrMesg VARCHAR(2000);  
  SET @ErrMesg = ERROR_MESSAGE()   
  SET @ErrMesg = 'Error: ' + @ErrMesg  
  
  RAISERROR(@ErrMesg, 16, 1)   
  
  RETURN  
 END CATCH  
  
  
 ----------------------------CLM-14004------------------------------  
 UPDATE dbo.AppUser  
 SET ContactMobile = LTRIM(RTRIM(REPLACE(ContactMobile, '+1', '')))  
   
 ---------------------------------------------------------------------------------------------------  
 ----CLM-12173 ---- New tab under link section  
 ---------------------------------------------------------------------------------------------------  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableMyRamseyPortal', 'true')  
 FROM vw_AppUser_AppUserContexts A  
 INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount = 82513  
  AND A.Active = 'Y'  
  AND AF.Features NOT LIKE '%enableMyRamseyPortal%'  
    
  
 INSERT INTO AppUser_Features (  
  IdAppUser  
  ,Features  
  )  
 SELECT Distinct A.IdAppUser  
  ,'{"enableMyRamseyPortal":true}'  
 FROM vw_AppUser_AppUserContexts A  
 LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount = 82513   
  AND A.Active = 'Y'  
  AND AF.IdAppUser IS NULL  
    
  
    
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableMyHobokenPortal', 'true')  
 FROM vw_AppUser_AppUserContexts A  
 INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount = 83663  
  AND A.Active = 'Y'  
  AND AF.Features NOT LIKE '%enableMyHobokenPortal%'  
    
  
 INSERT INTO AppUser_Features (  
  IdAppUser  
  ,Features  
  )  
 SELECT Distinct A.IdAppUser  
  ,'{"enableMyHobokenPortal":true}'  
 FROM vw_AppUser_AppUserContexts A  
 LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount = 83663   
  AND A.Active = 'Y'  
  AND AF.IdAppUser IS NULL  
    
    
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableNNJDashboard', 'true')  
 FROM vw_AppUser_AppUserContexts A  
 INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 607)  
  AND A.Active = 'Y'  
  AND AF.Features NOT LIKE '%enableNNJDashboard%'  
    
  
 INSERT INTO AppUser_Features (  
  IdAppUser  
  ,Features  
  )  
 SELECT Distinct A.IdAppUser  
  ,'{"enableNNJDashboard":true}'  
 FROM vw_AppUser_AppUserContexts A  
 LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 607)  
  AND A.Active = 'Y'  
  AND AF.IdAppUser IS NULL  
    
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableWHVDashboard', 'true')  
 FROM vw_AppUser_AppUserContexts A  
 INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 600)  
  AND A.Active = 'Y'  
  AND AF.Features NOT LIKE '%enableWHVDashboard%'  
    
  
 INSERT INTO AppUser_Features (  
  IdAppUser  
  ,Features  
  )  
 SELECT Distinct A.IdAppUser  
  ,'{"enableWHVDashboard":true}'  
 FROM vw_AppUser_AppUserContexts A  
 LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 600)  
  AND A.Active = 'Y'  
  AND AF.IdAppUser IS NULL  
    
 -------------------------------------------------------------------------------------------------------  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enablePaperlessPipeline', 'true')  
 FROM vw_AppUser_AppUserContexts A  
 INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount IN (  
   SELECT IdAccount  
   FROM Cache_ParentAccounts  
   WHERE ClientIdWebSite = 170  
   )  
  AND A.Active = 'Y'  
  AND AF.Features NOT LIKE '%enablePaperlessPipeline%'  
  
 INSERT INTO AppUser_Features (  
  IdAppUser  
  ,Features  
  )  
 SELECT Distinct A.IdAppUser  
  ,'{"enablePaperlessPipeline":true}'  
 FROM vw_AppUser_AppUserContexts A  
 LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 170  
  AND A.IdAccount IN (  
   SELECT IdAccount  
   FROM Cache_ParentAccounts  
   WHERE ClientIdWebSite = 170  
   )  
  AND A.Active = 'Y'  
  AND AF.IdAppUser IS NULL  
  
--------------------------------------------------------------------------------------------  
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableListingDocumentsSharing', 'true')  
 FROM vw_AppUser_AppUserContexts A  
 INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 526  
  AND A.Active = 'Y'  
  AND AF.Features NOT LIKE '%enableListingDocumentsSharing%'  
  
 INSERT INTO AppUser_Features (  
  IdAppUser  
  ,Features  
  )  
 SELECT Distinct A.IdAppUser  
  ,'{"enableListingDocumentsSharing":true}'  
 FROM vw_AppUser_AppUserContexts A  
 LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.IdAccountGroup = 526  
  AND A.Active = 'Y'  
  AND AF.IdAppUser IS NULL  
  AND A.IdAppUser <> 10543  
  
------------------------------------------------------------------------------------------------------------------  
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'allowBrokerAccessAgentContacts', 'false')  
 FROM vw_AppUser_AppUserContexts b   
 INNER JOIN AppUser_Context_Roles c  
 ON b.IdAppUserContext = c.IdAppUserContext   
 INNER JOIN Roles d  
 ON c.IdRole = d.IdRole AND d.IdWebsite = 526  
 INNER JOIN AppUser_Features AF ON b.IdAppUser = AF.IdAppUser  
 where d.RoleName = 'Company - Admin'   
 AND b.IdAccountGroup = 526  
  AND b.Active = 'Y'  
  
  
 INSERT INTO AppUser_Features (  
  IdAppUser  
  ,Features  
  )  
 SELECT Distinct b.IdAppUser  
  ,'{"allowBrokerAccessAgentContacts":false}'  
 FROM vw_AppUser_AppUserContexts b  
 INNER JOIN AppUser_Context_Roles c  
 ON b.IdAppUserContext = c.IdAppUserContext   
 INNER JOIN Roles d  
 ON c.IdRole = d.IdRole AND d.IdWebsite = 526  
 LEFT JOIN AppUser_Features AF ON b.IdAppUser = AF.IdAppUser  
 WHERE b.IdAccountGroup = 526  
  AND b.Active = 'Y'  
  AND d.RoleName = 'Company - Admin'   
  AND AF.IdAppUser IS NULL  
  
  
  
-----------------------------------------------------------------------------------------------------------------------  
  
 -- Teams Data Sync from Affinity Start  
 DECLARE @Teams TABLE (  
  IdAccountGroup INT  
  ,IdAccount INT  
  ,IdTeam NVARCHAR(50)  
  ,[Name] NVARCHAR(100)  
  )  
  
 INSERT INTO @Teams (  
  IdAccountGroup  
  ,IdAccount  
  ,IdTeam  
  ,[Name]  
  )  
 SELECT DISTINCT IdAccountGroup  
  ,IdAccount  
  ,IdAgent  
  ,RTRIM(ISNULL(AgentNameFirst, '') + ' ' + ISNULL(AgentNameLast, ''))  
 FROM Cache_Agent WITH (NOLOCK)  
 WHERE CodeAgentType = 7  
    
 UPDATE T  
 SET T.IdAccount = TM.IdAccount  
 FROM Team T  
 INNER JOIN @Teams TM ON T.IdTeam = TM.IdTeam  
  AND T.IdAccountGroup = TM.IdAccountGroup  
 WHERE T.Active = 'Y'  
  AND T.IdAccount <> TM.IdAccount  
  
 UPDATE T  
 SET T.Active = 'N'  
 FROM Team T  
 LEFT JOIN @Teams TM ON T.IdTeam = TM.IdTeam  
  AND T.IdAccount = TM.IdAccount  
  AND T.IdAccountGroup = TM.IdAccountGroup  
 LEFT JOIN Configuration_Teams C ON T.IdAccountGroup = C.IdAccountGroup  
  AND T.IdTeam = C.IdTeam  
  AND C.DisableSync = 1  
 WHERE TM.IdTeam IS NULL  
  AND C.IdTeam IS NULL  
  
 UPDATE T  
 SET T.Active = 'Y'  
 FROM Team T  
 INNER JOIN @Teams TM ON T.IdTeam = TM.IdTeam  
  AND T.IdAccount = TM.IdAccount  
  AND T.IdAccountGroup = TM.IdAccountGroup  
 WHERE T.Active = 'N'  
   
 UPDATE T  
 SET T.Name = TM.Name  
 FROM Team T  
 INNER JOIN @Teams TM ON T.IdTeam = TM.IdTeam  
  AND T.IdAccountGroup = TM.IdAccountGroup  
 WHERE T.Active = 'Y'  
  AND ISNULL(T.Name,'') <> ISNULL(TM.Name,'')  
  
 INSERT INTO Team (  
  IdAccount  
  ,IdAccountGroup  
  ,[Name]  
  ,DateCreated  
  ,Active  
  ,IdTeam  
  )  
 SELECT TM.IdAccount  
  ,TM.IdAccountGroup  
  ,TM.[Name]  
  ,GETDATE()  
  ,'Y'  
  ,TM.IdTeam  
 FROM @Teams TM  
 LEFT JOIN Team T ON T.IdTeam = TM.IdTeam  
  AND T.IdAccount = TM.IdAccount  
  AND T.IdAccountGroup = TM.IdAccountGroup  
 WHERE T.IdTeam IS NULL  
  
 DECLARE @Agents_TeamMembers TABLE (  
  AdminGroupId INT  
  ,IdAccountGroup INT  
  ,IdAgent NVARCHAR(50)  
  ,IdTeam NVARCHAR(50)  
  ,IsTeamLeader CHAR(1)  
  )  
  
 INSERT INTO @Agents_TeamMembers (  
  AdminGroupId  
  ,IdAccountGroup  
  ,IdAgent  
  ,IdTeam  
  )  
 SELECT AdminGroupId  
  ,IdAccountGroup  
  ,IdAgent  
  ,AgentTeamId  
 FROM dbo.vw_Afterloading_Agents_TeamMembers  
  
 UPDATE A  
 SET A.IsTeamLeader = 'Y'  
 FROM @Agents_TeamMembers A  
 INNER JOIN Cache_Agent CA ON A.IdAccountGroup = CA.IdAccountGroup  
  AND A.IdAgent = CA.IdAgent  
  AND CA.CodeAgentType = 8  
  
 DELETE T  
 FROM TeamAgentAssociation T  
 INNER JOIN Team TM ON TM.IdTeam = T.IdTeam  
 LEFT JOIN @Agents_TeamMembers A ON A.IdTeam = T.IdTeam  
  AND A.IdAgent = T.IdAgent  
 LEFT JOIN Configuration_Teams C ON TM.IdAccountGroup = C.IdAccountGroup  
  AND T.IdTeam = C.IdTeam  
  AND C.DisableSync = 1  
 WHERE TM.Active = 'Y'  
  AND C.IdTeam IS NULL  
  AND A.IdTeam IS NULL  
  
 UPDATE T  
 SET T.IsTeamLeader = ISNULL(A.IsTeamLeader, 'N')  
 FROM TeamAgentAssociation T  
 INNER JOIN @Agents_TeamMembers A ON A.IdTeam = T.IdTeam  
  AND A.IdAgent = T.IdAgent  
 INNER JOIN Team TM ON TM.IdAccountGroup = A.IdAccountGroup  
  AND TM.IdTeam = A.IdTeam  
 WHERE TM.Active = 'Y'  
  
 INSERT INTO TeamAgentAssociation (  
  IdTeam  
  ,IdAgent  
  ,IsTeamLeader  
  )  
 SELECT Distinct A.IdTeam  
  ,A.IdAgent  
  ,ISNULL(A.IsTeamLeader, 'N')  
 FROM @Agents_TeamMembers A  
 LEFT JOIN TeamAgentAssociation T ON A.IdTeam = T.IdTeam  
  AND A.IdAgent = T.IdAgent  
 WHERE T.IdTeam IS NULL  
  
 SELECT DISTINCT c.IdAppUser  
 INTO #DETeamLeaders  
 FROM Team a  
 INNER JOIN TeamAgentAssociation b ON a.IdTeam = b.IdTeam  
 INNER JOIN dbo.vw_AppUser_AppUserContexts c ON b.IdAgent = c.IdAgent  
 WHERE a.IdAccountGroup = 526  
  AND a.active = 'Y'  
  AND b.IsTeamLeader = 'Y'  
  AND c.DefaultContext = 1  
  
 INSERT INTO AppUser_Features (  
  IdAppUser  
  ,Features  
  )  
 SELECT Distinct a.IdAppuser  
  ,'{"enableTeamLeadToViewTeamContacts":true}'  
 FROM #DETeamLeaders a  
 LEFT JOIN AppUser_Features b ON a.IdAppUser = b.IdAppUser  
 WHERE b.IdAppUser IS NULL  
 AND a.IdAppUser <> 10543  
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableTeamLeadToViewTeamContacts', 'true')  
 FROM #DETeamLeaders A  
 INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE AF.Features NOT LIKE '%enableTeamLeadToViewTeamContacts%'  
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableTeamLeadToViewTeamContacts', 'false')  
 FROM AppUser_Features AF  
 INNER JOIN vw_AppUser_AppUserContexts A ON A.IdAppUser = AF.IdAppUser  
 INNER JOIN TeamAgentAssociation TA ON A.IdAgent = TA.IdAgent  
 INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup  
  AND TA.IdTeam = T.IdTeam  
 WHERE A.Active = 'Y'  
  AND T.Active = 'Y'  
  AND TA.IsTeamLeader = 'N'  
  AND T.IdAccountGroup = 526  
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableTeamLeadToViewTeamContacts', 'false')  
 FROM AppUser_Features AF  
 INNER JOIN vw_AppUser_AppUserContexts A ON A.IdAppUser = AF.IdAppUser  
 INNER JOIN TeamAgentAssociation TA ON A.IdAgent = TA.IdAgent  
 INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup  
  AND TA.IdTeam = T.IdTeam  
 INNER JOIN Configuration_Teams CT ON T.IdTeam = CT.IdTeam  
  AND T.IdAccountGroup = CT.IdAccountGroup  
  AND CT.DisableTeamMembercontact = 1  
 WHERE A.Active = 'Y'  
  AND T.Active = 'Y'  
  AND TA.IsTeamLeader = 'Y'  
  AND T.IdAccountGroup = 526  
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableViewTeamMembersListings', 'false')  
 FROM AppUser_Features AF  
 INNER JOIN vw_AppUser_AppUserContexts A ON A.IdAppUser = AF.IdAppUser  
 INNER JOIN TeamAgentAssociation TA ON A.IdAgent = TA.IdAgent  
 INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup  
  AND TA.IdTeam = T.IdTeam  
 WHERE A.Active = 'Y'  
  AND T.Active = 'Y'  
  AND TA.IsTeamLeader = 'N'  
  
 UPDATE AF  
 SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableViewTeamMembersListings', 'true')  
 FROM AppUser_Features AF  
 INNER JOIN vw_AppUser_AppUserContexts A ON A.IdAppUser = AF.IdAppUser  
 INNER JOIN TeamAgentAssociation TA ON A.IdAgent = TA.IdAgent  
 INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup  
  AND TA.IdTeam = T.IdTeam  
 WHERE A.Active = 'Y'  
  AND T.Active = 'Y'  
  AND TA.IsTeamLeader = 'Y'  
  
 INSERT INTO AppUser_Features (  
  IdAppUser  
  ,Features  
  )  
 SELECT DISTINCT A.IdAppUser  
  ,'{"enableViewTeamMembersListings":true}'  
 FROM vw_AppUser_AppUserContexts A  
 INNER JOIN TeamAgentAssociation TA ON A.IdAgent = TA.IdAgent  
 INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup  
  AND TA.IdTeam = T.IdTeam  
 LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser  
 WHERE A.Active = 'Y'  
  AND T.Active = 'Y'  
  AND TA.IsTeamLeader = 'Y'  
  AND AF.IdAppUser IS NULL  
  AND A.IdAppUser <> 10543  
  -- Teams Data Sync from Affinity End  
  ;  
  
 WITH CTE  
 AS (  
  SELECT CA.IdAgent  
   ,CA.IdAccountGroup  
   ,T.[Name]  
   ,ROW_NUMBER() OVER (  
    PARTITION BY CA.IdAgent  
    ,CA.IdAccountGroup ORDER BY T.IdTeam  
    ) ROWNUMBER  
  FROM Cache_Agent CA WITH (NOLOCK)  
  INNER JOIN TeamAgentAssociation TA WITH (NOLOCK) ON TA.IdAgent = CA.IdAgent  
  INNER JOIN Team T WITH (NOLOCK) ON T.IdAccountGroup = CA.IdAccountGroup  
   AND T.IdTeam = TA.IdTeam  
  WHERE T.Active = 'Y'  
  )  
 UPDATE CA  
 SET CA.TeamName = C.[Name]  
 FROM Cache_Agent CA  
 INNER JOIN CTE C ON CA.IdAccountGroup = C.IdAccountGroup  
  AND CA.IdAgent = C.IdAgent  
 WHERE C.ROWNUMBER = 1  
  
 UPDATE CC  
 SET CC.TeamName = CA.TeamName  
 FROM Cache_Agent CA  
 INNER JOIN Cache_Agent_ContactInfo CC ON CA.IdAgent = CC.IdAgent  
  AND CA.IdWebsite = CC.IdWebsite  
  
 IF convert(VARCHAR(10), GETDATE(), 108) >= '07:00:00'  
 BEGIN  
  TRUNCATE TABLE CRM_Listings.dbo.Listings_Agent  
  
  INSERT INTO CRM_Listings.dbo.Listings_Agent  
  SELECT *  
  FROM CRM_Listings.dbo.Cache_Listings_Agent WITH (NOLOCK)  
 END  
  
 ----------- Log Counts -----------  
 SELECT @TRID = ISNULL(MAX(TRID) + 1, 1)  
 FROM Log_CacheAgentCounts  
  
 INSERT INTO Log_CacheAgentCounts (  
  TRID  
  ,AdminGroup  
  ,LogDate  
  ,AgentCount  
  ,IsBackup  
  )  
 SELECT TRID = @TRID  
  ,AdminGroup = a.AdminGroup  
  ,LogDate = GETDATE()  
  ,AgentCount = COUNT(*)  
  ,IsBackup = CASE   
   WHEN b.Change > @ChangeThreshold  
    THEN 'N'  
   ELSE 'Y'  
   END  
 FROM Cache_Agent a WITH (NOLOCK)  
 LEFT JOIN #CountSummary b ON a.AdminGroup = b.AdminGroup  
 GROUP BY a.AdminGroup  
  ,b.Change  
  
 ----------- Queue Warning Email -----------  
 IF EXISTS (  
   SELECT *  
   FROM #CountSummary  
   WHERE Change <= @ChangeThreshold  
   )  
 BEGIN  
  DECLARE @FromAddress VARCHAR(4000) = ISNULL(dbo.udf_CRM_GetEnvironmentVariable('InternalEmailAlertSender'), 'crm@gabriels.net')  
   ,@ToAddress VARCHAR(4000) = ISNULL(dbo.udf_CRM_GetEnvironmentVariable('InternalEmailAlertRecipients'), 'crm_db_team@gabriels.net')  
   ,@CCAddress VARCHAR(4000) = ''  
   ,@Subject VARCHAR(200) = '[' + DB_NAME() + '] Agent Backup Triggered In Cache Refresh!'  
   ,@Body VARCHAR(MAX) = ''  
  
  SET @Body = '<font face="arial" size="2">' + 'Cache Agent Refresh Counts: <br><br>' + '<table border="1" cellspacing = "0">' + '<tr><td><b>AdminGroup</b></td><td><b>Old Count</b></td><td><b>New Count</b></td><td><b>Change</b></td></tr>'  
  
  SELECT @Body = @Body + '<tr' + CASE   
    WHEN Change <= @ChangeThreshold  
     THEN ' bgcolor="#FFFACD">'  
    ELSE '>'  
    END + '<td>' + AdminGroup + '</td>' + '<td>' + CONVERT(VARCHAR, OldNum) + '</td>' + '<td>' + CONVERT(VARCHAR, NewNum) + '</td>' + '<td>' + CONVERT(VARCHAR, Change) + '%</td>' + '</tr>'  
  FROM #CountSummary  
  ORDER BY AdminGroup  
  
  SET @Body = @Body + '</table><br><br>' + 'Admin Group with a drop of over <b>' + CONVERT(VARCHAR, ABS(@ChangeThreshold)) + '%</b> retained the backup copy of Agents.' + '</font>'  
  
  INSERT INTO Queue_Email (  
   FromAddress  
   ,ReplyToAddress  
   ,ToAddress  
   ,CCAddress  
   ,BCCAddress  
   ,[Subject]  
   ,Body  
   ,Headers  
   ,Attachments  
   ,DateCreated  
   )  
  VALUES (  
   @FromAddress  
   ,''  
   ,@ToAddress  
   ,@CCAddress  
   ,''  
   ,@Subject  
   ,@Body  
   ,''  
   ,''  
   ,GETDATE()  
   )  
 END  
END  
 
GO

GRANT EXEC
	ON [dbo].[usp_Cache_RefreshAgent]
	TO [crm]