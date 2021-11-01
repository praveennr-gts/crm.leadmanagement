SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_RefreshClientBrokerListingCount]
AS
BEGIN
	DECLARE @MinIdNo INT
		,@MaxIdNo INT
		,@IdWebsite INT
		,@IdAccountGroup INT

	CREATE TABLE #RequiredWebsites (
		IdNo INT Identity(1, 1)
		,IdWebsite INT
		,IdAccountGroup INT
		)

	TRUNCATE TABLE Process_ClientBrokerListingCount

	INSERT INTO #RequiredWebsites (
		IdWebsite
		,IdAccountGroup
		)
	SELECT DISTINCT CASE 
			WHEN b.IdAccountGroup = 170
				THEN ClientIdWebsite
			ELSE IdWebsite
			END
		,b.IdAccountGroup
	FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
	INNER JOIN dbo.Configuration_Feature b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = CASE 
			WHEN b.IdAccountGroup = 170
				AND a.ClientIdWebSite IN (
					170
					,600
					,607
					,617
					)
				THEN a.IdAccount
			ELSE b.IdAccount
			END
	WHERE a.IdWebsite != 180

	SELECT @MinIdNo = Min(IdNo)
		,@MaxIdNo = Max(IdNo)
	FROM #RequiredWebsites

	WHILE @MinIdNo <= @MaxIdNo
	BEGIN
		SELECT @IdWebsite = IdWebsite
			,@IdAccountGroup = IdAccountGroup
		FROM #RequiredWebsites
		WHERE IdNo = @MinIdNo

		IF @IdAccountGroup = 10
		BEGIN
			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,a.IdAgent
				,AgentSalesListingsCount_Web
				,AgentRentalsListingsCount_Web
			FROM dbo.Cache_Agent a WITH (NOLOCK)
			INNER JOIN [ext].[vw_SIR_Endeca_AgentsByIdWebsite] b WITH (NOLOCK) ON Convert(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent = b.IdAgent_Web
			WHERE a.IdWebsite = @IdWebsite
				AND b.IdWebsite = @IdWebsite

			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,''
				,0
				,0

			UPDATE Process_ClientBrokerListingCount
			SET SalesListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_SIR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType = 'S'
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''

			UPDATE Process_ClientBrokerListingCount
			SET RentalListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_SIR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType IN (
							'R'
							,'V'
							)
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''
		END
		ELSE IF @IdAccountGroup = 170
		BEGIN
			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,a.IdAgent
				,AgentSalesListingsCount_Web
				,AgentRentalsListingsCount_Web
			FROM dbo.Cache_Agent a WITH (NOLOCK)
			INNER JOIN [ext].[vw_CIRE_Endeca_AgentsByIdWebsite] b WITH (NOLOCK) ON Convert(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent = b.IdAgent_Web
			WHERE a.IdWebsite = @IdWebsite
				AND b.IdWebsite = @IdWebsite

			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,''
				,0
				,0

			UPDATE Process_ClientBrokerListingCount
			SET SalesListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_CIRE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType = 'S'
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''

			UPDATE Process_ClientBrokerListingCount
			SET RentalListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_CIRE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType IN (
							'R'
							,'V'
							)
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''
		END
		ELSE IF @IdAccountGroup = 526
		BEGIN
			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,a.IdAgent
				,AgentSalesListingsCount_Web
				,AgentRentalsListingsCount_Web
			FROM dbo.Cache_Agent a WITH (NOLOCK)
			INNER JOIN [ext].[vw_IndBrokersG2_Endeca_AgentsByIdWebsite] b WITH (NOLOCK) ON Convert(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent = b.IdAgent_Web
			WHERE a.IdWebsite = @IdWebsite
				AND b.IdWebsite = @IdWebsite

			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,''
				,0
				,0

			UPDATE Process_ClientBrokerListingCount
			SET SalesListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_DE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_DE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType = 'S'
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''

			UPDATE Process_ClientBrokerListingCount
			SET RentalListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_DE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_DE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType IN (
							'R'
							,'V'
							)
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''
		END
		ELSE IF @IdAccountGroup = 279
		BEGIN
			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,a.IdAgent
				,AgentSalesListingsCount_Web
				,AgentRentalsListingsCount_Web
			FROM dbo.Cache_Agent a WITH (NOLOCK)
			INNER JOIN [ext].[vw_SIRAffG1_Endeca_AgentsByIdWebsite] b WITH (NOLOCK) ON Convert(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent = b.IdAgent_Web
			WHERE a.IdWebsite = @IdWebsite
				AND b.IdWebsite = @IdWebsite

			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,''
				,0
				,0

			UPDATE Process_ClientBrokerListingCount
			SET SalesListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_TTR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_TTR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType = 'S'
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''

			UPDATE Process_ClientBrokerListingCount
			SET RentalListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_TTR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_TTR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType IN (
							'R'
							,'V'
							)
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''
		END
		ELSE IF @IdAccountGroup IN (
				524
				,584
				,605
				,536
				)
		BEGIN
			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,a.IdAgent
				,AgentSalesListingsCount_Web
				,AgentRentalsListingsCount_Web
			FROM dbo.Cache_Agent a WITH (NOLOCK)
			INNER JOIN [ext].[vw_IndBrokersG3_Endeca_AgentsByIdWebsite] b WITH (NOLOCK) ON Convert(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent = b.IdAgent_Web
			WHERE a.IdWebsite = @IdWebsite
				AND b.IdWebsite = @IdWebsite

			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,''
				,0
				,0

			UPDATE Process_ClientBrokerListingCount
			SET SalesListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_IBG3_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_IBG3_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType = 'S'
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''

			UPDATE Process_ClientBrokerListingCount
			SET RentalListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_IBG3_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_IBG3_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType IN (
							'R'
							,'V'
							)
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''
		END
		ELSE IF @IdAccountGroup = 680
		BEGIN
			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,a.IdAgent
				,AgentSalesListingsCount_Web
				,AgentRentalsListingsCount_Web
			FROM dbo.Cache_Agent a WITH (NOLOCK)
			INNER JOIN [ext].[vw_CityHomes_Endeca_AgentsByIdWebsite] b WITH (NOLOCK) ON Convert(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent = b.IdAgent_Web
			WHERE a.IdWebsite = @IdWebsite
				AND b.IdWebsite = @IdWebsite

			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,''
				,0
				,0

			UPDATE Process_ClientBrokerListingCount
			SET SalesListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_CityHomes_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType = 'S'
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''

			UPDATE Process_ClientBrokerListingCount
			SET RentalListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_CityHomes_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType IN (
							'R'
							,'V'
							)
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''
		END
		ELSE
		BEGIN
			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,a.IdAgent
				,AgentSalesListingsCount_Web
				,AgentRentalsListingsCount_Web
			FROM dbo.Cache_Agent a WITH (NOLOCK)
			INNER JOIN [ext].[vw_IndBrokers_Endeca_AgentsByIdWebsite] b WITH (NOLOCK) ON Convert(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent = b.IdAgent_Web
			WHERE a.IdWebsite = @IdWebsite
				AND b.IdWebsite = @IdWebsite

			INSERT INTO Process_ClientBrokerListingCount (
				IdWebsite
				,IdAgent
				,SalesListingCount
				,RentalListingCount
				)
			SELECT @IdWebsite
				,''
				,0
				,0

			UPDATE Process_ClientBrokerListingCount
			SET SalesListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_IB_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_IB_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType = 'S'
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''

			UPDATE Process_ClientBrokerListingCount
			SET RentalListingCount = (
					SELECT Count(a.IdListing)
					FROM [ext].[vw_IB_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
					INNER JOIN [ext].[vw_IB_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
					WHERE IdWebSite = @IdWebsite
						AND DataSourceType = 640
						AND b.CodeListingType IN (
							'R'
							,'V'
							)
						AND b.CodeMarketStatus IN (
							1
							,2
							)
					)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = ''
		END

		SET @MinIdNo = @MinIdNo + 1
	END

	TRUNCATE TABLE ClientBrokerListingCount

	ALTER TABLE Process_ClientBrokerListingCount SWITCH TO ClientBrokerListingCount
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RefreshClientBrokerListingCount
	TO [crm]