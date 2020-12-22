SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetMyPortfolioUsers_GolfLifeStyle]
    @IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate date,
	@EndDate Date
AS
BEGIN

	--------------------------------------------------------
	-- Clean Dates
	--------------------------------------------------------

	IF @EndDate <= @StartDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END

	--------------------------------------------------------
	-- Get Idwebsite
	--------------------------------------------------------
     DECLARE @Idwebsite INT
     
     SELECT @Idwebsite = Idwebsite FROM Cache_ParentAccounts WHERE IdAccount = @IdAccount AND IdAccountGroup = @IdAccountGroup

	--------------------------------------------------------
	-- Create Temp Tables
	--------------------------------------------------------
   
   CREATE TABLE #MyPortfolioUsers  
    (
    UserName VARCHAR(300), 
    Email VARCHAR(300), 
    IdListing VARCHAR(300), 
    ListingTitle VARCHAR(MAX), 
    DateCreated Datetime 
    )
   
   	--------------------------------------------------------
	-- GetMyPortfolioUsers_GolfLifeStyle
	--------------------------------------------------------
    
    IF (@Idwebsite = 180)
    
    BEGIN 
		   INSERT INTO #MyPortfolioUsers 
		   ( 
				 UserName, Email, IdListing, ListingTitle, DateCreated
		   )
		   SELECT 
				  AgentName  = ISNULL(B.Name,''),
				  Email      = ISNULL(B.EMail,''),
				  IdListing  = ISNULL(CONVERT(VARCHAR(50),A.callString),''),
				  Title      = ISNULL(A.Title,''),
				  DateCreated = ISNULL(A.DateCreated,'')
		   FROM dbo.vw_Personalization_Saved_Searches_Listings	A
		   INNER JOIN Cache_MyPortfolio B
		   ON A.IdUser = B.IdUser
		   WHERE A.Title Like '%Golf%'  AND A.Idwebsite = 180 AND  A.DateCreated >= @StartDate AND A.DateCreated < @EndDate
		   


		   
			 INSERT INTO #MyPortfolioUsers 
			 ( 
					 UserName, Email, IdListing, ListingTitle, DateCreated
			 )
			 SELECT 
					  AgentName  = ISNULL(D.Name,''),
					  Email      = ISNULL(D.EMail,''), 
					  C.IdListing,
					  C.Title,
					  C.DateCreated
			 FROM (SELECT   
					  IdUser     = A.IdUser,
					  IdListing  = ISNULL(B.IdRecord,''),
					  Title      = ISNULL(B.Title,''),
					  DateCreated = ISNULL(A.Reportdate,'')
			 FROM   Cache_MyPortfolio_ListingImpression A
			 INNER JOIN RecordLookup B
			 ON A.idlisting = SUBSTRING(B.IdRecord,CHARINDEX('l',B.IdRecord)+2,(LEN(B.IdRecord)-CHARINDEX('l',B.IdRecord)+2))
			 WHERE B.Title Like '%Golf%')C
			 LEFT JOIN Cache_MyPortfolio D
			 ON C.IdUser = D.IdUser
			 WHERE D.Idwebsite = 180 AND  C.DateCreated >= @StartDate AND C.DateCreated < @EndDate
			
	END
		     
     
    --------------------------------------------------------
	-- Return MyPortfolioUsers_GolfLifeStyle
	--------------------------------------------------------
     
     
     SELECT 
		 UserName, 
		 Email, 
		 IdListing, 
		 ListingTitle, 
		 DateCreated 
     FROM #MyPortfolioUsers
	 ORDER by DateCreated   

END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetMyPortfolioUsers_GolfLifeStyle
	TO [crm]


