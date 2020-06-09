CREATE TABLE #tmp_DERegionIdwebsites (IdWebsite INT)

INSERT INTO #tmp_DERegionIdwebsites (IdWebsite)
VALUES (510)
	,(512)
	,(527)
	,(591)
	,(593)
	,(594)
	,(595)
	,(611)
	,(612)
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ModelValidators
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Configuration_ModelValidators (
		IdWebsite
		,ContactValidator
		)
	SELECT A.IdWebsite
		,B.ContactValidator
	FROM #tmp_DERegionIdwebsites A
	INNER JOIN Configuration_ModelValidators B ON B.IdWebsite = 526
	LEFT JOIN Configuration_ModelValidators C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO