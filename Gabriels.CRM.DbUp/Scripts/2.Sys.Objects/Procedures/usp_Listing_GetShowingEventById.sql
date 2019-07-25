SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_GetShowingEventById') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetShowingEventById
GO

CREATE PROCEDURE [dbo].[usp_Listing_GetShowingEventById]
	@IdListing VARCHAR(110)
AS
BEGIN

	DECLARE @IdWebsite INT, @IdAccountGroup INT, @IdAccount INT
	
	SET @IdWebsite = LEFT(@IdListing,3)
	
	SELECT TOP 1 @IdAccountGroup = IdAccountGroup,
		   @IdAccount = IdAccountPrimary
	FROM Cache_ParentAccounts
	WHERE IdWebsite = @IdWebsite	   	
	

	SELECT
		IdShowingEvent			= a.IdShowingEvent,
		IdListing				= a.IdListing,
		StartDate				= CASE WHEN (a.IdShowingEventType = 20 AND @IdWebsite like '%561%' AND ((CONVERT(VARCHAR(10),MONTH(StartDate),121) in (4,5,6,7,8,9,10)) 
									OR  (CONVERT(VARCHAR(10),MONTH(StartDate),121) = 3 AND CONVERT(VARCHAR(10),StartDate,121) >=  
											 CONVERT(VARCHAR(10),DATEADD(D, 5, DATEADD(D, 2, DATEADD(D, 7-DATEPART(DW, DATEADD(M, DATEDIFF(M, 0, StartDate), 0)), DATEADD(M, DATEDIFF(M, 0, StartDate), 0)))+1),121))
									
									OR  (CONVERT(VARCHAR(10),MONTH(StartDate),121) = 11 AND CONVERT(VARCHAR(10),StartDate,121) <= 
											CONVERT(VARCHAR(10),DATEADD(D, 7-DATEPART(DW, DATEADD(M, DATEDIFF(M, 0, StartDate), 0)), DATEADD(M, DATEDIFF(M, 0, StartDate), 0))+1,121))))
											
								THEN dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, a.startdate, -720) 
								
										WHEN (a.IdShowingEventType = 20 AND @IdWebsite like '%561%' AND ((CONVERT(VARCHAR(10),MONTH(StartDate),121) in (12,1,2))
										OR  (CONVERT(VARCHAR(10),MONTH(StartDate),121) = 11 AND CONVERT(VARCHAR(10),StartDate,121) >  
												CONVERT(VARCHAR(10),DATEADD(D, 7-DATEPART(DW, DATEADD(M, DATEDIFF(M, 0, StartDate), 0)), DATEADD(M, DATEDIFF(M, 0, StartDate), 0))+1,121))
												
										OR  (CONVERT(VARCHAR(10),MONTH(StartDate),121) = 3 AND CONVERT(VARCHAR(10),StartDate,121) <		
												CONVERT(VARCHAR(10),DATEADD(D, 5, DATEADD(D, 2, DATEADD(D, 7-DATEPART(DW, DATEADD(M, DATEDIFF(M, 0, StartDate), 0)), DATEADD(M, DATEDIFF(M, 0, StartDate), 0)))+1),121))))
										
								THEN dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, a.startdate, -660)
								
									ELSE a.StartDate END,
									
		EndDate					= CASE WHEN (a.IdShowingEventType = 20 AND @IdWebsite like '%561%' AND ((CONVERT(VARCHAR(10),MONTH(EndDate),121) in (4,5,6,7,8,9,10)) 
									OR  (CONVERT(VARCHAR(10),MONTH(EndDate),121) = 3 AND CONVERT(VARCHAR(10),EndDate,121) >=  
											 CONVERT(VARCHAR(10),DATEADD(D, 5, DATEADD(D, 2, DATEADD(D, 7-DATEPART(DW, DATEADD(M, DATEDIFF(M, 0, EndDate), 0)), DATEADD(M, DATEDIFF(M, 0, EndDate), 0)))+1),121))
									
									OR  (CONVERT(VARCHAR(10),MONTH(EndDate),121) = 11 AND CONVERT(VARCHAR(10),EndDate,121) <= 
											CONVERT(VARCHAR(10),DATEADD(D, 7-DATEPART(DW, DATEADD(M, DATEDIFF(M, 0, EndDate), 0)), DATEADD(M, DATEDIFF(M, 0, EndDate), 0))+1,121))))
											
								THEN dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, a.EndDate, -720) 
								
										WHEN (a.IdShowingEventType = 20 AND @IdWebsite like '%561%' AND ((CONVERT(VARCHAR(10),MONTH(EndDate),121) in (12,1,2))
										OR  (CONVERT(VARCHAR(10),MONTH(EndDate),121) = 11 AND CONVERT(VARCHAR(10),EndDate,121) >  
												CONVERT(VARCHAR(10),DATEADD(D, 7-DATEPART(DW, DATEADD(M, DATEDIFF(M, 0, EndDate), 0)), DATEADD(M, DATEDIFF(M, 0, EndDate), 0))+1,121))
												
										OR  (CONVERT(VARCHAR(10),MONTH(EndDate),121) = 3 AND CONVERT(VARCHAR(10),EndDate,121) <		
												CONVERT(VARCHAR(10),DATEADD(D, 5, DATEADD(D, 2, DATEADD(D, 7-DATEPART(DW, DATEADD(M, DATEDIFF(M, 0, EndDate), 0)), DATEADD(M, DATEDIFF(M, 0, EndDate), 0)))+1),121))))
										
								THEN dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, a.EndDate, -660)
								
									ELSE a.EndDate END,
		IdContactShowingAgent	= a.IdContactShowingAgent,
		ShowingAgentName		= ISNULL(b.FirstName+' '+b.LastName,'No Agent'),		
		ShowingAgentEmail		= ce.Email,
		ShowingAgentPhone		= cp.Phone,
		ShowingAgentCompany		= ISNULL(dbo.udf_CRM_GetExtraInfoKeyValue(ISNULL(b.ExtraInfo,''),'Company'),cc.Name),
		IdShowingStatusOption	= a.IdShowingStatusOption,
		Note					= a.Note,
		IdShowingEventType		= a.IdShowingEventType,
		Buyer					= ISNULL(a.Buyer,'') --TO BE DEPRECATED		
	FROM dbo.Listing_ShowingEvent a
		LEFT JOIN dbo.Contact b
			ON a.IdContactShowingAgent = b.IdContact
		LEFT JOIN ContactEmails ce
					ON b.IdContact=ce.IdContact and ce.[Primary] =1
				LEFT JOIN ContactPhones cp
					ON b.IdContact=cp.IdContact and cp.[Primary]=1
		LEFT JOIN ContactCompanies cc
			ON b.IdCompany = cc.IdCompany
	WHERE a.IdListing = @IdListing AND a.Active = 'Y' 
	ORDER BY a.StartDate, a.EndDate

END

	GO

GRANT EXEC
	ON [dbo].usp_Listing_GetShowingEventById
	TO [crm]

