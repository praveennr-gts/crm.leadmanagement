SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetBusinessDealsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetBusinessDealsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetBusinessDealsQuickSearchResults] @IdAppUser INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@IdAccountHierarchy NVARCHAR(200)
		,@ChildRole NVARCHAR(50) = NULL

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountHierarchy = IdAccountHierarchy	
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

SELECT @IdAgent = AU.IdRecord
	FROM Appuser AU WITH (NOLOCK)
	INNER JOIN Cache_Agent CA WITH (NOLOCK) ON AU.IdRecord = CA.IdAgent
	WHERE AU.IdAppuser = @IdAppuser

	DECLARE @TeamAgents TABLE (IdAppUser INT)

	SELECT @ChildRole = CASE 
			WHEN R.RoleName = 'Clearing Center Manager'
				THEN 'Clearing Center Consultant'
			WHEN R.RoleName = 'City Realty Manager'
				THEN 'City Realty Consultant'
			END
	FROM AppUser_Contexts AC
	INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R ON ACR.IdRole = R.IdRole
	WHERE AC.IdAccountGroup = @IdAccountGroup
		AND AC.IdAccount = @IdAccount
		AND AC.IdAppUser = @IdAppUser
		AND R.RoleName IN (
			'Clearing Center Manager'
			,'City Realty Manager'
			)

	IF (@ChildRole IS NOT NULL)
		INSERT INTO @TeamAgents
		SELECT A.IdAppUser
		FROM Appuser A
		INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
		INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
		INNER JOIN Roles R ON ACR.IdRole = R.IdRole
		WHERE AC.IdAccountGroup = @IdAccountGroup
			AND AC.IdAccount = @IdAccount
			AND R.RoleName = @ChildRole
	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT *
	INTO #Configuration_DealStatuses
	FROM Configuration_DealStatuses WITH (NOLOCK)
	WHERE 1 = 0

	IF EXISTS (
			SELECT 1
			FROM Configuration_DealStatuses WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		INSERT INTO #Configuration_DealStatuses
		SELECT *
		FROM Configuration_DealStatuses WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite
	ELSE
		INSERT INTO #Configuration_DealStatuses
		SELECT *
		FROM Configuration_DealStatuses WITH (NOLOCK)
		WHERE IdWebsite = 0

	SELECT TOP (@ResultCount) d.AddressDisplay AS Title
		,ISNULL(ds.NAME, '') AS Subtitle
		,d.IdDeal AS Id
	FROM deal d WITH (NOLOCK)
	INNER JOIN #Configuration_DealStatuses ds ON d.IdDealStatus = ds.IdDealStatus
	LEFT JOIN @TeamAgents T ON d.CreatedBy = T.IdAppUser
	WHERE d.IdAccountGroup = @IdAccountGroup
		AND (
			d.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR d.IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
			)
		AND (
			(
				(
					@IdAgent IS NULL
					AND @ChildRole IS NULL
					)
				OR T.IdAppUser IS NOT NULL
				)
			OR d.CreatedBy = @IdAppuser
			)
		AND d.AddressDisplay LIKE '%' + @SearchTerm + '%'
		AND Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetBusinessDealsQuickSearchResults
	TO [crm]