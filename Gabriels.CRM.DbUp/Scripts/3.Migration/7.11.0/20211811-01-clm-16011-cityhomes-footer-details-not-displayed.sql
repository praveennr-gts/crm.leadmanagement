CREATE TABLE #Tokens (
	Token VARCHAR(50)
	,Description VARCHAR(50)
	)
GO

INSERT INTO #Tokens (
	Token
	,Description
	)
SELECT 'Address1'
	,'Address1'

UNION ALL

SELECT 'Address2'
	,'Address2'

UNION ALL

SELECT 'OfficeName'
	,'OfficeName'

GO
INSERT INTO EmailTemplateToken (
	Token
	,Description
	)
SELECT Token
	,Description
FROM #Tokens
WHERE Token NOT IN (
		SELECT token
		FROM EmailTemplateToken
		)
GO