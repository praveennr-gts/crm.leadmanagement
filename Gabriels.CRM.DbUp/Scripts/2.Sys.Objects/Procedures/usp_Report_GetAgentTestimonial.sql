SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentTestimonial') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentTestimonial
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentTestimonial]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT,
	@IdAgent VARCHAR(50),
	@StartDate DATETIME,
	@EndDate DATETIME
AS
BEGIN


	IF @StartDate = @EndDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END




	DECLARE @Linebreak as CHAR(2) = CHAR(13) + CHAR(10)


	CREATE TABLE #TEMP([Client Name] VARCHAR(300),[Transcation Listing] NVARCHAR(1000), [Status] VARCHAR(100), [Date Requested] DATETIME, [Rating] INT, [Comments] VARCHAR(MAX), [Date Submitted] DATETIME)

	INSERT INTO #TEMP

	SELECT DISTINCT
		[Client Name] =  '<a href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(c.IdLead,''))+'">'+ISNULL(d.Firstname+' '+d.LastName,'')+'</a>',
		[Transcation Listing] = RL.Title   + @Linebreak +
									CASE WHEN b.IdDealStatus = 10 THEN 'Under Contract'
											WHEN b.IdDealStatus = 20 THEN 'Closed'
											WHEN b.IdDealStatus = 30 THEN 'Dead'
											WHEN b.IdDealStatus = 1000 THEN 'Offer'
											ELSE '' END  
											+ '<br/>' + CONVERT(CHAR(10),b.ClosingDate,126),
		[Status] = CASE WHEN a.ProcessStatus = 1 THEN 'Completed'
						WHEN a.ProcessStatus = 10 THEN 'Pending'
						ELSE '' END,
		[Date Requested] = a.DateCreated,
		[Rating] = a.Rating,
		[Comments]  = a.[Message],
		[Date Submitted] = a.DateSubmitted 
	FROM [CRM].[dbo].Testimonial a WITH (NOLOCK)
	INNER JOIN [CRM].[dbo].Deal b WITH (NOLOCK)
	ON a.IdDeal = b.IdDeal
	INNER JOIN [CRM].[dbo].Lead c WITH (NOLOCK)
	ON b.IdLead = c.IdLead
	INNER JOIN [CRM].[dbo].Contact d WITH (NOLOCK)
	ON c.IdContact = d.IdContact
	INNER JOIN [CRM].[dbo].RecordLookup RL WITH (NOLOCK)
	ON b.IdListing = RL.IdRecord
	WHERE b.IdAccountGroup = @IdAccountGroup
	AND b.IdAccount = @IdAccount
	AND a.DateCreated >= @StartDate
	AND a.DateCreated <= @EndDate
	AND b.CreatedBy = ISNULL(@IdAgent,b.CreatedBy)

	SELECT * FROM #TEMP

	END

 	
GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentTestimonial
	TO [crm]
