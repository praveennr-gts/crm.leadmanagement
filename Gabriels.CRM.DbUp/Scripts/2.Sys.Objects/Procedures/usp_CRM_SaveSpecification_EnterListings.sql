SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SaveSpecification_EnterListings] @IdAccountGroup [int]
	,@IdAccount [int]
	,@IdListingType [int]
	,@IdListingStatus [int]
	,@IdPropertyType [int] = NULL
	,@IdListing [nvarchar] (100) = NULL
	,@IdMLS [nvarchar] (100) = NULL
	,@IdLanguage [int] = NULL
	,@BuiltYear [nvarchar] (16) = NULL
	,@BuildingName [nvarchar] (50) = NULL
	,@Address [nvarchar] (300)
	,@UnitAptId [nvarchar] (50) = NULL
	,@AddrDisplay [nvarchar] (300) = NULL
	,@AddrCountry [nvarchar] (200)
	,@AddrCity [nvarchar] (200)
	,@AddrState [nvarchar] (200)
	,@AddrZip [nvarchar] (12)
	,@AddrNeighborhood [nvarchar] (200)
	,@Subdivision [nvarchar] (100) = NULL
	,@Price [money] = NULL
	,@RealEstateTaxAnnual [money] = NULL
	,@RealEstateTaxMonthly [money] = NULL
	,@ListedPrice [money] = NULL
	,@SoldPrice [money] = NULL
	,@SoldDate [datetime] = NULL
	,@Bedroom [int]
	,@BathsFull [int] = NULL
	,@BathsPartial [int] = NULL
	,@SqFeetInterior [int] = NULL
	,@LotAcreage [decimal] (18,2) = NULL
	,@RoomsTotal [decimal] (18,2) = NULL
	,@AreaDescription [nvarchar] (4000) = NULL
	,@SchoolDistrictId [nvarchar] (50) = NULL
	,@SchoolElementary [nvarchar] (100) = NULL
	,@SchoolHigh [nvarchar] (100) = NULL
	,@SchoolMiddle [nvarchar] (100) = NULL
	,@IdFinancialTimePeriod INT = NULL
	,@ProcessStatus INT = 2
	,@DateCreated DATETIME = NULL
	,@AddrCountryIdRegion VARCHAR(300) = NULL
	,@AddrCityIdRegion VARCHAR(300) = NULL
	,@AddrStateIdRegion VARCHAR(300) = NULL
	,@AddrZipIdRegion VARCHAR(300) = NULL
	,@AddrNeighborhoodIdRegion VARCHAR(300) = NULL
	,@EnterListingsAgents EnterListingsAgentsTVP READONLY
	,@EnterListingsOpenHouses EnterListingsOpenHousesTVP READONLY
	,@EnterListingsMultimedia EnterListingsMultimediaTVP READONLY
	,@IdAmenities VARCHAR(MAX) = NULL
	,@IdAppUserContext INT
	,@AddrStateAbbr [nvarchar] (100) = NULL
