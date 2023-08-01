INSERT INTO Configuration_Region_Feature (
	AccountHierarchy
	,TemplateHeaderLogo
	,IdAccount
	,IdAccountGroup
	)
SELECT B.AccountHierarchy
	,A.Logo
	,A.[Parent Account]
	,10
FROM [CRM_Archive].[dbo].[SirAffiliateFinal] A
LEFT JOIN Cache_ParentAccounts B ON A.[Parent Account] = B.IdAccount
	AND B.IdAccountGroup = 10
LEFT JOIN Configuration_Region_Feature C ON C.IdAccount = A.[Parent Account]
	AND C.IdAccountGroup = 10
WHERE C.IdAccount IS NULL