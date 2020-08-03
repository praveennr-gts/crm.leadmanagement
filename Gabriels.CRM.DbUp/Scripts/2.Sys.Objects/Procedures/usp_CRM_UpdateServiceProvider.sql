SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateServiceProvider') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateServiceProvider
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateServiceProvider] 
	@IdServiceProvider INT,
	@IdServiceProviderCategory INT = NULL,
	@Company VARCHAR(100) = NULL,
	@Name VARCHAR(100) = NULL,
	@Email VARCHAR(150) = NULL,
	@Phone VARCHAR(100) = NULL,
	@ExtraInfo VARCHAR(MAX) = NULL,
	@Tag VARCHAR(MAX) = NULL,
	@Active VARCHAR(MAX) = NULL,
	@Website VARCHAR(200)=NULL
AS
BEGIN

	UPDATE dbo.ServiceProvider
	SET IdServiceProviderCategory	= ISNULL(@IdServiceProviderCategory,IdServiceProviderCategory),
		Company						= ISNULL(@Company,Company),
		Name						= ISNULL(@Name,Name),
		Email						= ISNULL(@Email,Email),
		Phone						= ISNULL(@Phone,Phone),
		ExtraInfo					= ISNULL(@ExtraInfo,ExtraInfo),
		Tag							= ISNULL(@Tag,Tag),
		Active						= ISNULL(@Active,Active),
		Website						= ISNULL(@Website,Website)
	WHERE IdServiceProvider = @IdServiceProvider
	
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_UpdateServiceProvider
	TO [crm]

