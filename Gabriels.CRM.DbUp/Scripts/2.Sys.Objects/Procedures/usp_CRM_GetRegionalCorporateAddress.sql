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
	DECLARE @IdRegion INT
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
		,@IdRegion = c.IdRegion
	FROM AppUser_Contexts a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN Regions c ON b.ClientIdWebSite = c.IdWebsite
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
				AND IdRegion = @IdRegion
			)
		SELECT [Address]
		FROM Configuration_ClientAddress
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdRegion = @IdRegion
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
