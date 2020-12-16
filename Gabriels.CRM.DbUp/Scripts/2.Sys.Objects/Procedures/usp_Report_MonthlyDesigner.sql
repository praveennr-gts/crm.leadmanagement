SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_MonthlyDesigner]--10,948,1,'2018-01-01','2018-06-01',NULL,NULL
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT=NULL,
	@StartDate DATETIME=NULL,
	@EndDate DATETIME=NULL,
	@IdDesigner INT=NULL,
	@IdProjectStatus INT=NULL
AS
BEGIN

		SELECT distinct G1.FirstName as 'Designer''s First Name'
		,G1.LastName as 'Designer''s Last Name'
		,Convert(varchar,Convert(date,b.DateCreated)) as 'Date',		
		'<a target="_blank" href="https://breeze.atlantafinehomes.com/ProjectDetail/'+CONVERT(VARCHAR(20),ISNULL(b.IdTask,''))+'">'+ISNULL(b.Title,'')+'</a>'
		 as [Package Name], 
		CASE WHEN (b.Title like '%Enhanced%') THEN 69.00+ISNULL(f.Price,0)
			 WHEN (b.Title like '%Estate%') THEN 149.00+ISNULL(f.Price,0)
			 WHEN (b.Title like '%Essential%') THEN 49.00+ISNULL(f.Price,0)
			 ELSE 0.00+ISNULL(f.Price,0) END as [Package cost],	
		---f.Price as 'Add-on cost',	  
		G.FirstName+' '+G.LastName  AS 'Agent Name',
		'Yes' as Billable ,		
		CASE WHEN (G.IdAccount LIKE '%913%') THEN 'Northatlanta Office'
			 WHEN (G.IdAccount LIKE '%948%') THEN 'Buckhead Office'
			 WHEN (G.IdAccount LIKE '%1486%') THEN  'Intown office'
			 WHEN (G.IdAccount LIKE '%83728%') THEN 'CoBB Office' ELSE '' END AS [Class],
		ISNULL(b.Address,'')+CASE WHEN (b.Title like '%Enhanced%') THEN ' - Enhanced PMP - '+ISNULL(G1.FirstName+' '+G1.LastName,'')
			 WHEN (b.Title like '%Estate%') THEN ' - Estate PMP - '+ISNULL(G1.FirstName+' '+G1.LastName,'')
			 ELSE  ' - Essential PMP - '+ISNULL(G1.FirstName+' '+G1.LastName,'') END as 'Notes'
		,G3.AgentNameFirst+' '+G3.AgentNameLast as 'Co-List Agent'
		,b.IdTask as [Task Id]
		,b.DateCreated as [Time Requested]
		,e.Name as [Status]
		,c.DateApplied AS [Date Completed]
		,'<a target="_blank" href="https://breeze.atlantafinehomes.com/ListingDetail/'+b.Idlisting+'">'+ISNULL(b.Address,'')+'</a>' 
		as [Listing Address]
		FROM PropertyMarketing_Designers a
		INNER JOIN Project_Tasks b
		ON a.IdAppUser = b.InitialAssignee
		LEFT JOIN Project_TransitionLog c
		ON b.IdTask = c.IdTask AND c.IdTransition = 33
		LEFT JOIN Project_TransitionTypes d
		ON c.IdTransition = d.IdTransition
		LEFT JOIN Project_TaskStatuses e
		ON e.IdStatus = b.IdStatus
		LEFT JOIN PropertyMarketing_Packages_ExtraOptions f
		ON b.Title LIKE '%' + f.Name + '%'
		LEFT JOIN [vw_AppUser_AppUserContexts] G
		ON b.Reporter = G.Idappuser
		LEFT JOIN Appuser G1
		ON a.IdAppUser = G1.Idappuser
		LEFT JOIN Log_PMP_NewListingNotification G2
		ON b.IdListing=g2.IdListing
		LEFT JOIN Cache_Agent G3
		on G2.CoIdAgentList=G3.IdAgent AND G3.IdWebsite=258
		WHERE 
		  (b.DateCreated BETWEEN @StartDate AND @EndDate)
		  AND InitialAssignee = ISNULL(@IdDesigner,InitialAssignee)
		  AND E.IdStatus = ISNULL(@IdProjectStatus,E.IdStatus)
		  AND b.Active = 1
		AND b.IdWebsite = 258
		order by b.IdTask
END		
GO
GRANT EXEC ON dbo.usp_Report_MonthlyDesigner TO crm
GO