SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetServiceProvider') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetServiceProvider
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetServiceProvider] 
	 @IdAppUserContext INT
	,@IdServiceProviderCategory INT = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @AccountName VARCHAR(500)
		,@AccountLogo VARCHAR(2000)
		,@AccountPrimaryContactEmail VARCHAR(500)
		,@AccountPrimaryContactPhone VARCHAR(100)
		,@IdWebsite INT
		,@WebsiteUrl VARCHAR(500)
		,@AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@RecordType INT
		,@Adminuser BIT = 0
		,@IdAppUser INT

	SELECT @IdAccountgroup = b.IdAccountGroup
		,@IdAccount = b.IdAccount
		,@RecordType = a.RecordType
		,@IdAppUser = a.IdAppUser
	FROM Appuser a WITH (NOLOCK)
	INNER JOIN AppUser_Contexts b
	ON a.IdAppuser = b.IdAppUser
	WHERE IdAppUserContext  = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	IF (@Recordtype > 2)
	BEGIN
		SET @Adminuser = 1
	END

	SELECT @AccountHierarchy = AccountHierarchy,
	@IdWebsite = ClientIdWebSite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT DISTINCT IdServiceProvider = a.IdServiceProvider
		,IdServiceProviderCategory = a.IdServiceProviderCategory
		,Category = b.[Description]
		,IdAccount = a.IdAccount
		,IdAccountGroup = a.IdAccountGroup
		,Company = a.Company
		,Name = a.NAME
		,Email = a.Email
		,Phone = a.Phone
		,ExtraInfo = a.ExtraInfo
		,Tag = a.Tag
		,DateCreated = a.DateCreated
		,Active = a.Active
		,AverageRating = c.AverageRating
		,TotalRating = c.TotalRating
		,Website = a.Website
		,IdAppUser = a.IdAppUser
	FROM dbo.ServiceProvider a
	INNER JOIN dbo.ServiceProviderCategory b ON a.IdServiceProviderCategory = b.IdServiceProviderCategory
	LEFT JOIN (
		SELECT a.IdServiceProvider
			,AverageRating = ROUND(ISNULL(AVG(Cast(b.Rating AS FLOAT)), 0) * 2, 0) / 2
			,--ISNULL(AVG(b.Rating), 0),
			TotalRating = ISNULL(COUNT(b.Rating), 0)
		FROM dbo.ServiceProvider a
		LEFT JOIN dbo.ServiceProviderReview b ON a.IdServiceProvider = b.IdServiceProvider
		GROUP BY a.IdServiceProvider
		) c ON a.IdServiceProvider = c.IdServiceProvider
	LEFT JOIN Cache_ParentAccounts CP ON a.IdAccountGroup = CP.IdAccountGroup
			AND a.IdAccount = CP.IdAccount
	LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.RegionIdWebsite = @IdWebsite
		AND CCRM.CorpIdWebsite = CP.IdWebsite
	WHERE (
			a.IdAccount = CASE 
				WHEN @IdAccount IN (
						517
						,3001
						,689
						)
					THEN 83246
				ELSE @IdAccount
				END
			OR a.IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy+'%'
			OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
			)
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.IdServiceProviderCategory = ISNULL(@IdServiceProviderCategory, a.IdServiceProviderCategory)
		AND a.Active = 'Y'
		AND (
				CP.ClientIdWebsite = @IdWebsite
				OR CCRM.RegionIdWebsite IS NOT NULL
				)
		AND ((a.IdAppUser = @IdAppUser AND @Adminuser = 0) OR @Adminuser = 1)
	ORDER BY a.NAME ASC
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetServiceProvider
	TO [crm]