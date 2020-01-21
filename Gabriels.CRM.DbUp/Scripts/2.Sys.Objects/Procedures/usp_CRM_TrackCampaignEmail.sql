SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_TrackCampaignEmail') IS NOT NULL
	DROP PROCEDURE usp_CRM_TrackCampaignEmail
GO

CREATE PROCEDURE [dbo].[usp_CRM_TrackCampaignEmail] @ValidationGuid VARCHAR(200)
	,@Action VARCHAR(50) = NULL
	,@Redirect VARCHAR(2000) = NULL
	,@ListingId VARCHAR(50) = NULL
AS
BEGIN
	---------------------------------------------------------------------------------------------
	-- Temp Variables
	---------------------------------------------------------------------------------------------
	DECLARE @ValidationStatus INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@Region VARCHAR(100)
		,@IdWebsite INT

	IF ISNULL(@ListingId, '') <> ''
	BEGIN
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM Contact WITH (NOLOCK)
		WHERE IdContact IN (
				SELECT IdContact
				FROM CampaignEmail WITH (NOLOCK)
				WHERE ValidationGuid = @ValidationGuid
				)

		SELECT @IdWebsite = IdWebSite
		FROM Cache_ParentAccounts
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		IF @IdAccountGroup = 10
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [$SIREndecaServer$].$SIREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [$SIREndecaServer$].$SIREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE IF @IdAccountGroup = 170
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [$CIREEndecaServer$].$CIREEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [$CIREEndecaServer$].$CIREEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE IF @IdAccountGroup = 526
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [$DEEndecaServer$].$DEEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [$DEEndecaServer$].$DEEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE IF @IdAccountGroup = 279
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [$TTREndecaServer$].$TTREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [$TTREndecaServer$].$TTREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE IF @IdAccountGroup IN (
				524
				,584
				,605
				,536
				)
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [$IBG3EndecaServer$].$IBG3EndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [$IBG3EndecaServer$].$IBG3EndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [$IBEndecaServer$].$IBEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [$IBEndecaServer$].$IBEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
	END

	---------------------------------------------------------------------------------------------
	-- Determine New Validation Status
	---------------------------------------------------------------------------------------------
	SET @ValidationStatus = CASE @Action
			WHEN 'Redirect'
				THEN 10
			WHEN 'Open'
				THEN 1
			ELSE 1
			END

	---------------------------------------------------------------------------------------------
	-- Set Email Validation Status
	---------------------------------------------------------------------------------------------
	UPDATE dbo.CampaignEmail
	SET ValidationStatus = @ValidationStatus
		,DateValidated = GETDATE()
	WHERE ValidationGuid = @ValidationGuid
		AND @ValidationStatus > ValidationStatus

	---------------------------------------------------------------------------------------------
	-- Log Click Through Impression
	---------------------------------------------------------------------------------------------
	IF (
			@Action = 'Redirect'
			AND LEN(ISNULL(@Redirect, '')) > 0
			)
		OR (@Action = 'Open')
	BEGIN
		INSERT INTO CampaignEmailImpressions (
			IdCampaignEmail
			,IdCampaign
			,ValidationStatus
			,ClickThroughURL
			,DateLogged
			,Region
			)
		SELECT IdCampaignEmail
			,IdCampaign
			,@ValidationStatus
			,--10 - Click Through, 1 - Open
			ClickThroughURL = @Redirect
			,DateLogged = GETDATE()
			,Region = @Region
		FROM CampaignEmail WITH (NOLOCK)
		WHERE ValidationGuid = @ValidationGuid
	END

	UPDATE ce
	SET verified = 1
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN Campaign c WITH (NOLOCK) ON b.IdLead = c.IdLead
	INNER JOIN CampaignEmail d WITH (NOLOCK) ON c.IdCampaign = d.IdCampaign
	INNER JOIN ContactEmails ce ON a.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	WHERE d.ValidationGuid = @ValidationGuid
		AND a.IdContactStatus = 10 --New
		---AND (a.IdAccountGroup = 493 AND a.IdAccount = 495)
		AND verified = 0
		AND c.IdCampaignType = 100
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_TrackCampaignEmail
	TO [crm]