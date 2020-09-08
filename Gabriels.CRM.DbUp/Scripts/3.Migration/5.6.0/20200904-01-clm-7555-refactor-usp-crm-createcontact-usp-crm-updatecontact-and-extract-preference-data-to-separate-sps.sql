IF OBJECT_ID('ContactPreference') IS NOT NULL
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
		,AutoUpdateProfileDateTime
		)
	SELECT A.IdContact
		,A.Bedrooms
		,A.Bathrooms
		,A.MinPriceResidential
		,A.MaxPriceResidential
		,A.MinSqFtResidential
		,A.MaxSqFtResidential
		,A.LotAcreage
		,A.IsDoormanRequired
		,A.PetsAllowed
		,A.IsPrimaryResidence
		,A.IsIncomeProperty
		,A.IsCurrentlyRenting
		,A.MinCeilingHeight
		,A.MaxCeilingHeight
		,A.HasLoadingDock
		,A.MinPercentageOfOffice
		,A.MaxPercentageOfOffice
		,A.MinCapRate
		,A.MaxCapRate
		,A.MinPriceCommercial
		,A.MaxPriceCommercial
		,A.MinSqFtCommercial
		,A.MaxSqFtCommercial
		,A.IdLevelOfInterest
		,A.ResidentialBudget
		,A.CommercialBudget
		,A.IdPropertyPurpose
		,A.AutoUpdateProfileDateTime
	FROM ContactPreference A
	LEFT JOIN BuyerPreference B ON A.IdContact = B.IdContact
	WHERE B.IdContact IS NULL

	DROP TABLE ContactPreference
END
GO

IF OBJECT_ID('Archive_ContactPreference_Upload') IS NOT NULL
BEGIN
	INSERT INTO Archive_BuyerPreference_Upload (
		DateAdded
		,IdContact
		,ResidentialBudget
		,CommercialBudget
		)
	SELECT A.DateAdded
		,A.IdContact
		,A.ResidentialBudget
		,A.CommercialBudget
	FROM Archive_ContactPreference_Upload A
	LEFT JOIN Archive_BuyerPreference_Upload B ON A.IdContact = B.IdContact
		AND A.DateAdded = B.DateAdded
	WHERE B.IdContact IS NULL

	DROP TABLE Archive_ContactPreference_Upload
END
GO
