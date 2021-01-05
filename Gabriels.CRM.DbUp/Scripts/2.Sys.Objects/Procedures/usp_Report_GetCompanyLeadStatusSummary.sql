SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetCompanyLeadStatusSummary] 
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate DATETIME,
	@EndDate DATETIME,
	@IdLeadType INT = 0,
	@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @AgentFlag BIT = 0

	IF EXISTS(SELECT TOP 1 1 FROM @IdAgent)
	SET @AgentFlag = 1

	IF @StartDate = @EndDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END
---Temp Result Table
	CREATE TABLE #TempLeadStatus(LeadType varchar(200),[TOTAL_New] int,[TOTAL_Engaged] int,[TOTAL_Contacted] int,
[TOTAL_Hot] int,[TOTAL_Warm] int,[TOTAL_Cold] int,[TOTAL_Closed] int,[TOTAL_New - Verified] int,
[TOTAL_Dead] int,[TOTAL_Deleted] int,[TOTAL_Assigned] int,[TOTAL_Assigned - Not Listed] int,
[TOTAL_Listed] int,[TOTAL_Under Contract] int,[TOTAL_Released] int,[TOTAL_Bad] int,
[TOTAL_Nuture] int,[TOTAL_Lost] int,[TOTAL_WOA] int,[TOTAL_Bogus] INT,[TOTAL_Total] int)

INSERT INTO #TempLeadStatus
SELECT	LeadType		= CASE WHEN c.Name='WEB' AND @IdAccountGroup=10  AND  a.IdWebsite = 180 THEN 'SothebysRealty.com'
								   WHEN c.Name='WEB' AND @IdAccountGroup=10  AND a.IdWebsite = 452 THEN CAST(e.WebsiteName as VARCHAR)+' Website'	
								   WHEN c.Name='WEB' AND @IdAccountGroup=10  AND a.IdWebsite NOT IN (452,180,0) THEN 'SIR Affiliate Network'
							       WHEN c.Name='WEB' AND @IdAccountGroup<>10 THEN d.WebsiteName+' Website'
							       ELSE c.Name
							       END,
		[TOTAL_New]						= SUM(CASE a.IdLeadStatus WHEN 10 THEN 1 ELSE 0 END),
		[TOTAL_Engaged]					= SUM(CASE a.IdLeadStatus WHEN 20 THEN 1 ELSE 0 END),
		[TOTAL_Contacted]				= SUM(CASE a.IdLeadStatus WHEN 21 THEN 1 ELSE 0 END),
		[TOTAL_Hot]						= SUM(CASE a.IdLeadStatus WHEN 30 THEN 1 ELSE 0 END),
		[TOTAL_Warm]					= SUM(CASE a.IdLeadStatus WHEN 40 THEN 1 ELSE 0 END),
		[TOTAL_Cold]					= SUM(CASE a.IdLeadStatus WHEN 50 THEN 1 ELSE 0 END),
		[TOTAL_Closed]					= SUM(CASE a.IdLeadStatus WHEN 60 THEN 1 ELSE 0 END),
		[TOTAL_New - Verified]			= SUM(CASE a.IdLeadStatus WHEN 80 THEN 1 ELSE 0 END),
		[TOTAL_Dead]					= SUM(CASE a.IdLeadStatus WHEN 90 THEN 1 ELSE 0 END),
		[TOTAL_Deleted]					= SUM(CASE a.IdLeadStatus WHEN 200 THEN 1 ELSE 0 END),
		[TOTAL_Assigned]				= SUM(CASE a.IdLeadStatus WHEN 300 THEN 1 ELSE 0 END),
		[TOTAL_Assigned - Not Listed]	= SUM(CASE a.IdLeadStatus WHEN 310 THEN 1 ELSE 0 END),
		[TOTAL_Listed]					= SUM(CASE a.IdLeadStatus WHEN 320 THEN 1 ELSE 0 END),
		[TOTAL_Under Contract]			= SUM(CASE a.IdLeadStatus WHEN 330 THEN 1 ELSE 0 END),
		[TOTAL_Released]				= SUM(CASE a.IdLeadStatus WHEN 340 THEN 1 ELSE 0 END),
		[TOTAL_Bad]						= SUM(CASE a.IdLeadStatus WHEN 400 THEN 1 ELSE 0 END),
		[TOTAL_Nuture]					= SUM(CASE a.IdLeadStatus WHEN 410 THEN 1 ELSE 0 END),
		[TOTAL_Lost]					= SUM(CASE a.IdLeadStatus WHEN 420 THEN 1 ELSE 0 END),
		[TOTAL_WOA]						= SUM(CASE a.IdLeadStatus WHEN 500 THEN 1 ELSE 0 END),
		[TOTAL_Bogus]					= SUM(CASE a.IdLeadStatus WHEN 700 THEN 1 ELSE 0 END),
		[TOTAL_Total]					= SUM(1)
	FROM dbo.Lead a WITH (NOLOCK)
		INNER JOIN dbo.Contact b WITH (NOLOCK)
			ON a.IdContact = b.IdContact
		INNER JOIN dbo.LeadType c WITH (NOLOCK)
			ON a.IdLeadType = c.IdLeadType
		INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK)
			ON b.IdAccountGroup=d.IdAccountGroup
			AND b.IdAccount=d.IdAccount
		LEFT JOIN dbo.vw_Admin_Website e WITH (NOLOCK)
			ON d.IdWebsite = e.IdWebSite
		LEFT JOIN @IdAgent T ON b.IdAgent = T.Value
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND (b.IdAccount = @IdAccount OR @IdAccount=0)
		AND (b.DateCreated BETWEEN @StartDate AND @EndDate)
		AND a.IdLeadType = (CASE @IdLeadType WHEN 0 THEN a.IdLeadType ELSE @IdLeadType END)
		AND b.Active=1
		AND (@AgentFlag = 0 OR T.Value IS NOT NULL)
		AND a.IdLeadStatus NOT IN(10010,-10)
		AND a.LeadFlag = 'Company Lead'
		AND c.IdLeadType <> 1070
	GROUP BY c.IdLeadType, CASE WHEN c.Name='WEB' AND @IdAccountGroup=10  AND  a.IdWebsite = 180 THEN 'SothebysRealty.com'
								   WHEN c.Name='WEB' AND @IdAccountGroup=10  AND a.IdWebsite = 452 THEN CAST(e.WebsiteName as VARCHAR)+' Website'	
								   WHEN c.Name='WEB' AND @IdAccountGroup=10 AND a.IdWebsite NOT IN (452,180,0) THEN 'SIR Affiliate Network'
							       WHEN c.Name='WEB' AND @IdAccountGroup<>10 THEN d.WebsiteName+' Website'
							       ELSE c.Name
							       END
	ORDER BY CASE WHEN c.Name='WEB' AND @IdAccountGroup=10  AND  a.IdWebsite = 180 THEN 'SothebysRealty.com'
								   WHEN c.Name='WEB' AND @IdAccountGroup=10  AND a.IdWebsite = 452 THEN CAST(e.WebsiteName as VARCHAR)+' Website'	
								   WHEN c.Name='WEB' AND @IdAccountGroup=10 AND a.IdWebsite NOT IN (452,180,0) THEN 'SIR Affiliate Network'
							       WHEN c.Name='WEB' AND @IdAccountGroup<>10 THEN d.WebsiteName+' Website'
							       ELSE c.Name
							       END

