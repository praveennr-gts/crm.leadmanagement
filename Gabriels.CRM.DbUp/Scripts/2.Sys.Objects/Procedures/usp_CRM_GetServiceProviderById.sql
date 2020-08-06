SET ANSI_NULLS ON
GO

IF OBJECT_ID('usp_CRM_GetServiceProviderById') IS NOT NULL
    DROP PROCEDURE usp_CRM_GetServiceProviderById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetServiceProviderById] 
	@IdServiceProvider INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	--08/31/15: Adjust dates with UTC offset for display
	
	SELECT
		IdServiceProvider			= a.IdServiceProvider,
		IdServiceProviderCategory	= a.IdServiceProviderCategory,
		Category					= b.[Description],
		IdAccount					= a.IdAccount,
		IdAccountGroup				= a.IdAccountGroup,
		Company						= a.Company,
		Name						= a.Name,
		Email						= a.Email,
		Phone						= a.Phone,
		ExtraInfo					= a.ExtraInfo,
		Tag							= a.Tag,
		DateCreated					= a.DateCreated,
		Active						= a.Active,
		Website						= a.Website,
		IdAppUser                   = a.IdAppUser
	FROM dbo.ServiceProvider a
		INNER JOIN dbo.ServiceProviderCategory b
			ON a.IdServiceProviderCategory = b.IdServiceProviderCategory
	WHERE a.IdServiceProvider = @IdServiceProvider
		AND a.Active = 'Y'
END
GO

GRANT EXEC ON [dbo].[usp_CRM_GetServiceProviderById] TO [crm]



