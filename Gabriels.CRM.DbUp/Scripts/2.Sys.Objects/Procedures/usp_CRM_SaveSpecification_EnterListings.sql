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
	,@Price [money]
	,@RealEstateTaxAnnual [money] = NULL
	,@RealEstateTaxMonthly [money] = NULL
	,@ListedPrice [money] = NULL
	,@SoldPrice [money] = NULL
	,@SoldDate [datetime] = NULL
	,@Bedroom [int]
	,@BathsFull [int] = NULL
	,@BathsPartial [int] = NULL
	,@SqFootAveragePrice [money] = NULL
	,@LotAcreage [decimal] (18,4) = NULL
	,@LotSize [nvarchar] (50) = NULL
	,@RoomsTotal [decimal] (18,2) = NULL
	,@AreaDescription [nvarchar] (4000) = NULL
	,@SchoolDistrictId [nvarchar] (50) = NULL
	,@SchoolElementary [nvarchar] (100) = NULL
	,@SchoolHigh [nvarchar] (100) = NULL
	,@SchoolMiddle [nvarchar] (100) = NULL
	,@IdFinancialTimePeriod INT = NULL
	,@ProcessStatus INT = 0
	,@DateCreated DATETIME = NULL
	,@IdRepresentation [int]
	,@EnterListingsAgents EnterListingsAgentsTVP READONLY
	,@EnterListingsOpenHouses EnterListingsOpenHousesTVP READONLY
	,@EnterListingsMultimedia EnterListingsMultimediaTVP READONLY
	,@IdAmenities VARCHAR(MAX) = NULL
