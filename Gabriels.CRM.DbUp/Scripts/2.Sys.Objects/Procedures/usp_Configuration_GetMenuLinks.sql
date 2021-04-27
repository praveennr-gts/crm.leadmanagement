SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetMenuLinks] @AccountHierarchy NVARCHAR(500)
AS
BEGIN
	DECLARE @IdWebsite INT
		,@ClientIdWebsite INT
		,@IdAccountGroup INT
		,@AvailableIdWebsite BIT
		,@RegionIdParentAccount INT
		,@RegionAccountHierarchy NVARCHAR(300)
		,@CompanyAccountHierarchy NVARCHAR(300)
		,@CompanyIdParentAccount INT
		,@TopAccountHierarchy NVARCHAR(300)
		,@IsRegion BIT

	SELECT @IdWebsite = IdWebsite
		,@ClientIdWebsite = ClientIdWebSite
		,@IdAccountGroup = IdAccountGroup
	FROM Cache_ParentAccounts
	WHERE AccountHierarchy = @AccountHierarchy

	SET @TopAccountHierarchy = (
			SELECT MIN(AccountHierarchy)
			FROM Cache_ParentAccounts
			WHERE IdWebsite = @IdWebsite
			)

	IF EXISTS (
			SELECT 1
			FROM Configuration_MenuLinks
			WHERE IdWebsite = @IdWebsite
				OR IdWebsite = @ClientIdWebsite
			)
	BEGIN
		SET @AvailableIdWebsite = 1
	END

	IF EXISTS (
			SELECT 1
			FROM Configuration_MenuLinks
			WHERE AccountHierarchy = @AccountHierarchy
			)
	BEGIN
		SELECT [LinksJSON]
		FROM Configuration_MenuLinks
		WHERE AccountHierarchy = @AccountHierarchy
	END
	ELSE IF (@AvailableIdWebsite = 1)
	BEGIN
		CREATE TABLE #IdAccount (
			Id INT Identity
			,IdAccount INT
			)

		INSERT INTO #IdAccount (IdAccount)
		SELECT VALUE
		FROM dbo.Split(REPLACE(@AccountHierarchy, @TopAccountHierarchy, ''), '/')
		WHERE ISNULL(VALUE, '') <> ''

		DECLARE @MinId INT
			,@MaxId INT
			,@ParentIdaccount INT
			,@CheckAccountHierarchy NVARCHAR(500)

		SET @MinId = (
				SELECT MIN(Id)
				FROM #IdAccount
				)
		SET @MaxId = (
				SELECT MAX(Id)
				FROM #IdAccount
				)

		WHILE (@MaxId >= @MinId)
		BEGIN
			SET @ParentIdaccount = (
					SELECT IdAccount
					FROM #IdAccount
					WHERE Id = @MaxId
					)
			SET @CheckAccountHierarchy = (
					SELECT REPLACE(@AccountHierarchy, '/' + CAST(@ParentIdaccount as VARCHAR), '')
					)

			IF EXISTS (
					SELECT 1
					FROM Configuration_MenuLinks
					WHERE AccountHierarchy = @CheckAccountHierarchy
					)
			BEGIN
				SELECT [LinksJSON]
				FROM Configuration_MenuLinks
				WHERE AccountHierarchy = @CheckAccountHierarchy

				SET @MaxId = @MinId - 1
				SET @IsRegion = 1
			END
			ELSE
			BEGIN
				SET @AccountHierarchy = @CheckAccountHierarchy
				SET @MaxId = @MaxId - 1
				SET @IsRegion = 0
			END
		END

		IF (@IsRegion = 0)
		BEGIN
			IF EXISTS (
					SELECT 1
					FROM Configuration_MenuLinks
					WHERE AccountHierarchy = @TopAccountHierarchy
					)
			BEGIN
				SELECT [LinksJSON]
				FROM Configuration_MenuLinks
				WHERE AccountHierarchy = @TopAccountHierarchy
			END
		END
	END
END
GO
GRANT EXEC
	ON [dbo].usp_Configuration_GetMenuLinks
	TO [crm]