AS
BEGIN
	DECLARE @IsExists BIT = 0
		,@NewIdListing NVARCHAR(300)
		,@ClientIdWebsite INT
		,@IdWebsite INT
		,@PrimaryIdAgent NVARCHAR(50)
		,@PrimaryIdAgent_IdAccount INT
		,@ELId INT

	IF ISNULL(@DateCreated, '') = ''
	BEGIN
		SET @DateCreated = GETDATE()
	END

	SELECT @ClientIdWebsite = ClientIdWebsite
		,@IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM @EnterListingsAgents
			)
	BEGIN
		SET @PrimaryIdAgent = (
				SELECT [IdAgent]
				FROM @EnterListingsAgents
				WHERE [Primary] = 1
				)
		SET @PrimaryIdAgent_IdAccount = (
				SELECT IdAccount
				FROM Cache_Agent WITH (NOLOCK)
				WHERE IdAgent = @PrimaryIdAgent
					AND IdWebsite = @IdWebsite
				)

		IF @IdAccount=0
		BEGIN
			SET @IdAccount=1
		END	

		SET @IdAccount = ISNULL(@PrimaryIdAgent_IdAccount,@IdAccount)
	END

	IF (@IdListingStatus = 3)
	BEGIN
		SET @IdAccount = 774
	END

	SET @ELId = (SELECT MAX(Id)+1 FROM EnterListings_ManuallyEntered WITH (NOLOCK))

	IF (
			ISNULL(@IdListing, '') = ''
			OR @IdListing IS NULL
			)
	BEGIN
		SET @NewIdListing = (
				SELECT CASE WHEN (@IdAccountgroup <> 680) THEN CAST(@ClientIdWebsite AS NVARCHAR) + '-' + 'l' + '-' + CAST(@IdAccount AS NVARCHAR) + '-' + 'crm' + CAST(@ELId AS VARCHAR) + REPLACE(SUBSTRING(CONVERT(VARCHAR, @DateCreated, 23), 1, 10) ,'-','') + 'el'
					ELSE CAST(@IdAccount AS NVARCHAR) + '-' + 'crm' + CAST(@ELId AS VARCHAR) + REPLACE(SUBSTRING(CONVERT(VARCHAR, @DateCreated, 23), 1, 10) ,'-','') + 'el' END
				)
		SET @IdListing = @NewIdListing
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM [EnterListings_ManuallyEntered]
			WHERE IdListing = @IdListing
			)
	BEGIN
		SET @IsExists = 1
	END

	IF (
			(@IdListingStatus = 1)
			OR (@IdListingStatus = 4)
			OR (
				@IdWebsite = 756
				AND @IdListingStatus = 3
				)
			)
	BEGIN
		SET @ProcessStatus = 0
	END
	ELSE
	BEGIN
		SET @ProcessStatus = 2
	END

	BEGIN TRAN

	BEGIN TRY
		IF (@IsExists = 0)
		BEGIN
			INSERT INTO dbo.EnterListings_ManuallyEntered (
				[IdAccountGroup]
				,[IdAccount]
				,[IdListingType]
				,[IdListingStatus]
				,[IdPropertyType]
				,[IdListing]
				,[IdMLS]
				,[IdLanguage]
				,[BuiltYear]
				,[BuildingName]
				,[Address]
				,[UnitAptId]
				,[AddrDisplay]
				,[AddrCountry]
				,[AddrCity]
				,[AddrState]
				,[AddrZip]
				,[AddrNeighborhood]
				,[Subdivision]
				,[Price]
				,[RealEstateTaxAnnual]
				,[RealEstateTaxMonthly]
				,[ListedPrice]
				,[SoldPrice]
				,[SoldDate]
				,[Bedroom]
				,[BathsFull]
				,[BathsPartial]
				,[SqFeetInterior]
				,[LotAcreage]
				,[RoomsTotal]
				,[AreaDescription]
				,[SchoolDistrictId]
				,[SchoolElementary]
				,[SchoolHigh]
				,[SchoolMiddle]
				,[IdFinancialTimePeriod]
				,[ProcessStatus]
				,[DateCreated]
				,[IdAppuserContext]
				,[AddrStateAbbr]
				,[IsFeed]
				)
			SELECT @IdAccountGroup
				,@IdAccount
				,ISNULL(@IdListingType, '')
				,ISNULL(@IdListingStatus, '')
				,ISNULL(@IdPropertyType, '')
				,ISNULL(@IdListing, '')
				,ISNULL(@IdMLS, '')
				,ISNULL(@IdLanguage, '')
				,ISNULL(@BuiltYear, '')
				,ISNULL(@BuildingName, '')
				,ISNULL(@Address, '')
				,ISNULL(@UnitAptId, '')
				,ISNULL(@AddrDisplay, '')
				,ISNULL(@AddrCountry, '')
				,ISNULL(@AddrCity, '')
				,ISNULL(@AddrState, '')
				,ISNULL(@AddrZip, '')
				,ISNULL(@AddrNeighborhood, '')
				,ISNULL(@Subdivision, '')
				,ISNULL(@Price, '')
				,ISNULL(@RealEstateTaxAnnual, '')
				,ISNULL(@RealEstateTaxMonthly, '')
				,ISNULL(@ListedPrice, '')
				,ISNULL(@SoldPrice, '')
				,ISNULL(@SoldDate, '')
				,ISNULL(@Bedroom, '')
				,ISNULL(@BathsFull, '')
				,ISNULL(@BathsPartial, '')
				,ISNULL(@SqFeetInterior, '')
				,ISNULL(@LotAcreage, '0.0')
				,ISNULL(@RoomsTotal, '0.0')
				,ISNULL(@AreaDescription, '')
				,ISNULL(@SchoolDistrictId, '')
				,ISNULL(@SchoolElementary, '')
				,ISNULL(@SchoolHigh, '')
				,ISNULL(@SchoolMiddle, '')
				,ISNULL(@IdFinancialTimePeriod, '')
				,ISNULL(@ProcessStatus, '')
				,ISNULL(@DateCreated, '')
				,@IdAppUserContext
				,ISNULL(@AddrStateAbbr, '')
				,0

			INSERT INTO EnterListings_LocationIdRegion (
				IdListing
				,SRLevel
				,IdRegion
				)
			SELECT @IdListing
				,'Country'
				,@AddrCountryIdRegion
			
			UNION ALL
			
			SELECT @IdListing
				,'City'
				,@AddrCityIdRegion
			
			UNION ALL
			
			SELECT @IdListing
				,'State'
				,@AddrStateIdRegion
			
			UNION ALL
			
			SELECT @IdListing
				,'Zip'
				,@AddrZipIdRegion
			
			UNION ALL
			
			SELECT @IdListing
				,'Neighborhood'
				,@AddrNeighborhoodIdRegion

			IF EXISTS (
					SELECT TOP 1 1
					FROM @EnterListingsAgents
					)
			BEGIN
				INSERT INTO dbo.EnterListings_ManuallyEntered_Agents (
					[IdListing]
					,[IdAgent]
					,[AgentName]
					,[Phone1]
					,[Phone2]
					,[IdPhone1Type]
					,[IdPhone2Type]
					,[Email]
					,[IdRepresentation]
					,[Primary]
					)
				SELECT ISNULL(@IdListing, '')
					,ISNULL([IdAgent], '')
					,ISNULL([AgentName], '')
					,ISNULL([Phone1], '')
					,ISNULL([Phone2], '')
					,ISNULL([IdPhone1Type], '')
					,ISNULL([IdPhone2Type], '')
					,ISNULL([Email], '')
					,ISNULL([IdRepresentation], '')
					,ISNULL([Primary], '')
				FROM @EnterListingsAgents
				ORDER BY [Primary]

				IF NOT EXISTS (
						SELECT TOP 1 1
						FROM Log_EnterListings
						WHERE IsChangesPublished = 0
							AND IdListing = @IdListing
							AND Method = 'post'
							AND API_Call = 'Agent'
						)
					AND @ProcessStatus = 0
				BEGIN
					INSERT INTO Log_EnterListings (
						IdListing
						,DateCreated
						,IsChangesPublished
						,Method
						,API_Call
						)
					SELECT @IdListing
						,GETDATE()
						,0
						,'post'
						,'Agent'
				END

				IF (@IdListingType = 3)
				BEGIN
					IF NOT EXISTS (
							SELECT TOP 1 1
							FROM Log_EnterListings
							WHERE IsChangesPublished = 0
								AND IdListing = @IdListing
								AND Method = 'post'
								AND API_Call = 'Amenities'
							)
						AND @ProcessStatus = 0
					BEGIN
						INSERT INTO Log_EnterListings (
							IdListing
							,DateCreated
							,IsChangesPublished
							,Method
							,API_Call
							)
						SELECT @IdListing
							,GETDATE()
							,0
							,'post'
							,'Amenities'
					END
				END

			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM @EnterListingsOpenHouses
					)
			BEGIN
				INSERT INTO dbo.EnterListings_ManuallyEntered_OpenHouses (
					[IdListing]
					,[OpenHouseDate]
					,[IdOpenHouseTime]
					,[IdOpenHouseType]
					,[OpenHouseTime]
					,[OpenHouseURL]
					)
				SELECT ISNULL(@IdListing, '')
					,ISNULL([OpenHouseDate], '')
					,ISNULL([IdOpenHouseTime], '')
					,ISNULL([IdOpenHouseType], '')
					,ISNULL([OpenHouseTime], '')
					,ISNULL([OpenHouseURL], '')
				FROM @EnterListingsOpenHouses
			END

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM Log_EnterListings
					WHERE IsChangesPublished = 0
						AND IdListing = @IdListing
						AND Method = 'post'
						AND API_Call = 'Specification'
					)
				AND @ProcessStatus = 0
			BEGIN
				INSERT INTO Log_EnterListings (
					IdListing
					,DateCreated
					,IsChangesPublished
					,Method
					,API_Call
					)
				SELECT @IdListing
					,GETDATE()
					,0
					,'post'
					,'Specification'
			END
				SELECT @IdListing
		END
		ELSE
		BEGIN
			UPDATE dbo.EnterListings_ManuallyEntered
			SET [IdListingType] = ISNULL(@IdListingType, IdListingType)
				,[IdListingStatus] = ISNULL(@IdListingStatus, IdListingStatus)
				,[IdPropertyType] = ISNULL(@IdPropertyType, IdPropertyType)
				,[IdLanguage] = ISNULL(@IdLanguage, IdLanguage)
				,[BuiltYear] = ISNULL(@BuiltYear, BuiltYear)
				,[BuildingName] = ISNULL(@BuildingName, BuildingName)
				,[UnitAptId] = ISNULL(@UnitAptId, UnitAptId)
				,[Address] = ISNULL(@Address, Address)
				,[AddrDisplay] = ISNULL(@AddrDisplay, AddrDisplay)
				,[AddrCountry] = ISNULL(@AddrCountry, AddrCountry)
				,[AddrCity] = ISNULL(@AddrCity, AddrCity)
				,[AddrState] = ISNULL(@AddrState, AddrState)
				,[AddrZip] = ISNULL(@AddrZip, AddrZip)
				,[AddrNeighborhood] = ISNULL(@AddrNeighborhood, AddrNeighborhood)
				,[Subdivision] = ISNULL(@Subdivision, Subdivision)
				,[Price] = ISNULL(@Price, Price)
				,[RealEstateTaxAnnual] = ISNULL(@RealEstateTaxAnnual, RealEstateTaxAnnual)
				,[RealEstateTaxMonthly] = ISNULL(@RealEstateTaxMonthly, RealEstateTaxMonthly)
				,[ListedPrice] = ISNULL(@ListedPrice, ListedPrice)
				,[SoldPrice] = ISNULL(@SoldPrice, SoldPrice)
				,[SoldDate] = CASE 
					WHEN (@SoldDate = '1900-01-01 00:00:00.000')
						OR ISNULL(@SoldDate, '') = ''
						THEN NULL
					ELSE @SoldDate
					END
				,[Bedroom] = ISNULL(@Bedroom, Bedroom)
				,[BathsFull] = ISNULL(@BathsFull, BathsFull)
				,[BathsPartial] = ISNULL(@BathsPartial, BathsPartial)
				,[SqFeetInterior] = ISNULL(@SqFeetInterior, SqFeetInterior)
				,[LotAcreage] = ISNULL(@LotAcreage, LotAcreage)
				,[RoomsTotal] = ISNULL(@RoomsTotal, RoomsTotal)
				,[AreaDescription] = ISNULL(@AreaDescription, AreaDescription)
				,[SchoolDistrictId] = ISNULL(@SchoolDistrictId, SchoolDistrictId)
				,[SchoolElementary] = ISNULL(@SchoolElementary, SchoolElementary)
				,[SchoolHigh] = ISNULL(@SchoolHigh, SchoolHigh)
				,[SchoolMiddle] = ISNULL(@SchoolMiddle, SchoolMiddle)
				,[IdFinancialTimePeriod] = ISNULL(@IdFinancialTimePeriod, IdFinancialTimePeriod)
				,[ProcessStatus] = ISNULL(@ProcessStatus, ProcessStatus)
				,[AddrStateAbbr] = ISNULL(@AddrStateAbbr, AddrStateAbbr)
			WHERE [IdListing] = @IdListing
				AND [IdAccountGroup] = @IdAccountGroup

			--AND [IdAccount] = @IdAccount
			IF EXISTS (
					SELECT TOP 1 1
					FROM EnterListings_LocationIdRegion WITH (NOLOCK)
					WHERE IdListing = @IdListing
					)
			BEGIN
				DELETE
				FROM EnterListings_LocationIdRegion
				WHERE [IdListing] = @IdListing

				INSERT INTO EnterListings_LocationIdRegion (
					IdListing
					,SRLevel
					,IdRegion
					)
				SELECT @IdListing
					,'Country'
					,@AddrCountryIdRegion
				
				UNION ALL
				
				SELECT @IdListing
					,'City'
					,@AddrCityIdRegion
				
				UNION ALL
				
				SELECT @IdListing
					,'State'
					,@AddrStateIdRegion
				
				UNION ALL
				
				SELECT @IdListing
					,'Zip'
					,@AddrZipIdRegion
				
				UNION ALL
				
				SELECT @IdListing
					,'Neighborhood'
					,@AddrNeighborhoodIdRegion
			END
			ELSE
			BEGIN
				INSERT INTO EnterListings_LocationIdRegion (
					IdListing
					,SRLevel
					,IdRegion
					)
				SELECT @IdListing
					,'Country'
					,@AddrCountryIdRegion
				
				UNION ALL
				
				SELECT @IdListing
					,'City'
					,@AddrCityIdRegion
				
				UNION ALL
				
				SELECT @IdListing
					,'State'
					,@AddrStateIdRegion
				
				UNION ALL
				
				SELECT @IdListing
					,'Zip'
					,@AddrZipIdRegion
				
				UNION ALL
				
				SELECT @IdListing
					,'Neighborhood'
					,@AddrNeighborhoodIdRegion
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM @EnterListingsAgents
					)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM EnterListings_ManuallyEntered_Agents
						WHERE [IdListing] = @IdListing
						)
				BEGIN
					DELETE
					FROM EnterListings_ManuallyEntered_Agents
					WHERE [IdListing] = @IdListing

					INSERT INTO EnterListings_ManuallyEntered_Agents (
						[IdListing]
						,[IdAgent]
						,[AgentName]
						,[Phone1]
						,[Phone2]
						,[IdPhone1Type]
						,[IdPhone2Type]
						,[Email]
						,[IdRepresentation]
						,[Primary]
						)
					SELECT ISNULL(@IdListing, '')
						,ISNULL([IdAgent], '')
						,ISNULL([AgentName], '')
						,ISNULL([Phone1], '')
						,ISNULL([Phone2], '')
						,ISNULL([IdPhone1Type], '')
						,ISNULL([IdPhone2Type], '')
						,ISNULL([Email], '')
						,ISNULL([IdRepresentation], '')
						,ISNULL([Primary], '')
					FROM @EnterListingsAgents
					ORDER BY [Primary]
				END
				ELSE
				BEGIN
					INSERT INTO EnterListings_ManuallyEntered_Agents (
						[IdListing]
						,[IdAgent]
						,[AgentName]
						,[Phone1]
						,[Phone2]
						,[IdPhone1Type]
						,[IdPhone2Type]
						,[Email]
						,[IdRepresentation]
						,[Primary]
						)
					SELECT ISNULL(@IdListing, '')
						,ISNULL([IdAgent], '')
						,ISNULL([AgentName], '')
						,ISNULL([Phone1], '')
						,ISNULL([Phone2], '')
						,ISNULL([IdPhone1Type], '')
						,ISNULL([IdPhone2Type], '')
						,ISNULL([Email], '')
						,ISNULL([IdRepresentation], '')
						,ISNULL([Primary], '')
					FROM @EnterListingsAgents
					ORDER BY [Primary]
				END

				IF NOT EXISTS (
						SELECT TOP 1 1
						FROM Log_EnterListings
						WHERE IsChangesPublished = 0
							AND IdListing = @IdListing
							--	AND Method = 'put'
							AND API_Call = 'Agent'
						)
					AND @ProcessStatus = 0
				BEGIN
					INSERT INTO Log_EnterListings (
						IdListing
						,DateCreated
						,IsChangesPublished
						,Method
						,API_Call
						)
					SELECT @IdListing
						,GETDATE()
						,0
						,'put'
						,'Agent'
				END

				IF (@IdListingType = 3)
				BEGIN
					IF NOT EXISTS (
							SELECT TOP 1 1
							FROM Log_EnterListings
							WHERE IsChangesPublished = 0
								AND IdListing = @IdListing
								AND API_Call = 'Amenities'
							)
						AND @ProcessStatus = 0
					BEGIN
						INSERT INTO Log_EnterListings (
							IdListing
							,DateCreated
							,IsChangesPublished
							,Method
							,API_Call
							)
						SELECT @IdListing
							,GETDATE()
							,0
							,'post'
							,'Amenities'
					END
				END

			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM @EnterListingsOpenHouses
					)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM EnterListings_ManuallyEntered_OpenHouses
						WHERE [IdListing] = @IdListing
						)
				BEGIN
					DELETE
					FROM EnterListings_ManuallyEntered_OpenHouses
					WHERE [IdListing] = @IdListing

					INSERT INTO EnterListings_ManuallyEntered_OpenHouses (
						[IdListing]
						,[OpenHouseDate]
						,[IdOpenHouseTime]
						,[IdOpenHouseType]
						,[OpenHouseTime]
						,[OpenHouseURL]
						)
					SELECT ISNULL(@IdListing, '')
						,ISNULL([OpenHouseDate], '')
						,ISNULL([IdOpenHouseTime], '')
						,ISNULL([IdOpenHouseType], '')
						,ISNULL([OpenHouseTime], '')
						,ISNULL([OpenHouseURL], '')
					FROM @EnterListingsOpenHouses
				END
				ELSE
				BEGIN
					INSERT INTO EnterListings_ManuallyEntered_OpenHouses (
						[IdListing]
						,[OpenHouseDate]
						,[IdOpenHouseTime]
						,[IdOpenHouseType]
						,[OpenHouseTime]
						,[OpenHouseURL]
						)
					SELECT ISNULL(@IdListing, '')
						,ISNULL([OpenHouseDate], '')
						,ISNULL([IdOpenHouseTime], '')
						,ISNULL([IdOpenHouseType], '')
						,ISNULL([OpenHouseTime], '')
						,ISNULL([OpenHouseURL], '')
					FROM @EnterListingsOpenHouses
				END
			END

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM Log_EnterListings
					WHERE IsChangesPublished = 0
						AND IdListing = @IdListing
						--	AND Method = 'put'
						AND API_Call = 'Specification'
					)
				AND @ProcessStatus = 0
			BEGIN
				INSERT INTO Log_EnterListings (
					IdListing
					,DateCreated
					,IsChangesPublished
					,Method
					,API_Call
					)
				SELECT @IdListing
					,GETDATE()
					,0
					,'put'
					,'Specification'
			END
			SELECT @IdListing
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM @EnterListingsMultimedia
				)
		BEGIN
			IF (ISNULL(@IdListing, '') <> '')
			BEGIN
				EXEC [usp_CRM_SaveMultimedia_EnterListings] @IdAccountGroup = @IdAccountGroup
					,@IdAccount = @IdAccount
					,@IdListing = @IdListing
					,@EnterListingsMultimedia = @EnterListingsMultimedia
			END
		END

		IF ISNULL(@IdAmenities, '') <> ''
		BEGIN
			IF (ISNULL(@IdListing, '') <> '')
			BEGIN
				EXEC [usp_CRM_SaveAmenities_EnterListings] @IdAccountGroup = @IdAccountGroup
					,@IdAccount = @IdAccount
					,@IdListing = @IdListing
					,@IdAmenities = @IdAmenities
			END
		END

		COMMIT TRAN
	END TRY

	BEGIN CATCH
		ROLLBACK TRAN
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveSpecification_EnterListings
	TO [crm]