---Temp Table to get the available lead status for the site
CREATE TABLE #TempStatus(IdLeadStatus int,Name Varchar(200))

Insert into #TempStatus exec  usp_Configuration_LeadStatus @IdAccount,@IdAccountGroup

ALTER TABLE #TempStatus ADD Updated_Name Varchar(200) 
UPDATE #TempStatus set Updated_Name='TOTAL_'+name

---Temp Table to get all the Lead Status
CREATE TABLE #TempAvailableStatus(Updated_Status VARCHAR(200))
INSERT INTO #TempAvailableStatus select 'TOTAL_'+NAME from LeadStatus where IdLeadStatus in(10,20,30,40,50,60,80,200,90,21,300,310,320,330,340,400,410,420,500)

---Temp Table to get the Lead Status column that are to be removed from the Temp Result Table
CREATE TABLE #TempRemoveStatus(ID  int IDENTITY(1,1),Updated_Status VARCHAR(200))
INSERT INTO #TempRemoveStatus SELECT Updated_Status from #TempAvailableStatus where Updated_Status not in(select Updated_Name from #TempStatus)

DECLARE @Id_No INT,
		@Columnname nvarchar(500),
		@Sql nvarchar(500)

SELECT  @Id_No=  MIN(ID) from #TempRemoveStatus

SELECT @Columnname='['+Updated_Status+']' from #TempRemoveStatus WHERE id=@Id_No

WHILE (SELECT MAX(ID) FROM #TempRemoveStatus)>@Id_No
BEGIN
SET @Id_No=@Id_No+1
SELECT @Columnname=@Columnname+',['+Updated_Status+']' from #TempRemoveStatus WHERE id=@Id_No
END

---To Remove unwanted lead status from the result
set @SQL='alter table #TempLeadStatus drop column '+@Columnname

exec sp_executesql  @SQL

--To display the report
SELECT * FROM #TempLeadStatus 
WHERE LeadType<>''
ORDER BY [TOTAL_Total] DESC

END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetCompanyLeadStatusSummary
	TO [crm]


