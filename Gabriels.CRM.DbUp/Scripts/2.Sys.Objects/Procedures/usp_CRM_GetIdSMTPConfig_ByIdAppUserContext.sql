SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetIdSMTPConfig_ByIdAppUserContext') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetIdSMTPConfig_ByIdAppUserContext
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetIdSMTPConfig_ByIdAppUserContext]
@IdAppUserContext INT

AS
BEGIN

SET NOCOUNT ON;

DECLARE @IdSMTPConfig INT,@IdAccountGroup INT,@IdAccount INT

SELECT @IdAccountGroup=IdAccountGroup,
		@IdAccount=IdAccount
FROM dbo.AppUser_Contexts  WITH(NOLOCK)
WHERE IdAppUserContext=@IdAppUserContext

SELECT @IdSMTPConfig=IdSMTPConfig 
FROM Configuration_CustomSMTP
WHERE IdAccountGroup=@IdAccountGroup
AND (IdAccount=dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount) OR IdAccount=0)
AND Active='Y'

SELECT ISNULL(@IdSMTPConfig,0) as IdSMTPConfig

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetIdSMTPConfig_ByIdAppUserContext
	TO [crm]