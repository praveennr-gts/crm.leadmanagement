DECLARE @IdLevelOfInterest TABLE (IdLevelOfInterest INT)

INSERT INTO Configuration_LevelOfInterest ([Name])
OUTPUT INSERTED.IdLevelOfInterest
INTO @IdLevelOfInterest
SELECT A.[Name]
FROM (
	SELECT 'Less Than 30 Days' [Name]
	
	UNION ALL
	
	SELECT '30 to 90 Days'
	
	UNION ALL
	
	SELECT '3 to 6 Months'
	
	UNION ALL
	
	SELECT '6 Months to 1 Year'
	
	UNION ALL
	
	SELECT 'More Than 1 Year'
	) A
LEFT JOIN Configuration_LevelOfInterest B ON A.[Name] = B.[Name]
WHERE B.[Name] IS NULL

UPDATE A
SET A.[Key] = CAST(A.IdLevelOfInterest AS VARCHAR(10)) + '-' + dbo.fn_GenerateSlug(A.[Name])
FROM Configuration_LevelOfInterest A
INNER JOIN @IdLevelOfInterest B ON A.IdLevelOfInterest = B.IdLevelOfInterest

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_LevelOfInterest_Website
		WHERE IdWebsite = 0
		)
	INSERT INTO Configuration_LevelOfInterest_Website (
		IdWebsite
		,IdLevelOfInterest
		)
	SELECT 0
		,A.IdLevelOfInterest
	FROM Configuration_LevelOfInterest A
	LEFT JOIN Configuration_LevelOfInterest_Website B ON A.IdLevelOfInterest = B.IdLevelOfInterest
		AND B.IdWebsite = 0
	WHERE B.IdWebsite IS NULL
		AND A.[Name] IN (
			'Less Than 30 Days'
			,'30 to 90 Days'
			,'3 to 6 Months'
			,'6 Months to 1 Year'
			,'More Than 1 Year'
			)

IF OBJECT_ID('usp_CRM_AddUpdateLandlordPreference') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_CRM_AddUpdateLandlordPreference
END

IF OBJECT_ID('usp_CRM_AddUpdateRenterPreference') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_CRM_AddUpdateRenterPreference
END

IF OBJECT_ID('usp_CRM_AddUpdateSellerPreference') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_CRM_AddUpdateSellerPreference
END

IF OBJECT_ID('usp_CRM_DeleteLandlordPreference') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_CRM_DeleteLandlordPreference
END

IF OBJECT_ID('usp_CRM_DeleteRenterPreference') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_CRM_DeleteRenterPreference
END

IF OBJECT_ID('usp_CRM_DeleteSellerPreference') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_CRM_DeleteSellerPreference
END