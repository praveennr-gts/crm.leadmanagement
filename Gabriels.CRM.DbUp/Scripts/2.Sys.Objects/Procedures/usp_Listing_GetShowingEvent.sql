SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_GetShowingEvent') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetShowingEvent
GO

CREATE PROCEDURE [dbo].[usp_Listing_GetShowingEvent]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAgent VARCHAR(50) = NULL
AS
BEGIN

	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite FROM dbo.Cache_ParentAccounts
	WHERE IdAccount=@IdAccount AND IdAccountGroup=@IdAccountGroup

	SELECT
		IdShowingEvent			= a.IdShowingEvent,
		IdListing				= a.IdListing,
		ListingTitle			= c.Title,
		StartDate				= a.StartDate,
		EndDate					= a.EndDate,
		IdContactShowingAgent	= a.IdContactShowingAgent,
		ShowingAgentName		= ISNULL(b.FirstName+' '+b.LastName,'No Agent'),
		ShowingAgentEmail		= ISNULL(ce.Email,'No Email'),
		ShowingAgentPhone		= ISNULL(cp.Phone,'No Phone'),
		ShowingAgentCompany		= ISNULL(dbo.udf_CRM_GetExtraInfoKeyValue(ISNULL(b.ExtraInfo,''),'Company'),cc.Name),
		IdShowingStatusOption	= a.IdShowingStatusOption,
		Note					= a.Note,
		Buyer					= ISNULL(a.Buyer,''),
		IdListingAgent			= d.IdListingAgent
	FROM dbo.Listing_ShowingEvent a
		LEFT JOIN dbo.Contact b
			ON a.IdContactShowingAgent = b.IdContact
		LEFT JOIN ContactEmails ce
					ON b.IdContact=ce.IdContact and ce.[Primary] =1
				LEFT JOIN ContactPhones cp
					ON b.IdContact=cp.IdContact and cp.[Primary]=1
		INNER JOIN dbo.RecordLookup c
			ON a.IdListing = c.IdRecord
		LEFT JOIN dbo.Queue_EmailNotification d
			ON a.IdShowingEvent = d.IdShowingEvent
		LEFT JOIN ContactCompanies cc
			ON b.IdCompany = cc.IdCompany
	WHERE ((b.IdAccountGroup = @IdAccountGroup AND b.IdAccount = @IdAccount 
			AND ISNULL(d.IdListingAgent,'')=CASE WHEN @IdAccountGroup=483 THEN ISNULL(d.IdListingAgent,'') 
											ELSE ISNULL(@IdAgent,d.IdListingAgent) END) OR
			(a.IdContactShowingAgent=0 AND LEFT(a.IdListing,CHARINDEX('-',a.IdListing)-1)=@IdWebsite 
			AND ISNULL(d.IdListingAgent,'')=CASE WHEN @IdAccountGroup=483 THEN ISNULL(d.IdListingAgent,'')
											 ELSE ISNULL(@IdAgent,d.IdListingAgent) END))
	AND a.Active = 'Y'
	AND a.StartDate > DATEADD(Week, -2, GETDATE()) --Limit to 2 weeks back
	AND a.IdShowingEventType = 10 -- Restrict to Showing Events
	ORDER BY a.StartDate, a.EndDate

END

	GO

GRANT EXEC
	ON [dbo].usp_Listing_GetShowingEvent
	TO [crm]

