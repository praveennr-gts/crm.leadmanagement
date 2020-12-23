SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_SundayOpenTraffic] --10,601,'','2016-01-01','2017-07-05'
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate Datetime,
	@EndDate Datetime
AS
BEGIN

	--------------------------------------------------------------------
	-- Clean Dates
	--------------------------------------------------------------------

	IF @StartDate = @EndDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END
	
	------------------------------------------------------------------
		DECLARE @IdWebsite INT
	
		-------------------GET IdWebsite------------------------------
		
		SELECT @IdWebsite = IdWebsite
			FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup 
			AND IdAccount = @IdAccount
			
		
		-------------------Get The Data Based ON User DateWise------------------------------------
		
		CREATE TABLE #TEMP(Id INT Identity,  StartDate DATETIME,  Comments VARCHAR(MAX), IdRecord VARCHAR(300), Title VARCHAR(MAX), AgentName VARCHAR(300))	
			
		INSERT INTO #TEMP(Startdate,Comments,IdRecord,Title,AgentName)
		SELECT DISTINCT MIN(G.StartDate),ISNULL(F.Comments,''),ISNULL(C.IdRecord,''),ISNULL(D.Title,''),ISNULL(E.AgentNameFirst,'')+''+ISNULL(E.AgentNameLast,'')
		FROM Contact A
		INNER JOIN Lead B
		ON A.IdContact = B.IdContact
		INNER JOIN LeadActivity F
		ON B.IdLead = F.IdLead
		INNER JOIN LeadRecordAssociation C
		ON B.IdLead = C.IdLead
		INNER JOIN RecordLookup D
		ON C.IdRecord = D.IdRecord
		LEFT JOIN Cache_Agent E
		ON A.IdAgent = E.IdAgent AND E.IdWebsite = 479
		INNER JOIN Listing_ShowingEvent G
		ON D.IdRecord = G.IdListing
		WHERE a.IdAccountGroup = @IdAccountGroup
		AND (a.IdAccount = @IdAccount OR @IdAccount = 0)
		AND G.StartDate>= @StartDate
		AND G.StartDate< @EndDate
		AND a.Active = 1
		AND B.IdLeadType = 65
		AND G.IdShowingEventType=20
		GROUP BY ISNULL(F.Comments,''),ISNULL(C.IdRecord,''),ISNULL(D.Title,''),ISNULL(E.AgentNameFirst,'')+''+ISNULL(E.AgentNameLast,'')
		ORDER BY ISNULL(C.IdRecord,'')
		
		
		---------------Stored IdRecords only into the Temp Table----------------------------------
		
		CREATE TABLE #TEMP1 (Id INT Identity, IdRecord VARCHAR(300))
		
		INSERT INTO #TEMP1
		SELECT DISTINCT IdRecord
		FROM #TEMP
		
		CREATE TABLE #TEMP3([Open House Date] DATETIME, AgentName VARCHAR(300), [Property Address] VARCHAR(MAX), IdRecord VARCHAR(300), [TotalLeads] VARCHAR(100), [Notes] VARCHAR(MAX))
		
		---------------Looping Condition via Getting Data-------------------------------------
		
		DECLARE @Min INT, @Max INT, @IdRecords VARCHAR(300), @CountofLeads INT
		
		SET @Min = 1
		
		SET @Max = (SELECT MAX(Id) FROM #TEMP1)
		
		WHILE(@Min<=@Max)
		BEGIN
		
			SET @IdRecords = (SELECT IdRecord FROM #TEMP1 WHERE Id = @Min)	
			
			CREATE TABLE #TEMP2(Id INT Identity,Comments VARCHAR(MAX))
			
			TRUNCATE TABLE #TEMP2
			
			INSERT INTO #TEMP2
			SELECT Comments FROM #TEMP
			WHERE IdRecord = @IdRecords
			
			DELETE FROM #TEMP2 WHERE Comments = ''
			
			SET @CountofLeads = (SELECT COUNT(*) FROM #TEMP WHERE IdRecord = @IdRecords)
			
			
			INSERT INTO #TEMP3([Open House Date], AgentName,[Property Address],IdRecord)
			SELECT DISTINCT StartDate, AgentName, Title,@IdRecords
			FROM #TEMP
			WHERE IdRecord = @IdRecords
			
			Update #TEMP3 SET [TotalLeads] = @CountofLeads WHERE IdRecord = @IdRecords
			
			Update #TEMP3 SET [Notes] = STUFF((SELECT DISTINCT ','+ Comments
			FROM #TEMP2 FOR XML PATH('')),1,1,'')
			WHERE IdRecord = @IdRecords
			
			
			SET @Min = @Min+1
		END	
			
		
		------------------Final Results------------------------------------	
			
		SELECT DISTINCT
		
			[Open House Date],
			[AgentName],
			'' as [Property Address],
			[TotalLeads],
			[Notes]
			
		FROM #TEMP3	
		
	
END	
GO

GRANT EXEC ON usp_Report_SundayOpenTraffic
TO CRM