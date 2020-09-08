SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddUpdateBuyerPreference') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddUpdateBuyerPreference
GO

CREATE PROCEDURE usp_CRM_AddUpdateBuyerPreference (
	@IdContact INT
	,@Bedrooms INT = NULL
	,@Bathrooms INT = NULL
	,@MinPriceResidential DECIMAL(18, 0) = NULL
	,@MaxPriceResidential DECIMAL(18, 0) = NULL
	,@MinSqFtResidential DECIMAL(18, 0) = NULL
	,@MaxSqFtResidential DECIMAL(18, 0) = NULL
	,@MinPriceCommercial DECIMAL(18, 0) = NULL
	,@MaxPriceCommercial DECIMAL(18, 0) = NULL
	,@MinSqFtCommercial DECIMAL(18, 0) = NULL
	,@MaxSqFtCommercial DECIMAL(18, 0) = NULL
	,@LotAcreage NVARCHAR(25) = NULL
	,@IsDoormanRequired BIT = NULL
	,@PetsAllowed BIT = NULL
	,@IsPrimaryResidence BIT = NULL
	,@IsIncomeProperty BIT = NULL
	,@IsCurrentlyRenting BIT = NULL
	,@MinCeilingHeight DECIMAL(18, 0) = NULL
	,@MaxCeilingHeight DECIMAL(18, 0) = NULL
	,@HasLoadingDock BIT = NULL
	,@MinPercentageOfOffice DECIMAL(18, 0) = NULL
	,@MaxPercentageOfOffice DECIMAL(18, 0) = NULL
	,@MinCapRate NUMERIC(5, 2) = NULL
	,@MaxCapRate NUMERIC(5, 2) = NULL
	,@IdLevelOfInterest INT = NULL
	,@ResidentialBudget DECIMAL(14, 2) = 0
	,@CommercialBudget DECIMAL(14, 2) = 0
	,@IdPropertyPurpose INT = NULL
	)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM BuyerPreference
			WHERE IdContact = @IdContact
			)
	BEGIN
		UPDATE BuyerPreference
		SET Bedrooms = ISNULL(@Bedrooms, Bedrooms)
			,Bathrooms = ISNULL(@Bathrooms, Bathrooms)
			,MinPriceResidential = CASE 
				WHEN @MinPriceResidential >= 0
					THEN ISNULL(@MinPriceResidential, MinPriceResidential)
				ELSE NULL
				END
			,MaxPriceResidential = CASE 
				WHEN @MaxPriceResidential >= 0
					THEN ISNULL(@MaxPriceResidential, MaxPriceResidential)
				ELSE NULL
				END
			,MinSqFtResidential = CASE 
				WHEN @MinSqFtResidential >= 0
					THEN ISNULL(@MinSqFtResidential, MinSqFtResidential)
				ELSE NULL
				END
			,MaxSqFtResidential = CASE 
				WHEN @MaxSqFtResidential >= 0
					THEN ISNULL(@MaxSqFtResidential, MaxSqFtResidential)
				ELSE NULL
				END
			,MinPriceCommercial = CASE 
				WHEN @MinPriceCommercial >= 0
					THEN ISNULL(@MinPriceCommercial, MinPriceCommercial)
				ELSE NULL
				END
			,MaxPriceCommercial = CASE 
				WHEN @MaxPriceCommercial >= 0
					THEN ISNULL(@MaxPriceCommercial, MaxPriceCommercial)
				ELSE NULL
				END
			,MinSqFtCommercial = CASE 
				WHEN @MinSqFtCommercial >= 0
					THEN ISNULL(@MinSqFtCommercial, MinSqFtCommercial)
				ELSE NULL
				END
			,MaxSqFtCommercial = CASE 
				WHEN @MaxSqFtCommercial >= 0
					THEN ISNULL(@MaxSqFtCommercial, MaxSqFtCommercial)
				ELSE NULL
				END
			,LotAcreage = ISNULL(@LotAcreage, LotAcreage)
			,IsDoormanRequired = ISNULL(@IsDoormanRequired, IsDoormanRequired)
			,PetsAllowed = ISNULL(@PetsAllowed, PetsAllowed)
			,IsPrimaryResidence = ISNULL(@IsPrimaryResidence, IsPrimaryResidence)
			,IsIncomeProperty = ISNULL(@IsIncomeProperty, IsIncomeProperty)
			,IsCurrentlyRenting = ISNULL(@IsCurrentlyRenting, IsCurrentlyRenting)
			,MinCeilingHeight = CASE 
				WHEN @MinCeilingHeight >= 0
					THEN ISNULL(@MinCeilingHeight, MinCeilingHeight)
				ELSE NULL
				END
			,MaxCeilingHeight = CASE 
				WHEN @MaxCeilingHeight >= 0
					THEN ISNULL(@MaxCeilingHeight, MaxCeilingHeight)
				ELSE NULL
				END
			,HasLoadingDock = ISNULL(@HasLoadingDock, HasLoadingDock)
			,MinPercentageOfOffice = CASE 
				WHEN @MinPercentageOfOffice >= 0
					THEN ISNULL(@MinPercentageOfOffice, MinPercentageOfOffice)
				ELSE NULL
				END
			,MaxPercentageOfOffice = CASE 
				WHEN @MaxPercentageOfOffice >= 0
					THEN ISNULL(@MaxPercentageOfOffice, MaxPercentageOfOffice)
				ELSE NULL
				END
			,MinCapRate = CASE 
				WHEN @MinCapRate >= 0
					THEN ISNULL(@MinCapRate, MinCapRate)
				ELSE NULL
				END
			,MaxCapRate = CASE 
				WHEN @MaxCapRate >= 0
					THEN ISNULL(@MaxCapRate, MaxCapRate)
				ELSE NULL
				END
			,IdLevelOfInterest = ISNULL(@IdLevelOfInterest, IdLevelOfInterest)
			,ResidentialBudget = CASE 
				WHEN @ResidentialBudget >= 0
					THEN ISNULL(@ResidentialBudget, ResidentialBudget)
				ELSE NULL
				END
			,CommercialBudget = CASE 
				WHEN @CommercialBudget >= 0
					THEN ISNULL(@CommercialBudget, CommercialBudget)
				ELSE NULL
				END
			,IdPropertyPurpose = CASE 
				WHEN @IdPropertyPurpose = - 1
					THEN NULL
				ELSE ISNULL(@IdPropertyPurpose, IdPropertyPurpose)
				END
		WHERE IdContact = @IdContact
	END
	ELSE
	BEGIN
		INSERT INTO BuyerPreference (
			IdContact
			,Bedrooms
			,Bathrooms
			,MinPriceResidential
			,MaxPriceResidential
			,MinSqFtResidential
			,MaxSqFtResidential
			,LotAcreage
			,IsDoormanRequired
			,PetsAllowed
			,IsPrimaryResidence
			,IsIncomeProperty
			,IsCurrentlyRenting
			,MinCeilingHeight
			,MaxCeilingHeight
			,HasLoadingDock
			,MinPercentageOfOffice
			,MaxPercentageOfOffice
			,MinCapRate
			,MaxCapRate
			,MinPriceCommercial
			,MaxPriceCommercial
			,MinSqFtCommercial
			,MaxSqFtCommercial
			,IdLevelOfInterest
			,ResidentialBudget
			,CommercialBudget
			,IdPropertyPurpose
			)
		SELECT @IdContact
			,@Bedrooms
			,@Bathrooms
			,@MinPriceResidential
			,@MaxPriceResidential
			,@MinSqFtResidential
			,@MaxSqFtResidential
			,@LotAcreage
			,@IsDoormanRequired
			,@PetsAllowed
			,@IsPrimaryResidence
			,@IsIncomeProperty
			,@IsCurrentlyRenting
			,@MinCeilingHeight
			,@MaxCeilingHeight
			,@HasLoadingDock
			,@MinPercentageOfOffice
			,@MaxPercentageOfOffice
			,@MinCapRate
			,@MaxCapRate
			,@MinPriceCommercial
			,@MaxPriceCommercial
			,@MinSqFtCommercial
			,@MaxSqFtCommercial
			,@IdLevelOfInterest
			,@ResidentialBudget
			,@CommercialBudget
			,@IdPropertyPurpose
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddUpdateBuyerPreference
	TO [crm]