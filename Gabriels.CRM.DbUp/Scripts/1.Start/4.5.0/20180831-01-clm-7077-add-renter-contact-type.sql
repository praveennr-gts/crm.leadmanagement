IF NOT EXISTS (
		SELECT 1
		FROM Contact_ContactTypes
		WHERE NAME = 'Renter'
		)
	INSERT INTO Contact_ContactTypes (
		NAME
		,LeadType
		)
	SELECT 'Renter'
		,NULL

DECLARE @IdContactType INT

SELECT @IdContactType = IdContactType
FROM Contact_ContactTypes
WHERE NAME = 'Renter'

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Website_ContactTypes
		WHERE IdContactType = @IdContactType
			AND IdWebsite = 0
		)
	INSERT INTO Configuration_Website_ContactTypes (
		IdWebsite
		,IDContactType
		,NAME
		,Enabled
		)
	SELECT 0
		,@IdContactType
		,'Renter'
		,1