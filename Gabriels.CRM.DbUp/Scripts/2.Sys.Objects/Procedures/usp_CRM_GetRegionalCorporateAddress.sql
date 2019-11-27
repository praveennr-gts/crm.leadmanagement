SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetRegionalCorporateAddress') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRegionalCorporateAddress
GO

CREATE PROCEDURE usp_CRM_GetRegionalCorporateAddress @IdAppUserContext INT
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
		,@AccountHierarchy = b.AccountHierarchy
	FROM AppUser_Contexts a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ClientAddress
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
			)
		SELECT [Address]
		FROM Configuration_ClientAddress
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	ELSE IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ClientAddress
			WHERE IdAccountGroup = @IdAccountGroup
				AND @AccountHierarchy LIKE AccountHierarchy+'%'
			)
		SELECT [Address]
		FROM Configuration_ClientAddress
		WHERE IdAccountGroup = @IdAccountGroup
			AND @AccountHierarchy LIKE AccountHierarchy+'%'
	ELSE
		SELECT [Address]
		FROM Configuration_ClientAddress
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = 0
END


GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRegionalCorporateAddress
	TO [crm]
