SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetClientOffice] @IdAccountGroup INT = NULL
	,@IdAccount INT = NULL
	,@IdAgent VARCHAR(100) = NULL
	,@IdWebsite INT = NULL
AS
BEGIN
	IF @IdWebsite IS NULL
		SELECT @IdWebsite = IdWebsite
		FROM dbo.Cache_ParentAccounts
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

	SELECT DISTINCT 'Office' + ISNULL(' - ' + c.AccountAddress1 + ', ' + c.AccountAddressCity, '') AS AccountName
		,a.IdAccountGroup
		,a.IdAccount
		,a.AccountHierarchy
	FROM dbo.Cache_ParentAccounts a
	INNER JOIN Brokers_ManuallyEntered b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	WHERE a.IdWebsite = @IdWebsite
		AND b.BrokerActive = 1
		AND EXISTS (
			SELECT *
			FROM Cache_Agent
			WHERE IdAccountGroup = a.IdAccountGroup
				AND IdAccount = a.IdAccount
			)
	ORDER BY AccountName
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetClientOffice
	TO [crm]