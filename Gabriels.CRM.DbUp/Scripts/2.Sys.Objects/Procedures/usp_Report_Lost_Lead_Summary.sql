SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_Lost_Lead_Summary] @IdAccountGroup INT  
 ,@IdAccount INT  
 ,@IdAppUserContext INT  
 ,@IdAgent NVARCHARTVP READONLY
 ,@StartDate DATETIME  
 ,@EndDate DATETIME  
AS  
BEGIN  

DECLARE @AgentFlag BIT = 0

IF EXISTS(SELECT TOP 1 1 FROM @IdAgent)
SET @AgentFlag = 1

 SELECT *  
 INTO #TempTable1  
 FROM (  
  SELECT ISNULL(c.FirstName,'')+' '+ISNULL(c.LastName,'') AS ClientName  
   ,d.Name AS LeadType  
   ,a.DateCreated  
   ,e.[Description] AS ActivityType  
   ,c.DateCreated AS [Date Entered]  
   ,CASE   
    WHEN b.LeadFlag = 'Xcelerate CRM'  
     THEN 'Xcelerate'  
    WHEN b.LeadFlag = 'Affinity Platform'  
     THEN 'Affinity'      
    ELSE 'Both'  
    END AS LeadFlag  
   ,f.AgentNameFirst + ' ' + f.AgentNameLast AS AgentName  
   ,C.IdAgent  
   ,a.IdLead  
   ,a.IdLeadActivity  
   ,c.IdContact  
  FROM LeadActivity a WITH (NOLOCK)  
  INNER JOIN Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead  
  INNER JOIN Contact C WITH (NOLOCK) ON b.IdContact = c.IdContact  
  LEFT JOIN LeadType d WITH (NOLOCK) ON b.IdLeadType = d.IdLeadType  
  LEFT JOIN ActivityType e WITH (NOLOCK) ON a.ActivityType = e.ActivityType  
  LEFT JOIN Cache_Agent f WITH (NOLOCK) ON C.IdAgent = f.IdAgent  
  LEFT JOIN @IdAgent T ON C.IdAgent = T.Value
  WHERE c.IdContactStatus= 100  
   AND e.ActivityType = 40     
   AND C.Active = 1  
   AND C.DateCreated >= '2018-01-01'  
   AND C.IdAgent IN (  
    SELECT IdAgent  
    FROM TeamAgentAssociation  
    WHERE IdTeam = 1  
    )  
   AND (@AgentFlag = 0 OR T.Value IS NOT NULL) 
   AND CONVERT(VARCHAR(10), a.DateCreated, 121) >= CONVERT(VARCHAR(10), @StartDate, 121)  
   AND CONVERT(VARCHAR(10), a.DateCreated, 121) <= CONVERT(VARCHAR(10), @EndDate, 121)  
  ) AS T1  
  
 IF NOT EXISTS (  
   SELECT TOP 1 1  
   FROM #TempTable1  
   )  
 BEGIN  
  SELECT '<span style=''display:block;text-align:center''>No data found</span>' Message  
  
  RETURN  
 END  
  
 CREATE TABLE #SalesAgent (  
  Id INT Identity  
  ,SalesIdAgent VARCHAR(50)  
  )  
  
 INSERT INTO #SalesAgent (SalesIdAgent)  
 SELECT IdAgent  
 FROM TeamAgentAssociation TA
 LEFT JOIN @IdAgent T ON T.Value = TA.IdAgent
 WHERE IdTeam = 1  
  AND (@AgentFlag = 0 OR T.Value IS NOT NULL)
  
 SELECT *  
 INTO #TempTable2  
 FROM (  
  SELECT max(L.IdLeadActivity) AS IdLeadActivity  
   ,L.IdLead  
  FROM LeadActivity L INNER JOIN #TempTable1 T ON L.IdLeadActivity < T.IdLeadActivity AND L.IdLead = T.IdLead  
  WHERE L.ActivityType =40  
  GROUP BY L.IdLead  
  ) AS T2  
  
   
 SELECT *  
 INTO #TempTable3  
 FROM (  
  SELECT MAX(C.DateCreated) AS DateCreated  
   ,T.IdLead FROM #TempTable1 T INNER JOIN Contact_Note C On T.IdContact = C.IdContact  
  GROUP BY T.IdLead  
  ) AS T2  
  
 CREATE TABLE #Finaltable (  
  [SalesAgent] VARCHAR(500)  
  ,[Client Name] VARCHAR(500)  
  ,[Date Entered] DATE  
  ,[Lead Type] VARCHAR(500)  
  ,[Platform] VARCHAR(100)  
  ,[Last Status] VARCHAR(500)  
  ,[Reason] VARCHAR(500)  
  ,[Lost Date] DATE  
  ,Idlead INT  
  ,IdAgent VARCHAR(50)   
  ,IdContact INT  
  )  
  
 CREATE TABLE #Final (  
  [SalesAgent] VARCHAR(500)  
  ,[Client Name] VARCHAR(500)  
  ,[Date Entered] DATE  
  ,[Lead Type] VARCHAR(500)  
  ,[Platform] VARCHAR(100)  
  ,[Last Status] VARCHAR(500)  
  ,[Reason] VARCHAR(500)  
  ,[Lost Date] DATE  
  ,Idlead INT  
  ,IdAgent VARCHAR(50)  
  ,Flag CHAR(1)  
  )  
  
 INSERT INTO #Finaltable (  
  [SalesAgent]  
  ,[Client Name]  
  ,[Date Entered]  
  ,[Lead Type]  
  ,[Platform]  
  ,Idlead  
  ,IdAgent  
  ,IdContact  
  ,[Lost Date]  
  )  
 SELECT DISTINCT AgentName  
  ,ClientName  
  ,[Date Entered]  
  ,LeadType  
  ,LeadFlag  
  ,IdLead  
  ,IdAgent  
  ,IdContact  
  ,DateCreated  
 FROM #TempTable1  
  
   
 UPDATE a  
 SET a.[Reason] = c.Note    
 FROM #Finaltable a  
 INNER JOIN #TempTable3 b ON a.idlead = b.idlead  
 INNER JOIN Contact_Note c ON a.IdContact = c.IdContact and b.DateCreated = C.DateCreated  
  
  
 UPDATE a  
 SET a.[Last Status] = C.Comments  
 FROM #Finaltable a  
 INNER JOIN #TempTable2 b ON a.idlead = b.idlead  
 INNER JOIN LeadActivity C ON C.IdLeadActivity = b.IdLeadActivity  
  
  
 --SELECT * INTO Finaltable_Lost FROM #Finaltable  
  
 DECLARE @MinId INT  
  ,@MaxId INT  
  ,@Final_IdAgent VARCHAR(50)  
  ,@AgentName VARCHAR(300)  
  
 SET @MinId = 1  
 SET @MaxId = (  
   SELECT MAX(Id)  
   FROM #SalesAgent  
   )  
  
 WHILE (@MinId <= @MaxId)  
 BEGIN  
  SET @Final_IdAgent = (  
    SELECT SalesIdAgent  
    FROM #SalesAgent  
    WHERE Id = @MinId  
    )  
  SET @AgentName = (  
    SELECT TOP 1 [SalesAgent]  
    FROM #Finaltable  
    WHERE IdAgent = @Final_IdAgent  
    )  
  
  IF (ISNULL(@AgentName, '') <> '')  
  BEGIN  
   INSERT INTO #Final (SalesAgent,Flag)  
   SELECT '<div style="font-weight:bold;" > ' + @AgentName + ' </div>','M'  
  END  
  
  INSERT INTO #Final (  
   [SalesAgent]  
   ,[Date Entered]  
   ,[Lead Type]  
   ,[Last Status]  
   ,[Reason]  
   ,[Lost Date]  
   ,[Platform]  
   )  
  SELECT [Client Name]  
   ,[Date Entered]  
   ,[Lead Type]  
   ,ISNULL([Last Status],'New')  
   ,[Reason]  
   ,[Lost Date]  
   ,[Platform]  
  FROM #Finaltable  
  WHERE IdAgent = @Final_IdAgent  
  
  /*INSERT INTO #Final (  
   [SalesAgent]  
   ,[Date Entered]  
   ,[Lead Type]  
   ,[Last Status]  
   ,[Reason]  
   ,[Lost Date]  
   ,[Platform]  
   )  
  SELECT ''  
   ,''  
   ,''  
   ,''  
   ,''  
   ,''  
   ,''*/  
  
  SET @MinId = @MinId + 1  
 END  
  
 SELECT ISNULL(('<div style="text-align: center" > ' + [SalesAgent] + ' </div>'), '') '   '  
  ,('<div style="text-align: center" > ' + REPLACE(REPLACE(CONVERT(VARCHAR(10), [Date Entered], 101), '1900-01-01', ''), '01/01/1900', '') + ' </div>') [Date Entered]  
  ,ISNULL(('<div style="text-align: center" > ' + [Lead Type] + ' </div>'), '') [Lead Type]  
  ,ISNULL(('<div style="text-align: center" > ' + [Platform] + ' </div>'), '') [Platform]  
  ,ISNULL(('<div style="text-align: center" > ' + [Last Status] + ' </div>'), '') [Last Status]  
  ,ISNULL(('<div style="text-align: center" > ' + [Reason] + ' </div>'), '') [Reason]  
  ,('<div style="text-align: center" > ' + REPLACE(REPLACE(CONVERT(VARCHAR(10), [Lost Date], 101), '1900-01-01', ''), '01/01/1900', '') + ' </div>') [Lost Date]     
 FROM #Final ORDER BY Flag DESC, [Date Entered] DESC  
END
GO

GRANT EXEC ON [usp_Report_Lost_Lead_Summary]
TO CRM