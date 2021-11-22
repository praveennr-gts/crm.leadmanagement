


UPDATE Configuration_Tags
SET AccountHierarchy = '170/165/2/169/170'	
WHERE NAME IN (
		'Company Send Only List - Westchester'
		,'Company Send Only List - Northern New Jersey'
		)
	AND IdAccountGroup = 170
GO

