SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetAmazonS3Configuration') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetAmazonS3Configuration
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetAmazonS3Configuration]
	@IdAppUser INT

AS 
BEGIN

	SET NOCOUNT ON;

	DECLARE @IdWebsite INT
		
	SELECT @IdWebsite=cp.IdWebsite
		FROM dbo.vw_AppUser_AppUserContexts a WITH(NOLOCK)
			INNER JOIN Cache_ParentAccounts cp WITH(NOLOCK)
				ON a.IdAccountGroup=cp.IdAccountGroup AND a.IdAccount=cp.IdAccount 
				AND 1 = CASE WHEN a.ActiveContext = 1 THEN 1 ELSE a.DefaultContext END
		WHERE a.IdAppUser=@IdAppUser

	SELECT IdWebsite,
		[Configuration]
	FROM dbo.Configuration_AmazonS3
	WHERE IdWebsite = @IdWebsite
    
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAmazonS3Configuration
	TO [crm]