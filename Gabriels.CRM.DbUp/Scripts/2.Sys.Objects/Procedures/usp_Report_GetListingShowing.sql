SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetListingShowing') IS NOT NULL
	DROP PROCEDURE usp_Report_GetListingShowing
GO

CREATE PROCEDURE [dbo].[usp_Report_GetListingShowing] 
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @AgentFlag BIT = 0,
	@AccountHierarchy NVARCHAR(200)

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	Select @AccountHierarchy = AccountHierarchy
	From AppUser_Contexts WITH(NOLOCK)
	Where IdAppUser=@IdUser
	AND IsActive = 1

	--------------------------------------------------------
	-- Create Temp Tables
	--------------------------------------------------------
	CREATE TABLE #ShowingListings (
		[Listing Address] VARCHAR(MAX)
		,[Showing Date] VARCHAR(25)
		,[IdListing] VARCHAR(50)
		,[Agent Name] VARCHAR(100)
		,[Email] VARCHAR(150)
		,[Company] VARCHAR(MAX)
		,[Phone] VARCHAR(100)
		,[Action] VARCHAR(300)
		,[Comments] VARCHAR(MAX)
		)

	--------------------------------------------------------
	-- Clean Dates
	--------------------------------------------------------
	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END
	ELSE
	BEGIN
		SET @EndDate = DATEADD(D, 1, @EndDate)
	END

	--------------------------------------------------------
	-- Get Showing Listings
	--------------------------------------------------------
	INSERT INTO #ShowingListings (
		[Listing Address]
		,[Showing Date]
		,[IdListing]
		,[Agent Name]
		,[Email]
		,[Company]
		,[Phone]
		,[Action]
		,[Comments]
		)
	SELECT [Listing Address] = c.Title
		,[Showing Date] = CONVERT(VARCHAR, StartDate, 101) + ' ' + LEFT(CONVERT(VARCHAR, StartDate, 114), 5)
		,[IdListing] = a.IdListing
		,[Agent Name] = b.Firstname + ' ' + b.LastName
		,[Email] = ce.Email
		,[Company] = dbo.udf_CRM_GetExtraInfoKeyValue(b.ExtraInfo, 'Company')
		,[Phone] = cp.Phone
		,[Action] = CASE a.IdShowingStatusOption
			WHEN 1
				THEN 'Scheduled - Agent Approved'
			WHEN 2
				THEN 'Scheduled - Owner/Tenant Approved'
			WHEN 3
				THEN 'Scheduled - No Approval Necessary'
			WHEN 4
				THEN 'Scheduled - See Note'
			WHEN 5
				THEN 'Scheduled - Transferred to Agent'
			WHEN 6
				THEN 'Follow-up - Left Owner Message'
			WHEN 7
				THEN 'Follow-up - Transferred To Agent'
			WHEN 8
				THEN 'Follow-up - See Note'
			WHEN 9
				THEN 'Cancelled'
			END
		,[Comments] = a.Note
	FROM dbo.Listing_ShowingEvent a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContactShowingAgent = b.IdContact
	LEFT JOIN dbo.RecordLookup c WITH (NOLOCK) ON a.IdListing = c.IdRecord
	LEFT JOIN ContactEmails ce ON b.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp ON b.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	WHERE a.Active = 'Y'
		AND a.StartDate >= @StartDate
		AND a.EndDate <= @EndDate
		AND (
			b.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR b.AccountHierarchy LIKE @AccountHierarchy+'%'
			)
		AND b.IdAccountGroup = @IdAccountGroup
		AND (
			@AgentFlag = 0
			OR EXISTS (
				SELECT *
				FROM dbo.Queue_EmailNotification QE WITH (NOLOCK)
				LEFT JOIN @IdAgent T ON QE.IdListingAgent = T.Value
				WHERE QE.IdNotificationType = 10
					AND QE.IdShowingEvent = a.IdShowingEvent
					AND (
						@AgentFlag = 0
						OR T.Value IS NOT NULL
						)
				)
			)

	--------------------------------------------------------
	-- Return Showing Listings
	--------------------------------------------------------
	SELECT [Listing Address] = '<a target="_blank" href="/ListingDetail/' + [IdListing] + '">' + [Listing Address] + '</a>'
		,[Showing Date]
		,[Agent Name]
		,[Email]
		,[Company]
		,[Phone]
		,[Action]
		,[Comments]
	FROM #ShowingListings
END

GO

GRANT EXEC
	ON [dbo].usp_Report_GetListingShowing
	TO [crm]