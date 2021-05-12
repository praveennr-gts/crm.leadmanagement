UPDATE RegionAccountsLink
SET AcccountRegionName = 'Brooklyn'
WHERE IdRegion = 19

UPDATE RegionAccountsLink
SET AcccountRegionName = 'Long Island'
WHERE IdRegion = 20

UPDATE RegionAccountsLink
SET AcccountRegionName = 'Westchester'
WHERE IdRegion = 21

UPDATE RegionAccountsLink
SET AcccountRegionName = 'Hamptons'
WHERE IdRegion = 22

UPDATE Configuration_Feature
SET [Configuration] = JSON_MODIFY([Configuration], '$.enableFilterUsersByCompany', 'true')
WHERE IdAccountGroup IN (
		526
		,618
		)
	OR (
		IdAccountGroup = 170
		AND IdAccount = 0
		)

UPDATE Configuration_Feature
SET [Configuration] = JSON_MODIFY([Configuration], '$.enableFilterUsersByOffice', 'true')
WHERE IdAccountGroup IN (
		526
		,618
		)
	OR (
		IdAccountGroup = 170
		AND IdAccount = 0
		)