AS
BEGIN
	DECLARE @IsManual BIT = 0
		,@NewIdListing NVARCHAR(300)
		,@ClientIdWebsite INT

	IF ISNULL(@DateCreated, '') = ''
	BEGIN
		SET @DateCreated = GETDATE()
	END

	SELECT @ClientIdWebsite = ClientIdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF ISNULL(@IdListing, '') <> ''
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM EnterListings_ManuallyEntered
				WHERE IdListing = @IdListing
				)
		BEGIN
			SET @IsManual = 1
		END
	END

	IF ISNULL(@IdListing, '') = ''
	BEGIN
		SET @NewIdListing = (
				SELECT CAST(@ClientIdWebsite AS NVARCHAR) + '-' + 'l' + '-' + CAST(@IdAccount AS NVARCHAR) + '-' + REPLACE(REPLACE(REPLACE(SUBSTRING(CONVERT(VARCHAR, @DateCreated, 121), 1, 10) + LTRIM(RTRIM(SUBSTRING(CONVERT(VARCHAR, @DateCreated, 121), 11, LEN(CONVERT(VARCHAR, @DateCreated, 121)) - 1))), '-', ''), ':', ''), '.', '')
				)
	END

	IF ISNULL(@IdListing, '') = ''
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
			,[SqFootAveragePrice]
			,[LotAcreage]
			,[LotSize]
			,[RoomsTotal]
			,[AreaDescription]
			,[SchoolDistrictId]
			,[SchoolElementary]
			,[SchoolHigh]
			,[SchoolMiddle]
			,[IdFinancialTimePeriod]
			,[ProcessStatus]
			,[DateCreated]
			,[IdRepresentation]
			)
		SELECT @IdAccountGroup
			,@IdAccount
			,ISNULL(@IdListingType, '')
			,ISNULL(@IdListingStatus, '')
			,ISNULL(@IdPropertyType, '')
			,ISNULL(@NewIdListing, '')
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
			,ISNULL(@SqFootAveragePrice, '')
			,ISNULL(@LotAcreage, '0.0')
			,ISNULL(@LotSize, '')
			,ISNULL(@RoomsTotal, '0.0')
			,ISNULL(@AreaDescription, '')
			,ISNULL(@SchoolDistrictId, '')
			,ISNULL(@SchoolElementary, '')
			,ISNULL(@SchoolHigh, '')
			,ISNULL(@SchoolMiddle, '')
			,ISNULL(@IdFinancialTimePeriod, '')
			,ISNULL(@ProcessStatus, '')
			,ISNULL(@DateCreated, '')
			,ISNULL(@IdRepresentation,'')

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
				)
			SELECT ISNULL(@NewIdListing, '')
				,ISNULL([IdAgent], '')
				,ISNULL([AgentName], '')
				,ISNULL([Phone1], '')
				,ISNULL([Phone2], '')
				,ISNULL([IdPhone1Type], '')
				,ISNULL([IdPhone2Type], '')
				,ISNULL([Email], '')
			FROM @EnterListingsAgents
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
				)
			SELECT ISNULL(@NewIdListing, '')
				,ISNULL([OpenHouseDate], '')
				,ISNULL([IdOpenHouseTime], '')
				,ISNULL([IdOpenHouseType], '')
			FROM @EnterListingsOpenHouses
		END
	END
	ELSE IF (@IsManual = 1)
	BEGIN
		UPDATE dbo.EnterListings_ManuallyEntered
		SET [IdListingType] = ISNULL(@IdListingType, IdListingType)
			,[IdListingStatus] = ISNULL(@IdListingStatus, IdListingStatus)
			,[IdPropertyType] = ISNULL(@IdPropertyType, IdPropertyType)
			,[IdLanguage] = ISNULL(@IdLanguage, IdLanguage)
			,[BuiltYear] = ISNULL(@BuiltYear, BuiltYear)
			,[BuildingName] = ISNULL(@BuildingName, BuildingName)
			,[UnitAptId] = ISNULL(@UnitAptId, UnitAptId)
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
			,[SoldDate] = ISNULL(@SoldDate, SoldDate)
			,[Bedroom] = ISNULL(@Bedroom, Bedroom)
			,[BathsFull] = ISNULL(@BathsFull, BathsFull)
			,[BathsPartial] = ISNULL(@BathsPartial, BathsPartial)
			,[SqFootAveragePrice] = ISNULL(@SqFootAveragePrice, SqFootAveragePrice)
			,[LotAcreage] = ISNULL(@LotAcreage, LotAcreage)
			,[LotSize] = ISNULL(@LotSize, LotSize)
			,[RoomsTotal] = ISNULL(@RoomsTotal, RoomsTotal)
			,[AreaDescription] = ISNULL(@AreaDescription, AreaDescription)
			,[SchoolDistrictId] = ISNULL(@SchoolDistrictId, SchoolDistrictId)
			,[SchoolElementary] = ISNULL(@SchoolElementary, SchoolElementary)
			,[SchoolHigh] = ISNULL(@SchoolHigh, SchoolHigh)
			,[SchoolMiddle] = ISNULL(@SchoolMiddle, SchoolMiddle)
			,[IdFinancialTimePeriod] = ISNULL(@IdFinancialTimePeriod, IdFinancialTimePeriod)
			,[IdRepresentation] = ISNULL(@IdRepresentation, IdRepresentation)
		WHERE [IdListing] = @IdListing
			AND [IdAccountGroup] = @IdAccountGroup
			AND [IdAccount] = @IdAccount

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
					)
				SELECT ISNULL(@IdListing, '')
					,ISNULL([IdAgent], '')
					,ISNULL([AgentName], '')
					,ISNULL([Phone1], '')
					,ISNULL([Phone2], '')
					,ISNULL([IdPhone1Type], '')
					,ISNULL([IdPhone2Type], '')
					,ISNULL([Email], '')
				FROM @EnterListingsAgents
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
					)
				SELECT ISNULL(@IdListing, '')
					,ISNULL([IdAgent], '')
					,ISNULL([AgentName], '')
					,ISNULL([Phone1], '')
					,ISNULL([Phone2], '')
					,ISNULL([IdPhone1Type], '')
					,ISNULL([IdPhone2Type], '')
					,ISNULL([Email], '')
				FROM @EnterListingsAgents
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
					)
				SELECT ISNULL(@IdListing, '')
					,ISNULL([OpenHouseDate], '')
					,ISNULL([IdOpenHouseTime], '')
					,ISNULL([IdOpenHouseType], '')
				FROM @EnterListingsOpenHouses
			END
			ELSE
			BEGIN
				INSERT INTO EnterListings_ManuallyEntered_OpenHouses (
					[IdListing]
					,[OpenHouseDate]
					,[IdOpenHouseTime]
					,[IdOpenHouseType]
					)
				SELECT ISNULL(@IdListing, '')
					,ISNULL([OpenHouseDate], '')
					,ISNULL([IdOpenHouseTime], '')
					,ISNULL([IdOpenHouseType], '')
				FROM @EnterListingsOpenHouses
			END
		END
	END
	ELSE IF (@IsManual = 0)
	BEGIN
		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM dbo.EnterListings_Edited
				WHERE IdListing = @IdListing
				)
		BEGIN
			INSERT INTO dbo.EnterListings_Edited (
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
				,[SqFootAveragePrice]
				,[LotAcreage]
				,[LotSize]
				,[RoomsTotal]
				,[AreaDescription]
				,[SchoolDistrictId]
				,[SchoolElementary]
				,[SchoolHigh]
				,[SchoolMiddle]
				,[IdFinancialTimePeriod]
				,[ProcessStatus]
				,[DateCreated]
				,[IdRepresentation]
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
				,ISNULL(@SqFootAveragePrice, '')
				,ISNULL(@LotAcreage, '0.0')
				,ISNULL(@LotSize, '')
				,ISNULL(@RoomsTotal, '0.0')
				,ISNULL(@AreaDescription, '')
				,ISNULL(@SchoolDistrictId, '')
				,ISNULL(@SchoolElementary, '')
				,ISNULL(@SchoolHigh, '')
				,ISNULL(@SchoolMiddle, '')
				,ISNULL(@IdFinancialTimePeriod, '')
				,ISNULL(@ProcessStatus, '')
				,ISNULL(@DateCreated, '')
				,ISNULL(@IdRepresentation, '')

			IF EXISTS (
					SELECT TOP 1 1
					FROM @EnterListingsAgents
					)
			BEGIN
				INSERT INTO dbo.EnterListings_Edited_Agents (
					[IdListing]
					,[IdAgent]
					,[AgentName]
					,[Phone1]
					,[Phone2]
					,[IdPhone1Type]
					,[IdPhone2Type]
					,[Email]
					)
				SELECT ISNULL(@IdListing, '')
					,ISNULL([IdAgent], '')
					,ISNULL([AgentName], '')
					,ISNULL([Phone1], '')
					,ISNULL([Phone2], '')
					,ISNULL([IdPhone1Type], '')
					,ISNULL([IdPhone2Type], '')
					,ISNULL([Email], '')
				FROM @EnterListingsAgents
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM @EnterListingsOpenHouses
					)
			BEGIN
				INSERT INTO dbo.EnterListings_Edited_OpenHouses (
					[IdListing]
					,[OpenHouseDate]
					,[IdOpenHouseTime]
					,[IdOpenHouseType]
					)
				SELECT ISNULL(@IdListing, '')
					,ISNULL([OpenHouseDate], '')
					,ISNULL([IdOpenHouseTime], '')
					,ISNULL([IdOpenHouseType], '')
				FROM @EnterListingsOpenHouses
			END
		END
		ELSE
		BEGIN
			UPDATE dbo.EnterListings_Edited
			SET [IdListingType] = ISNULL(@IdListingType, IdListingType)
				,[IdListingStatus] = ISNULL(@IdListingStatus, IdListingStatus)
				,[IdPropertyType] = ISNULL(@IdPropertyType, IdPropertyType)
				,[IdLanguage] = ISNULL(@IdLanguage, IdLanguage)
				,[BuiltYear] = ISNULL(@BuiltYear, BuiltYear)
				,[BuildingName] = ISNULL(@BuildingName, BuildingName)
				,[UnitAptId] = ISNULL(@UnitAptId, UnitAptId)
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
				,[SoldDate] = ISNULL(@SoldDate, SoldDate)
				,[Bedroom] = ISNULL(@Bedroom, Bedroom)
				,[BathsFull] = ISNULL(@BathsFull, BathsFull)
				,[BathsPartial] = ISNULL(@BathsPartial, BathsPartial)
				,[SqFootAveragePrice] = ISNULL(@SqFootAveragePrice, SqFootAveragePrice)
				,[LotAcreage] = ISNULL(@LotAcreage, LotAcreage)
				,[LotSize] = ISNULL(@LotSize, LotSize)
				,[RoomsTotal] = ISNULL(@RoomsTotal, RoomsTotal)
				,[AreaDescription] = ISNULL(@AreaDescription, AreaDescription)
				,[SchoolDistrictId] = ISNULL(@SchoolDistrictId, SchoolDistrictId)
				,[SchoolElementary] = ISNULL(@SchoolElementary, SchoolElementary)
				,[SchoolHigh] = ISNULL(@SchoolHigh, SchoolHigh)
				,[SchoolMiddle] = ISNULL(@SchoolMiddle, SchoolMiddle)
				,[IdFinancialTimePeriod] = ISNULL(@IdFinancialTimePeriod, IdFinancialTimePeriod)
				,[IdRepresentation] = ISNULL(@IdRepresentation, IdRepresentation)
			WHERE IdListing = @IdListing
				AND [IdAccountGroup] = @IdAccountGroup
				AND [IdAccount] = @IdAccount

			IF EXISTS (
					SELECT TOP 1 1
					FROM @EnterListingsAgents
					)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM EnterListings_Edited_Agents
						WHERE IdListing = @IdListing
						)
				BEGIN
					DELETE
					FROM EnterListings_Edited_Agents
					WHERE IdListing = @IdListing

					INSERT INTO EnterListings_Edited_Agents (
						[IdListing]
						,[IdAgent]
						,[AgentName]
						,[Phone1]
						,[Phone2]
						,[IdPhone1Type]
						,[IdPhone2Type]
						,[Email]
						)
					SELECT ISNULL(@IdListing, '')
						,ISNULL([IdAgent], '')
						,ISNULL([AgentName], '')
						,ISNULL([Phone1], '')
						,ISNULL([Phone2], '')
						,ISNULL([IdPhone1Type], '')
						,ISNULL([IdPhone2Type], '')
						,ISNULL([Email], '')
					FROM @EnterListingsAgents
				END
				ELSE
				BEGIN
					INSERT INTO EnterListings_Edited_Agents (
						[IdListing]
						,[IdAgent]
						,[AgentName]
						,[Phone1]
						,[Phone2]
						,[IdPhone1Type]
						,[IdPhone2Type]
						,[Email]
						)
					SELECT ISNULL(@IdListing, '')
						,ISNULL([IdAgent], '')
						,ISNULL([AgentName], '')
						,ISNULL([Phone1], '')
						,ISNULL([Phone2], '')
						,ISNULL([IdPhone1Type], '')
						,ISNULL([IdPhone2Type], '')
						,ISNULL([Email], '')
					FROM @EnterListingsAgents
				END
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM @EnterListingsOpenHouses
					)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM EnterListings_Edited_OpenHouses
						WHERE IdListing = @IdListing
						)
				BEGIN
					DELETE
					FROM EnterListings_Edited_OpenHouses
					WHERE IdListing = @IdListing

					INSERT INTO EnterListings_Edited_OpenHouses (
						[IdListing]
						,[OpenHouseDate]
						,[IdOpenHouseTime]
						,[IdOpenHouseType]
						)
					SELECT ISNULL(@IdListing, '')
						,ISNULL([OpenHouseDate], '')
						,ISNULL([IdOpenHouseTime], '')
						,ISNULL([IdOpenHouseType], '')
					FROM @EnterListingsOpenHouses
				END
				ELSE
				BEGIN
					INSERT INTO EnterListings_Edited_OpenHouses (
						[IdListing]
						,[OpenHouseDate]
						,[IdOpenHouseTime]
						,[IdOpenHouseType]
						)
					SELECT ISNULL(@IdListing, '')
						,ISNULL([OpenHouseDate], '')
						,ISNULL([IdOpenHouseTime], '')
						,ISNULL([IdOpenHouseType], '')
					FROM @EnterListingsOpenHouses
				END
			END
		END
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
				,@IsManual = @IsManual
		END

		IF (ISNULL(@NewIdListing, '') <> '')
		BEGIN
			SET @IsManual = 1

			EXEC [usp_CRM_SaveMultimedia_EnterListings] @IdAccountGroup = @IdAccountGroup
				,@IdAccount = @IdAccount
				,@IdListing = @NewIdListing
				,@EnterListingsMultimedia = @EnterListingsMultimedia
				,@IsManual = @IsManual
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
				,@IsManual = @IsManual
		END

		IF (ISNULL(@NewIdListing, '') <> '')
		BEGIN
			SET @IsManual = 1

			EXEC [usp_CRM_SaveAmenities_EnterListings] @IdAccountGroup = @IdAccountGroup
				,@IdAccount = @IdAccount
				,@IdListing = @NewIdListing
				,@IdAmenities = @IdAmenities
				,@IsManual = @IsManual
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveSpecification_EnterListings
	TO [crm]