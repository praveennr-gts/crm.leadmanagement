SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentTestimonial') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentTestimonial
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentTestimonial] 
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@IdAgent NVARCHARTVP READONLY
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	DECLARE @IdAppUser TABLE (IdAppUser INT)

	INSERT INTO @IdAppUser
	SELECT A.IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts A
	INNER JOIN @IdAgent T ON A.IdAgent = T.Value
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND A.IdAccount = @IdAccount

	DECLARE @AppUserFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAppUser
			)
		SET @AppUserFlag = 1

	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	DECLARE @Linebreak AS CHAR(2) = CHAR(13) + CHAR(10)

	CREATE TABLE #TEMP (
		[Client Name] VARCHAR(300)
		,[Transcation Listing] NVARCHAR(1000)
		,[Status] VARCHAR(100)
		,[Date Requested] DATETIME
		,[Rating] INT
		,[Comments] VARCHAR(MAX)
		,[Date Submitted] DATETIME
		)

	INSERT INTO #TEMP
	SELECT DISTINCT [Client Name] = '<a href="/LeadDetail/' + CONVERT(VARCHAR(20), ISNULL(c.IdLead, '')) + '">' + ISNULL(d.Firstname + ' ' + d.LastName, '') + '</a>'
		,[Transcation Listing] = RL.Title + @Linebreak + CASE 
			WHEN b.IdDealStatus = 10
				THEN 'Under Contract'
			WHEN b.IdDealStatus = 20
				THEN 'Closed'
			WHEN b.IdDealStatus = 30
				THEN 'Dead'
			WHEN b.IdDealStatus = 1000
				THEN 'Offer'
			ELSE ''
			END + '<br/>' + CONVERT(CHAR(10), b.ClosingDate, 126)
		,[Status] = CASE 
			WHEN a.ProcessStatus = 1
				THEN 'Completed'
			WHEN a.ProcessStatus = 10
				THEN 'Pending'
			ELSE ''
			END
		,[Date Requested] = a.DateCreated
		,[Rating] = a.Rating
		,[Comments] = a.[Message]
		,[Date Submitted] = a.DateSubmitted
	FROM [dbo].Testimonial a WITH (NOLOCK)
	INNER JOIN [dbo].Deal b WITH (NOLOCK) ON a.IdDeal = b.IdDeal
	INNER JOIN [dbo].Lead c WITH (NOLOCK) ON b.IdLead = c.IdLead
	INNER JOIN [dbo].Contact d WITH (NOLOCK) ON c.IdContact = d.IdContact
	INNER JOIN [dbo].RecordLookup RL WITH (NOLOCK) ON b.IdListing = RL.IdRecord
	LEFT JOIN @IdAppUser AU ON b.CreatedBy = AU.IdAppUser
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount = @IdAccount
		AND a.DateCreated >= @StartDate
		AND a.DateCreated <= @EndDate
		AND (
			@AppUserFlag = 0
			OR AU.IdAppUser IS NOT NULL
			)

	SELECT *
	FROM #TEMP
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentTestimonial
	TO [crm]