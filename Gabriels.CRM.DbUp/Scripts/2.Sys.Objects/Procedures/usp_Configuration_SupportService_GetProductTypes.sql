SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_SupportService_GetProductTypes] @IdAppUser INT = 0
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAccountGroup INT

	SELECT @IdAccountGroup = IdAccountGroup
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	SET @IdWebsite = (
			SELECT TOP 1 IdWebsite
			FROM Cache_ParentAccounts
			WHERE IdAccountGroup = @IdAccountGroup
			)

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_PropertyWebsites_ThemesbyIdWebsite
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @IdWebsite = 0
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SupportService_ProductTypes
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		SELECT A.IdProductType AS Id
			,Name AS [Value]
		FROM Configuration_SupportService_ProductTypes A
		LEFT JOIN Configuration_PropertyWebsites_ThemesbyIdWebsite B ON A.IdProductType = B.IdProductType
		WHERE A.IdAppUser = @IdAppUser
			AND B.IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		SELECT A.IdProductType AS Id
			,Name AS [Value]
		FROM Configuration_SupportService_ProductTypes A
		LEFT JOIN Configuration_PropertyWebsites_ThemesbyIdWebsite B ON A.IdProductType = B.IdProductType
		WHERE A.IdAppUser = 0
			AND B.IdWebsite = @IdWebsite
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_SupportService_GetProductTypes
	TO [crm]