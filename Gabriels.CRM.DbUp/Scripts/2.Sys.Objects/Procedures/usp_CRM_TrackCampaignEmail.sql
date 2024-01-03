SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
---exec usp_CRM_TrackCampaignEmail @ValidationGuid='08F8F2DF-D9C5-4088-BD10-4F4EBFCBF419',@Action='redirect',@Redirect='http://manning-napier.sindiffimgoiania.org.br/',@ListingId=NULL

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_TrackCampaignEmail] @ValidationGuid VARCHAR(200)
	,@Action VARCHAR(50) = NULL
	,@Redirect VARCHAR(2000) = NULL
	,@ListingId VARCHAR(50) = NULL
AS
BEGIN



--create table usp_CRM_TrackCampaignEmailLog(id int identity(1,1),ValidationGuid VARCHAR(200),
--Action VARCHAR(50) ,Redirect VARCHAR(2000),ListingId VARCHAR(50))

--insert into usp_CRM_TrackCampaignEmailLog
--select @ValidationGuid,@Action,@Redirect,@ListingId


SET NOCOUNT ON;

	BEGIN TRY
		
		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM CampaignEmail
				WHERE ValidationGuid = @ValidationGuid
				)
		BEGIN
			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM Configuration_CampaignEmailBlockedDomains
					WHERE DomainURL = @Redirect
					)
				INSERT INTO Configuration_CampaignEmailBlockedDomains (DomainURL)
				SELECT @Redirect

			RAISERROR (
					'Invalid ValidationGuid.'
					,16
					,1
					);
		END


				IF  EXISTS (
				SELECT TOP 1 1
				FROM CampaignEmailTrackClick
				WHERE ValidationGuid = @ValidationGuid AND ClickCount > 9
				)
		BEGIN

			RAISERROR (
					'Link was clicked more than 10 times.'
					,16
					,1
					);
		END

	---------------------------------------------------------------------------------------------
	-- Temp Variables
	---------------------------------------------------------------------------------------------
	DECLARE @ValidationStatus INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@Region VARCHAR(100)
		,@IdWebsite INT
		,@CustomTracking VARCHAR(MAX) = ''
		,@PrimaryAccount INT
		,@CampaignName VARCHAR(500)
		,@UserName VARCHAR(200)
		,@IdCampaign INT
		,@IdContact INT
		,@IdCampaignEmail INT

	SELECT @IdContact = IdContact
		,@IdCampaign = IdCampaign
		,@IdCampaignEmail = IdCampaignEmail
	FROM CampaignEmail WITH (NOLOCK)
	WHERE ValidationGuid = @ValidationGuid

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM Contact WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF ISNULL(@ListingId, '') <> ''
	BEGIN
		IF @IdAccountGroup = 10
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_SIR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE IF @IdAccountGroup = 170
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_CIRE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE IF @IdAccountGroup = 526
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE IF @IdAccountGroup = 680
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_CityHomes_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE IF @IdAccountGroup = 279
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_SIRAffG1_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE IF @IdAccountGroup IN (
				524
				,584
				,605
				,536
				)
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND a.Idlisting_Web = @ListingId
		ELSE
			SELECT @Region = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_IndBrokers_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
	
	IF NOT EXISTS (
		SELECT TOP 1 1
		FROM TrackAgentWebsiteMarketingEmail
		WHERE IdCampaignEmail = @IdCampaignEmail
		)
	BEGIN
		INSERT INTO TrackAgentWebsiteMarketingEmail (
			IdCampaignEmail
			,IdContact
			,IdDripEmail
			,ProcessStatus
			,DateCreated
			)
		SELECT IdCampaignEmail
			,A.IdContact
			,A.IdDripEmail
			,0
			,GETDATE()
		FROM CampaignEmail A WITH (NOLOCK)
		INNER JOIN Queue_DripEmail B WITH (NOLOCK) ON A.IdDripEmail = B.IdDripEmail
		WHERE A.ValidationGuid = @ValidationGuid
			AND B.IdEmailTemplate = 83221
	END
	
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

	IF (@Action = 'Redirect')
	BEGIN
		SELECT @PrimaryAccount = IdAccountPrimary
		FROM Configuration_WebsitePrimaryAccount
		WHERE IdWebsite = @IdWebsite

		IF (
				SELECT dbo.udf_CRM_GetConfigurationInfoKeyValue([configuration], 'enableCustomTracking')
				FROM Configuration_Feature
				WHERE IdAccountGroup = @IdAccountGroup
					AND (
						(
							IdAccount = @PrimaryAccount
							AND @PrimaryAccount IS NOT NULL
							)
						OR (
							IdAccount = 0
							AND @PrimaryAccount IS NULL
							)
						)
				) = 'true'
		BEGIN
			SELECT @CampaignName = C.[Name]
				,@UserName = A.FirstName + ISNULL(' ' + A.LastName, '')
			FROM dbo.Queue_DripEmail Q
			INNER JOIN dbo.Campaign C ON C.IdCampaign = Q.IdCampaign
			INNER JOIN dbo.vw_AppUser_AppUserContexts A ON Q.AuthenticationToken = A.AuthenticationToken
				AND A.DefaultContext = 1
			WHERE Q.IdCampaign = @IdCampaign


			



			SELECT @CustomTracking = 'utm_source=velocity&utm_medium=email&utm_campaign=' + dbo.[udf_UrlEncode](ISNULL(@CampaignName, '')) + '&utm_content=' + ISNULL(@UserName, '')
		END
	END

	IF @ValidationStatus=10
	UPDATE CampaignEmailTrackClick SET ClickCount=ClickCount+1 WHERE ValidationGuid=@ValidationGuid

	SELECT @CustomTracking AS CustomTracking

	----SELECT dbo.[udf_UrlEncode](@CustomTracking) AS CustomTracking

END TRY

	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_TrackCampaignEmail
	TO [crm]