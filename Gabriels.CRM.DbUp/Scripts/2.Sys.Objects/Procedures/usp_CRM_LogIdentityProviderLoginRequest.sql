SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_LogIdentityProviderLoginRequest') IS NOT NULL
	DROP PROCEDURE usp_CRM_LogIdentityProviderLoginRequest
GO

CREATE PROCEDURE [dbo].[usp_CRM_LogIdentityProviderLoginRequest] (
	@IdAppUser INT
	,@IdIdentityProvider INT
	)
AS
BEGIN
	INSERT INTO dbo.Log_IdentityProviderLoginRequest (
		IdAppUser
		,IdIdentityProvider
		)
	SELECT @IdAppUser
		,@IdIdentityProvider
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_LogIdentityProviderLoginRequest
	TO [crm]