SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_KUPER_GetCompanyLeadSalesPipelineValuation] --10,1582,'','2017-08-01','2017-08-17' 
	    @IdAccountGroup INT,
		@IdAccount INT,
		@IdAppUserContext INT,
		@StartDate DATETIME,
		@EndDate DATETIME

AS
BEGIN
	-----------------------------------------------------------
	-- Get Idaccount and Idaccountgroup
	-----------------------------------------------------------	

	SELECT @Idaccount = IdAccountPrimary, @idaccountgroup = IdAccountGroup
	FROM Cache_ParentAccounts 
	WHERE IdAccount = @Idaccount AND IdAccountGroup = @Idaccountgroup

	-----------------------------------------------------------
	-- Get Idrecord FROM '180-l-596-21298957' to '596-21298957'
	-----------------------------------------------------------	
	SELECT ISNULL(A.FirstName,'')+' '+ISNULL(A.LastName,'') AS Name, A.DateCreated, B.IdLead, B.IdLeadStatus, A.IdAccount, A.IdAccountGroup,A.IdContact INTO #Table1
	FROM Contact A
	INNER JOIN Lead B
	ON A.idcontact = B.Idcontact
	WHERE B.IdLeadStatus IN (20,30,40) 
	  AND A.Active = 1
	  AND B.IdLeadStatus <> '-10'
	  AND A.IdAccount = @Idaccount  
	  AND A.IdAccountGroup = @Idaccountgroup 
	  AND  A.DateCreated >= @StartDate
	  AND A.DateCreated < @EndDate
	  AND b.LeadFlag='Company Lead'
	  

  SELECT * INTO #Table2	 
  FROM
  ( 
  SELECT Idrecord = SUBSTRING(RTRIM(LTRIM(C.idrecord)),CHARINDEX('-',(RTRIM(LTRIM(C.idrecord))))+3,(LEN(RTRIM(LTRIM(C.idrecord)))-(CHARINDEX('-',(RTRIM(LTRIM(C.idrecord))))+2))), 
         --C.idrecord AS LeadIdrecord, 
         D.price,
         E.IdAccount,
         C.Idlead,
         E.idaccountgroup,
         C.DateCreated,
         ROW_NUMBER () OVER(PARTITION BY C.Idlead ORDER BY C.DateCreated) AS CNT1  
  FROM #Table1 E
  INNER JOIN CRM.dbo.LeadRecordAssociation C
  ON E.Idlead = C.IdLead
  LEFT JOIN [CRM_Listings].dbo.Kuper_IdListingPrice D
  ON SUBSTRING(RTRIM(LTRIM(C.idrecord)),CHARINDEX('-',(RTRIM(LTRIM(C.idrecord))))+3,(LEN(RTRIM(LTRIM(C.idrecord)))-(CHARINDEX('-',(RTRIM(LTRIM(C.idrecord))))+2))) = D.idlisting
  GROUP BY SUBSTRING(RTRIM(LTRIM(C.idrecord)),CHARINDEX('-',(RTRIM(LTRIM(C.idrecord))))+3,(LEN(RTRIM(LTRIM(C.idrecord)))-(CHARINDEX('-',(RTRIM(LTRIM(C.idrecord))))+2))), 
           --C.idrecord, 
		   D.price,
           E.IdAccount,
           C.Idlead,
           E.idaccountgroup,
           C.DateCreated
   )Kuper_IdListingPrice_CNT
   WHERE CNT1 = 1
  
  SELECT * INTO #Table3
  FROM 
  (
  SELECT 
		IdLead,
		Comments,
		ActivityType,
		DateCreated,
		ROW_NUMBER() OVER(PARTITION BY idlead ORDER BY DateCreated DESC) AS CNT
  FROM LeadActivity
  WHERE idlead IN (SELECT idlead FROM #Table2)
  ) LeadActivity_CNT
  WHERE CNT = 1  
  
    -----------------------------------------------------------
	-- Get Company Lead 
	-----------------------------------------------------------	
    
   
    SELECT CONVERT(VARCHAR(10),A.DateCreated,120) AS [Date Created],
           '<a target="_blank" href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(A.Idlead,''))+'">'+ISNULL(A.Name,'')+'</a>' as [Client Name],
           [Lead Status] = CASE WHEN A.IdLeadStatus = 20 THEN 'Engaged'
                                WHEN A.IdLeadStatus = 30 THEN 'Hot'
                                WHEN A.IdLeadStatus = 40 THEN 'Warm' 
                           ELSE '' END,
          [Last Activity]=  ISNULL(CONVERT(VARCHAR(10),H.datecreated,120),'')+' '+ISNULL(E.Description,'') +' '+ISNULL(H.comments,''),                           
          [TOTAL_Valuation]    =  CASE WHEN   A.IdLeadStatus = 20    THEN ((ISNULL(D.Price,0)/100)*30)
								 WHEN   A.IdLeadStatus = 30    THEN ((ISNULL(D.Price,0)/100)*100) 
								 WHEN   A.IdLeadStatus = 40    THEN ((ISNULL(D.Price,0)/100)*60) 
							ELSE   ISNULL(D.Price,'') END
							
    FROM #Table1 A
    INNER JOIN #Table2 D
    ON A.IdLead= D.IdLead AND A.IdAccount = D.IdAccount AND A.Idaccountgroup = D.Idaccountgroup
    LEFT JOIN #Table3 H
    ON A.IdLead = H.IdLead AND H.IdLead = D.IdLead
    LEFT JOIN ActivityType E
    ON H.ActivityType = E.ActivityType
   -- GROUP BY A.DateCreated, 
   --          A.Idlead, 
   --          A.Name, 
   --          A.IdLeadStatus,
   --          E.Description,
   --          H.comments,
   --CASE WHEN   A.IdLeadStatus = 10   THEN ((ISNULL(D.Price,0)/100)*30)
   --     WHEN   A.IdLeadStatus = 30   THEN ((ISNULL(D.Price,0)/100)*100) 
   --     WHEN   A.IdLeadStatus = 40   THEN ((ISNULL(D.Price,0)/100)*60) 
   --     ELSE   ISNULL(D.Price,'') END

    
END
GO

GRANT EXEC
	ON [dbo].usp_Report_KUPER_GetCompanyLeadSalesPipelineValuation
	TO [crm]





