SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateServiceProvider') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateServiceProvider
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateServiceProvider] @IdAppUserContext INT
	,@IdServiceProviderCategory INT
	,@Company VARCHAR(100)
	,@Name VARCHAR(100)
	,@Email VARCHAR(150)
	,@Phone VARCHAR(100)
	,@ExtraInfo VARCHAR(MAX)
	,@Tag VARCHAR(MAX)
	,@Website VARCHAR(200) = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @IdServiceProvider INT = - 1
		,@IdAccountgroup INT
		,@IdAccount INT
		,@IdAppUser INT

	SELECT @IdAccountgroup = b.IdAccountGroup
		,@IdAccount = b.IdAccount
		,@IdAppUser = a.IdAppuser
	FROM Appuser a WITH(NOLOCK)
	INNER JOIN AppUser_Contexts b WITH (NOLOCK)
	ON a.IdAppuser = b.IdAppuser
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
	SET @IdAccount = CASE 
			WHEN @IdAccountGroup = 10
				AND @IdAccount IN (
					517
					,3001
					)
				THEN 83246
			ELSE @IdAccount
			END

	DECLARE @AccountHierarchy NVARCHAR(200)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	INSERT INTO dbo.ServiceProvider (
		IdServiceProviderCategory
		,IdAccount
		,IdAccountGroup
		,Company
		,Name
		,Email
		,Phone
		,ExtraInfo
		,Tag
		,DateCreated
		,Active
		,Website
		,AccountHierarchy
		,IdAppUser
		)
	VALUES (
		@IdServiceProviderCategory
		,@IdAccount
		,@IdAccountGroup
		,@Company
		,@Name
		,@Email
		,@Phone
		,@ExtraInfo
		,@Tag
		,GETDATE()
		,'Y'
		,@Website
		,@AccountHierarchy
		,@IdAppUser
		)

	SET @IdServiceProvider = SCOPE_IDENTITY()

	SELECT @IdServiceProvider AS IdServiceProvider
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateServiceProvider
	TO [crm]