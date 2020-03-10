SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDailyLookupAccounts') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDailyLookupAccounts
GO

CREATE PROCEDURE usp_CRM_GetDailyLookupAccounts
AS
BEGIN
	SELECT a.IdAccountGroup
		,a.IdAccount
		,CASE 
			WHEN b.ListingsCount > 40
				THEN 'http://elliman.crm.gabriels.net/DailyQuickLookManager/' + RegionName
			ELSE NULL
			END AS 'SeeMoreDailyQuickLookUrl'
	FROM DailyLookupAccountsConfig a
	LEFT JOIN (
		SELECT IdAccountGroup
			,IdAccount
			,Count(*) AS ListingsCount
		FROM [$ListingsDatabase$].dbo.DE_DailyQuickLookEmail_Data
		GROUP BY IdAccountGroup
			,IdAccount
		) b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDailyLookupAccounts
	TO [crm]