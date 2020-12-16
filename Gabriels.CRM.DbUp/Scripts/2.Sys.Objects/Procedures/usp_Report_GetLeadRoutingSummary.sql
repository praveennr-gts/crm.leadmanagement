SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetLeadRoutingSummary') IS NOT NULL
	DROP PROCEDURE usp_Report_GetLeadRoutingSummary
GO

CREATE PROCEDURE [dbo].[usp_Report_GetLeadRoutingSummary]
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@Startdate datetime,
	@Enddate datetime
AS
BEGIN

	DECLARE @AccountHierarchy NVARCHAR(200)


	--------------------------------------------------------
	-- Clean Dates
	--------------------------------------------------------

	IF @StartDate = @EndDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END

	Select @AccountHierarchy = AccountHierarchy
	From AppUser_Contexts WITH(NOLOCK)
	Where IdAppuserContext=@IdUser


	-------------------------------Lead Routing Details-----------------------------------------------
	CREATE TABLE #ClaimRateReport_Lead (Idno INT IDENTITY(1,1),  IdLead INT,LeadTypeName VARCHAR(100), IdAgent VARCHAR(50), StartRouted_Time DateTime,EndRouted_Time DateTime)


	INSERT INTO #ClaimRateReport_Lead
				SELECT DISTINCT  b.IdLead, d.name,c.LatestNotifiedAgent, MIN(c.LastActivated), MAX(c.LastActivated)
					FROM dbo.Archive_LeadRouting c WITH (NOLOCK)
						INNER JOIN dbo.Lead b WITH (NOLOCK)
							ON c.IdLead=b.IdLead
						INNER JOIN dbo.Contact a WITH (NOLOCK)
							ON b.IdContact=a.IdContact
						INNER JOIN 	LeadType d WITH (NOLOCK)
					ON b.IdLeadType = d.IdLeadType
				WHERE a.IdAccountGroup=	@IdAccountgroup
					AND (a.IdAccount= @IdAccount OR @IdAccount=0 OR a.AccountHierarchy LIKE @AccountHierarchy+'%')
				GROUP BY b.IdLead,d.name,c.LatestNotifiedAgent
				HAVING MIN(c.LastActivated)>= @Startdate AND MAX(c.LastActivated)<= @Enddate
			
					
	-----------------------Leads Claimed and Routed Details-----------------------------------------------------------------
			
	
	CREATE TABLE #ClaimRateReport_LeadSource ([Lead Source] VARCHAR(200), [# of Leads Routed] DECIMAL, [# of Leads Claimed] DECIMAL, [% Claimed] DECIMAL(5,2))
	
	INSERT INTO #ClaimRateReport_LeadSource
	SELECT distinct LeadTypeName,0,0,0
	FROM #ClaimRateReport_Lead a

	
	--------------------Update the Claimed Rate------------------------------------
	
	DECLARE @Mina INT=0,
			@Maxa INT=0
	
		SELECT @Mina=MIN(Idno),@Maxa=max(Idno) FROM #ClaimRateReport_Lead
	
		WHILE @Mina<=@Maxa
		BEGIN
		
	
	UPDATE a SET a.[# of Leads Routed]=a.[# of Leads Routed]+1
			FROM #ClaimRateReport_LeadSource a
				INNER JOIN #ClaimRateReport_Lead c
					ON a.[Lead Source]=c.LeadTypeName
			WHERE c.Idno= @Mina
			
			
			
	UPDATE a SET a.[# of Leads Claimed]=a.[# of Leads Claimed]+1
		FROM #ClaimRateReport_LeadSource a
			INNER JOIN #ClaimRateReport_Lead c
				ON a.[Lead Source]=c.LeadTypeName
			INNER JOIN dbo.LeadActivity d WITH (NOLOCK)
				ON c.IdLead=d.IdLead
					AND c.IdAgent=d.IdAgent
		WHERE c.Idno= @Mina
				AND d.ActivityType=1 and d.Comments='Automated Lead Routing'
				AND convert(varchar(16),d.datecreated,120)>=convert(varchar(16),c.StartRouted_Time,120) 
				AND convert(varchar(16),d.datecreated,120)<=convert(varchar(16),c.EndRouted_Time,120)	
				
		SET @Mina=@Mina+1

	END		

		-----------------------Return the LeadRoutingSummary-----------------------------
	
	SELECT 
			[Lead Source],
			[# of Leads Routed] as [Total Lead Routed],
			[# of Leads Claimed] as [Total Lead Claimed],
			Convert(VARCHAR(10),cast([# of Leads Claimed]*100/[# of Leads Routed] as numeric(5,1)))+' %' as [% Claim Rate]
		FROM 	#ClaimRateReport_LeadSource	
		
END		


GO
GRANT EXECUTE ON [dbo].[usp_Report_GetLeadRoutingSummary] TO [crm]
GO