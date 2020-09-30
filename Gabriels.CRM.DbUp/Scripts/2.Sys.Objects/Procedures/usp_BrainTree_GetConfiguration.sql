SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_BrainTree_GetConfiguration') IS NOT NULL
	DROP PROCEDURE usp_BrainTree_GetConfiguration
GO

CREATE PROCEDURE [dbo].[usp_BrainTree_GetConfiguration]
@IdAppUserContext INT

AS 
BEGIN

	SET NOCOUNT ON;
	
	BEGIN TRY

	DECLARE @IdWebsite INT
		

	SELECT @IdWebsite=cp.IdWebsite
	FROM dbo.vw_AppUser_AppUserContexts a WITH(NOLOCK)
	INNER JOIN Cache_ParentAccounts cp WITH(NOLOCK)
	ON a.IdAccountGroup=cp.IdAccountGroup AND a.IdAccount=cp.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	IF NOT EXISTS(SELECT 1 FROM dbo.BrainTree_Configuration WITH(NOLOCK) WHERE IdWebsite = @IdWebsite)
			RAISERROR ('No Configuration Found!', 16, 1);

	SELECT IdWebsite,
		Environment,
		IdMerchant,
		PublicKey,
		PrivateKey
	FROM dbo.BrainTree_Configuration
	WHERE IdWebsite = @IdWebsite

	END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		SELECT 1 AS Result;
    END CATCH
    
END

GO

GRANT EXEC
	ON [dbo].usp_BrainTree_GetConfiguration
	TO [crm]
