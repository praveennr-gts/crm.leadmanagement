SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetWidgetsStats] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(30)
		,@IdWesite INT
		,@NewLeadsCount INT = 0
		,@LatestNews INT = 0
		,@NewInquiriesCount INT = 0
		,@UpcomingEventsCount INT = 0
		,@SalesCount INT
		,@NewExclusiveListingsCount INT
		,@IdAppUser INT

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAccountGroup = a.IdAccountGroup
		,@IdAgent = a.IdAgent
		,@IdWesite = b.IdWebsite
		,@IdAppUser = a.IdAppUser
	FROM AppUser_Contexts a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE a.IdAppUser = @IdAppUserContext

	SELECT @NewLeadsCount = Count(*)
	FROM Contact a
	INNER JOIN Lead b ON a.IdContact = b.IdContact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.IdAgent = @IdAgent
		AND a.Active = 1
		AND a.IdContactStatus = 10

	SELECT @NewInquiriesCount = Count(a.IdLeadRecordAssociation)
	FROM dbo.LeadRecordAssociation a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
	WHERE ct.IdAgent = ISNULL(@IdAgent, ct.IdAgent)
		AND (
			ct.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND ct.IdAccountGroup = @IdAccountGroup
		AND Convert(DATE, a.DateCreated) = Convert(DATE, GetDate())

	SELECT @UpcomingEventsCount = Count(a.IdCalendarEvent)
	FROM dbo.CalendarEvent a WITH (NOLOCK)
	LEFT JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	LEFT JOIN dbo.Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
	WHERE (
			a.IdAppUser = @IdAppUser -- user's own event  
			OR (
				a.IdAppUser IN (
					-- Company public event  
					SELECT IdAppUser
					FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
					WHERE IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
							OR IdAccount = 0
							)
						AND DefaultContext = 1
						AND dbo.udf_IsUserAuthorizedByContext(IdAppUserContext, 'view-calendar-public-events') = 1
					)
				AND a.IsPrivate = 'N'
				)
			)
		AND Convert(DATE, a.StartDate) >= Convert(DATE, GETDATE())

	SELECT @SalesCount = Count(d.IdDeal)
	FROM dbo.Deal d WITH (NOLOCK)
	INNER JOIN dbo.Lead c WITH (NOLOCK) ON c.IdLead = d.IdLead
	INNER JOIN dbo.Contact a WITH (NOLOCK) ON a.IdContact = c.IdContact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND a.Active = 1
		AND d.IdDealStatus = 20
		AND d.Active = 'Y'
		AND (
			d.IdAgentBuy = @IdAgent
			OR d.IdAgentList = @IdAgent
			OR d.CreatedBy = @IdAppUser
			)

	IF @IdAccountGroup = 10
		SELECT @NewExclusiveListingsCount = Count(*)
		FROM ext.vw_SIR_Endeca_Listings a
		INNER JOIN ext.vw_SIR_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
			AND b.idwebsite = @IdWesite
		INNER JOIN ext.vw_SIR_Endeca_ListingsAgents c ON b.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE a.DataSourceType = 640
			AND c.Value LIKE '%' + @IdAgent + '%'
	ELSE IF @IdAccountGroup = 170
		SELECT @NewExclusiveListingsCount = Count(*)
		FROM ext.vw_CIRE_Endeca_Listings a
		INNER JOIN ext.vw_CIRE_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
			AND b.idwebsite = @IdWesite
		INNER JOIN ext.vw_CIRE_Endeca_ListingsAgents c ON b.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE a.DataSourceType = 640
			AND c.Value LIKE '%' + @IdAgent + '%'
	ELSE IF @IdAccountGroup = 526
		SELECT @NewExclusiveListingsCount = Count(*)
		FROM ext.vw_DE_Endeca_Listings a
		INNER JOIN ext.vw_DE_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
			AND b.idwebsite = @IdWesite
		INNER JOIN ext.vw_DE_Endeca_ListingsAgents c ON b.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE a.DataSourceType = 640
			AND c.Value LIKE '%' + @IdAgent + '%'
	ELSE IF @IdAccountGroup = 680
		SELECT @NewExclusiveListingsCount = Count(*)
		FROM ext.vw_CityHomes_Endeca_Listings a
		INNER JOIN ext.vw_CityHomes_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
			AND b.idwebsite = @IdWesite
		INNER JOIN ext.vw_CityHomes_Endeca_ListingsAgents c ON b.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE a.DataSourceType = 640
			AND c.Value LIKE '%' + @IdAgent + '%'
	ELSE IF @IdAccountGroup = 279
		SELECT @NewExclusiveListingsCount = Count(*)
		FROM ext.vw_TTR_Endeca_Listings a
		INNER JOIN ext.vw_TTR_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
			AND b.idwebsite = @IdWesite
		INNER JOIN ext.vw_TTR_Endeca_ListingsAgents c ON b.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE a.DataSourceType = 640
			AND c.Value LIKE '%' + @IdAgent + '%'
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
		SELECT @NewExclusiveListingsCount = Count(*)
		FROM ext.vw_IBG3_Endeca_Listings a
		INNER JOIN ext.vw_IBG3_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
			AND b.idwebsite = @IdWesite
		INNER JOIN ext.vw_IBG3_Endeca_ListingsAgents c ON b.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE a.DataSourceType = 640
			AND c.Value LIKE '%' + @IdAgent + '%'
	ELSE
		SELECT @NewExclusiveListingsCount = Count(*)
		FROM ext.vw_IB_Endeca_Listings a
		INNER JOIN ext.vw_IB_Endeca_ListingsByIdWebsite b ON a.IdListing = b.IdListing
			AND b.idwebsite = @IdWesite
		INNER JOIN ext.vw_IB_Endeca_ListingsAgents c ON b.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE a.DataSourceType = 640
			AND c.Value LIKE '%' + @IdAgent + '%'
END
GO

GRANT EXEC
	ON [dbo].[usp_GetWidgetsStats]
	TO [crm]