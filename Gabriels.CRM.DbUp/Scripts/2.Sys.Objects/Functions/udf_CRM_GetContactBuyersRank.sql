SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER FUNCTION [dbo].[udf_CRM_GetContactBuyersRank] (
	@IdContact INT
	,@Region VARCHAR(100) = NULL
	)
RETURNS INT
AS
BEGIN
	DECLARE @IdLead INT
		,@NumberofSalesInquiries INT
		,@IdUser INT
		,@NumberofSavedListings INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT
		,@NumberofSavedSearches INT
		,@Numberofemailalertsinteractions INT
		,@TotalWebsiteLogins INT = 1
		,@MostRecentLogin DATETIME
		,@NumberofShowings INT
		,@Rank INT = 5

	SELECT @IdLead = IdLead
		,@IdUser = IdUser
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM LEAD a WITH (NOLOCK)
	INNER JOIN Contact b WITH (NOLOCK) ON a.Idcontact = b.IdContact
	WHERE a.IdContact = @IdContact

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF ISNULL(@Region, '') = ''
	BEGIN
		SELECT @NumberofSalesInquiries = Count(*)
		FROM LeadRecordAssociation WITH (NOLOCK)
		WHERE IdLead = @IdLead
			AND ISNULL(ReferrerUrl, '') <> ''

		SELECT @NumberofSavedListings = COUNT(*)
		FROM (
			SELECT ISNULL(Channel, '') AS Channel
			FROM dbo.vw_Personalization_Saved_Searches_Listings
			WHERE IdUser = @IdUser
				AND @IdUser <> 0
				AND IdWebsite = ISNULL(@IdWebsite, IdWebsite)
				AND MarkToDelete = 0
				AND EntryType = 'Listing'
			
			UNION
			
			SELECT 'sales' AS Channel
			FROM dbo.Cache_MyPortfolio_ListingImpression a
			LEFT JOIN dbo.RecordLookup b ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.IdRecord
			WHERE IdUser = @IdUser
				AND @IdUser <> 0
			) a
	END

	IF ISNULL(@Region, '') <> ''
	BEGIN
		IF @IdAccountGroup = 10
			SELECT @NumberofSalesInquiries = Count(*)
			FROM LeadRecordAssociation a WITH (NOLOCK)
			INNER JOIN [ext].[vw_SIR_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.IdRecord = b.Idlisting_Web
			INNER JOIN [ext].[vw_SIR_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
			WHERE b.IdWebsite = @IdWebsite
				AND IdLead = @IdLead
				AND ISNULL(ReferrerUrl, '') <> ''
				AND c.AddrStateAbbr = @Region
		ELSE IF @IdAccountGroup = 170
			SELECT @NumberofSalesInquiries = Count(*)
			FROM LeadRecordAssociation a WITH (NOLOCK)
			INNER JOIN [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.IdRecord = b.Idlisting_Web
			INNER JOIN [ext].[vw_CIRE_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
			WHERE b.IdWebsite = @IdWebsite
				AND IdLead = @IdLead
				AND ISNULL(ReferrerUrl, '') <> ''
				AND c.AddrStateAbbr = @Region
		ELSE IF @IdAccountGroup = 526
			SELECT @NumberofSalesInquiries = Count(*)
			FROM LeadRecordAssociation a WITH (NOLOCK)
			INNER JOIN [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.IdRecord = b.Idlisting_Web
			INNER JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
			WHERE b.IdWebsite = @IdWebsite
				AND IdLead = @IdLead
				AND ISNULL(ReferrerUrl, '') <> ''
				AND c.AddrStateAbbr = @Region
		ELSE IF @IdAccountGroup = 618
			SELECT @NumberofSalesInquiries = Count(*)
			FROM LeadRecordAssociation a WITH (NOLOCK)
			INNER JOIN [ext].[vw_NYPortal_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.IdRecord = b.Idlisting_Web
			INNER JOIN [ext].[vw_NYPortal_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
			WHERE b.IdWebsite = @IdWebsite
				AND IdLead = @IdLead
				AND ISNULL(ReferrerUrl, '') <> ''
				AND c.AddrStateAbbr = @Region
		ELSE IF @IdAccountGroup = 279
			SELECT @NumberofSalesInquiries = Count(*)
			FROM LeadRecordAssociation a WITH (NOLOCK)
			INNER JOIN [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.IdRecord = b.Idlisting_Web
			INNER JOIN [ext].[vw_SIRAffG1_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
			WHERE b.IdWebsite = @IdWebsite
				AND IdLead = @IdLead
				AND ISNULL(ReferrerUrl, '') <> ''
				AND c.AddrStateAbbr = @Region
		ELSE
			SELECT @NumberofSalesInquiries = Count(*)
			FROM LeadRecordAssociation a WITH (NOLOCK)
			INNER JOIN [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.IdRecord = b.Idlisting_Web
			INNER JOIN [ext].[vw_IndBrokers_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
			WHERE b.IdWebsite = @IdWebsite
				AND IdLead = @IdLead
				AND ISNULL(ReferrerUrl, '') <> ''
				AND c.AddrStateAbbr = @Region

		IF @IdAccountGroup = 10
			SELECT @NumberofSavedListings = COUNT(*)
			FROM (
				SELECT ISNULL(Channel, '') AS Channel
				FROM dbo.vw_Personalization_Saved_Searches_Listings a WITH (NOLOCK)
				INNER JOIN [ext].[vw_SIR_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.Idlisting_Web
				INNER JOIN [ext].[vw_SIR_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND a.IdWebsite = ISNULL(@IdWebsite, a.IdWebsite)
					AND MarkToDelete = 0
					AND EntryType = 'Listing'
					AND c.AddrStateAbbr = @Region
				
				UNION
				
				SELECT 'sales' AS Channel
				FROM dbo.Cache_MyPortfolio_ListingImpression a WITH (NOLOCK)
				INNER JOIN [ext].[vw_SIR_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.Idlisting_Web
				INNER JOIN [ext].[vw_SIR_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND c.AddrStateAbbr = @Region
				) a
		ELSE IF @IdAccountGroup = 170
			SELECT @NumberofSavedListings = COUNT(*)
			FROM (
				SELECT ISNULL(Channel, '') AS Channel
				FROM dbo.vw_Personalization_Saved_Searches_Listings a WITH (NOLOCK)
				INNER JOIN [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.Idlisting_Web
				INNER JOIN [ext].[vw_CIRE_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND a.IdWebsite = ISNULL(@IdWebsite, a.IdWebsite)
					AND MarkToDelete = 0
					AND EntryType = 'Listing'
					AND c.AddrStateAbbr = @Region
				
				UNION
				
				SELECT 'sales' AS Channel
				FROM dbo.Cache_MyPortfolio_ListingImpression a WITH (NOLOCK)
				INNER JOIN [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.Idlisting_Web
				INNER JOIN [ext].[vw_CIRE_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND c.AddrStateAbbr = @Region
				) a
		ELSE IF @IdAccountGroup = 526
			SELECT @NumberofSavedListings = COUNT(*)
			FROM (
				SELECT ISNULL(Channel, '') AS Channel
				FROM dbo.vw_Personalization_Saved_Searches_Listings a WITH (NOLOCK)
				INNER JOIN [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.Idlisting_Web
				INNER JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND a.IdWebsite = ISNULL(@IdWebsite, a.IdWebsite)
					AND MarkToDelete = 0
					AND EntryType = 'Listing'
					AND c.AddrStateAbbr = @Region
				
				UNION
				
				SELECT 'sales' AS Channel
				FROM dbo.Cache_MyPortfolio_ListingImpression a WITH (NOLOCK)
				INNER JOIN [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.Idlisting_Web
				INNER JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND c.AddrStateAbbr = @Region
				) a
		ELSE IF @IdAccountGroup = 618
			SELECT @NumberofSavedListings = COUNT(*)
			FROM (
				SELECT ISNULL(Channel, '') AS Channel
				FROM dbo.vw_Personalization_Saved_Searches_Listings a WITH (NOLOCK)
				INNER JOIN [ext].[vw_NYPortal_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.Idlisting_Web
				INNER JOIN [ext].[vw_NYPortal_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND a.IdWebsite = ISNULL(@IdWebsite, a.IdWebsite)
					AND MarkToDelete = 0
					AND EntryType = 'Listing'
					AND c.AddrStateAbbr = @Region
				
				UNION
				
				SELECT 'sales' AS Channel
				FROM dbo.Cache_MyPortfolio_ListingImpression a WITH (NOLOCK)
				INNER JOIN [ext].[vw_NYPortal_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.Idlisting_Web
				INNER JOIN [ext].[vw_NYPortal_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND c.AddrStateAbbr = @Region
				) a
		ELSE IF @IdAccountGroup = 279
			SELECT @NumberofSavedListings = COUNT(*)
			FROM (
				SELECT ISNULL(Channel, '') AS Channel
				FROM dbo.vw_Personalization_Saved_Searches_Listings a WITH (NOLOCK)
				INNER JOIN [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.Idlisting_Web
				INNER JOIN [ext].[vw_SIRAffG1_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND a.IdWebsite = ISNULL(@IdWebsite, a.IdWebsite)
					AND MarkToDelete = 0
					AND EntryType = 'Listing'
					AND c.AddrStateAbbr = @Region
				
				UNION
				
				SELECT 'sales' AS Channel
				FROM dbo.Cache_MyPortfolio_ListingImpression a WITH (NOLOCK)
				INNER JOIN [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.Idlisting_Web
				INNER JOIN [ext].[vw_SIRAffG1_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND c.AddrStateAbbr = @Region
				) a
		ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
			SELECT @NumberofSavedListings = COUNT(*)
			FROM (
				SELECT ISNULL(Channel, '') AS Channel
				FROM dbo.vw_Personalization_Saved_Searches_Listings a WITH (NOLOCK)
				INNER JOIN [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.Idlisting_Web
				INNER JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND a.IdWebsite = ISNULL(@IdWebsite, a.IdWebsite)
					AND MarkToDelete = 0
					AND EntryType = 'Listing'
					AND c.AddrStateAbbr = @Region
				
				UNION
				
				SELECT 'sales' AS Channel
				FROM dbo.Cache_MyPortfolio_ListingImpression a WITH (NOLOCK)
				INNER JOIN [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.Idlisting_Web
				INNER JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND c.AddrStateAbbr = @Region
				) a
		ELSE
			SELECT @NumberofSavedListings = COUNT(*)
			FROM (
				SELECT ISNULL(Channel, '') AS Channel
				FROM dbo.vw_Personalization_Saved_Searches_Listings a WITH (NOLOCK)
				INNER JOIN [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.Idlisting_Web
				INNER JOIN [ext].[vw_IndBrokers_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND a.IdWebsite = ISNULL(@IdWebsite, a.IdWebsite)
					AND MarkToDelete = 0
					AND EntryType = 'Listing'
					AND c.AddrStateAbbr = @Region
				
				UNION
				
				SELECT 'sales' AS Channel
				FROM dbo.Cache_MyPortfolio_ListingImpression a WITH (NOLOCK)
				INNER JOIN [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.Idlisting_Web
				INNER JOIN [ext].[vw_IndBrokers_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
				WHERE b.IdWebsite = @IdWebsite
					AND IdUser = @IdUser
					AND @IdUser <> 0
					AND c.AddrStateAbbr = @Region
				) a
	END

	SELECT @NumberofSavedSearches = Count(*)
	FROM dbo.vw_Personalization_Saved_Searches_Listings WITH (NOLOCK)
	WHERE IdUser = @IdUser
		AND @IdUser <> 0
		AND IdWebsite = ISNULL(@IdWebsite, IdWebsite)
		AND MarkToDelete = 0
		AND EntryType = 'Search'

	SELECT @Numberofemailalertsinteractions = Count(*)
	FROM Campaign a WITH (NOLOCK)
	INNER JOIN CampaignEmail b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
	INNER JOIN CampaignEmailImpressions c WITH (NOLOCK) ON b.IdCampaignEmail = c.IdCampaignEmail
	WHERE a.IdLead = @IdLead
		AND a.IdCampaignType = 10
		AND c.ValidationStatus = 10
		AND c.Region = ISNULL(@Region, c.Region)

	SELECT @MostRecentLogin = LastLogin
	FROM vw_Personalization_User_Registration WITH (NOLOCK)
	WHERE IdUser = @IdUser

	SELECT @NumberofShowings = Count(*)
	FROM LeadActivity a WITH (NOLOCK)
	INNER JOIN ActivityType b WITH (NOLOCK) ON a.ActivityType = b.ActivityType
		AND b.Description = 'Showing'
	WHERE a.Idlead = @IdLead

	IF @NumberofSalesInquiries > 0
		SET @Rank = @Rank - 1

	IF @NumberofSavedListings > 0
		SET @Rank = @Rank - 1

	IF @NumberofSavedSearches > 0
		SET @Rank = @Rank - 1

	IF @Numberofemailalertsinteractions > 0
		SET @Rank = @Rank - 1

	IF @NumberofShowings > 0
		SET @Rank = @Rank - 1

	IF @Rank = 0
		SET @Rank = 1

	IF @NumberofSalesInquiries <= 0
		AND @NumberofSavedListings <= 0
		AND @NumberofSavedSearches <= 0
		AND @Numberofemailalertsinteractions <= 0
		AND @NumberofShowings <= 0
		SET @Rank = NULL

	--Select @NumberofSalesInquiries 'Number of Sales Inquiries',
	--@NumberofSavedListings 'Number of Saved Listings',
	---@NumberofSavedSearches 'Number of Saved Searches',
	--@Numberofemailalertsinteractions 'Number of Email Alerts Interactions',
	--@TotalWebsiteLogins 'Total Website Logins',
	---@MostRecentLogin 'Most Recent Login',
	--@NumberofShowings 'Number of Showings',
	RETURN @Rank
END
GO

