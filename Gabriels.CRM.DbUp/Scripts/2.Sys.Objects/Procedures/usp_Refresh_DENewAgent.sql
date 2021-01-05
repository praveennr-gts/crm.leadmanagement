SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Refresh_DENewAgent]  
AS  
BEGIN  
 DECLARE @MinId INT  
  ,@MaxId INT  
  ,@IdAppuser INT  
  ,@Email VARCHAR(200)  
  ,@AccountHierarchy VARCHAR(200)
  ,@WebsiteAccountHierarchy VARCHAR(200)
  ,@IdWebsite INT
  

  
 CREATE TABLE #TEMP (  
  Id INT Identity(1, 1)  
  ,IdWebsite INT  
  ,IdAgent VARCHAR(500)  
  ,Firstname VARCHAR(500)  
  ,Lastname VARCHAR(500)  
  ,Email VARCHAR(500)  
  ,IdAccountgroup INT  
  ,IdAccount INT  
  ,GTSAgentId VARCHAR(200)  
  ,AccountHierarchy VARCHAR(200)  
  )  
  
 INSERT INTO #TEMP (  
  IdWebsite  
  ,IdAgent  
  ,Firstname  
  ,Lastname  
  ,Email  
  ,IdAccountgroup  
  ,IdAccount  
  ,GTSAgentId  
  ,AccountHierarchy  
  )  
 SELECT a.IdWebsite  
  ,a.IdAgent  
  ,a.AgentNameFirst  
  ,a.AgentNameLast  
  ,a.AgentEmail  
  ,a.IdAccountGroup  
  ,a.IdAccount  
  ,a.GTSAgentId  
  ,a.AccountHierarchy  
 FROM Cache_Agent a WITH(NOLOCK)  
 LEFT JOIN [vw_AppUser_AppUserContexts] b WITH(NOLOCK) ON (  
   a.AgentEmail = b.Email  
   OR a.IdAgent = b.IdAgent  
   )  
  AND b.Active = 'Y'  
 WHERE b.IdAppUser IS NULL  
  AND a.IdAccountGroup = 526  
  AND a.idwebsite IN (  
   510  
   ,527  
   ,591  
   ,593  
   ,595  
   ,612  
   ,611  
   )  
  AND a.AgentEmail <> 'info@elliman.com'  
  AND a.AgentEmail NOT LIKE '%^%'  
  AND a.AgentEmail IS NOT NULL  
  AND ISNULL(a.AgentEmail,'') <> ''  
  
 IF EXISTS (  
   SELECT 1  
   FROM #TEMP  
   )  
 BEGIN  
  SET @MinId = 1  
  SET @MaxId = (  
    SELECT MAX(Id)  
    FROM #TEMP  
    )  
  
  WHILE (@MinId <= @MaxId)  
  BEGIN  
     
   SET @Email = (SELECT Email FROM #TEMP WHERE Id = @MinId)  
  
   IF NOT EXISTS(SELECT 1 FROM Appuser WHERE Email = @Email)  
   BEGIN  
   INSERT INTO Appuser (  
    Email  
    ,Firstname  
    ,Lastname  
    ,[Password]
    ,DAtecreated  
    ,AuthenticationToken  
    ,Active  
    ,Leadroutingenabled  
    ,IdnotificationPreference  
    ,DAteupdated  
    )  
   SELECT Email  
    ,Firstname  
    ,Lastname  
    ,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'DE@123'), 2))
    ,GETDATE()  
    ,NEWID()  
    ,'Y'  
    ,'Y'  
    ,1  
    ,GETDATE()  
   FROM #TEMP  
   WHERE Id = @MinId    
   SET @IdAppuser = SCOPE_IDENTITY()  

   SELECT @AccountHierarchy = AccountHierarchy,@IdWebsite = IdWebsite FROM #TEMP WHERE Id = @MinId  

   SELECT @WebsiteAccountHierarchy=AccountHierarchy
	FROM Cache_Websites_AccountHierarchy
	Where IdWebsite=@IdWebsite

  
   INSERT INTO AppUser_Contexts (  
    IdAppuser  
    ,IdAccountgroup  
    ,IdAccount  
    ,IdAgent  
    ,Name  
	,AccountHierarchy
    ,RecordType
	,IsDefault
	,IsActive
    )  
   SELECT @IdAppuser  
    ,IdAccountgroup  
    ,IdAccount  
    ,IdAgent  
    ,'Default Agent'  
	,AccountHierarchy
    ,2
	,1
	,1
	FROM #TEMP  
   WHERE Id = @MinId  
  
   INSERT INTO AppUser_Context_Roles (  
    IdAppuserContext  
    ,IdRole  
    )  
   SELECT IdAppuserContext  
    ,22  
   FROM AppUser_Contexts  
   WHERE IdAppUser = @IdAppuser 
   
   INSERT INTO AppUser_Contexts_Accounts (
		IdAppUserContext
		,IdAccountGroup
		,IdAccount
		,AccountHierarchy
		)
	SELECT IdAppUserContext
		,IdAccountGroup
		,IdAccount
		,@AccountHierarchy
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUser
	UNION
	SELECT IdAppUserContext
		,IdAccountGroup
		,IdAccount
		,@WebsiteAccountHierarchy
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUser
	
	INSERT INTO UserActivateDeactivateLogs (
			IdAppuser
			,Active
			,LoggedDate
			)
		SELECT @IdAppuser
			,'Y'
			,GETDATE()
  
   INSERT INTO Configuration_ContactStatus_AppUser(IdContactStatus, IdAppUser)  
   SELECT 10,@IdAppuser  
   UNION ALL  
   SELECT 30,@IdAppuser  
   UNION ALL  
   SELECT 40,@IdAppuser  
   UNION ALL  
   SELECT 50,@IdAppuser  
   UNION ALL  
   SELECT 60,@IdAppuser  
   UNION ALL  
   SELECT 91,@IdAppuser  
   UNION ALL  
   SELECT 92,@IdAppuser  
   UNION ALL  
   SELECT 93,@IdAppuser  
  
   END     
  
   SET @MinId = @MinId + 1  
  
  END  
 END  
END
GO

GRANT EXEC ON usp_Refresh_DENewAgent TO crm
GO