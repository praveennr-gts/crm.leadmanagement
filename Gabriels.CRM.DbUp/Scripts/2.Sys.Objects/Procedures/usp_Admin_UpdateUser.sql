SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_UpdateUser') IS NOT NULL
    DROP PROCEDURE usp_Admin_UpdateUser
GO

CREATE PROCEDURE [dbo].[usp_Admin_UpdateUser]
	@IdAppUser INT,
	@Password VARCHAR(500)= NULL,
	@Active CHAR(1) = NULL
	
AS
BEGIN

	DECLARE @IdAccountGroup INT, @IdAccount INT, @IdAgent NVARCHAR(50), @TemplateHeaderLogo VARCHAR(500)
	
	SELECT @IdAccountGroup = IdAccountGroup, @IdAccount = IdAccount, @IdAgent = IdRecord
	FROM AppUser WITH(NOLOCK) WHERE IdAppUser = @IdAppUser

	SELECT @TemplateHeaderLogo = TemplateHeaderLogo 
	FROM dbo.Configuration_Feature WITH(NOLOCK) WHERE IdAccountGroup=@IdAccountGroup AND (IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount) OR IdAccount = 0)
	
	
	IF @Active='N' AND EXISTS(SELECT 1 FROM dbo.AppUser WITH(NOLOCK) WHERE IdAppUser = @IdAppUser AND Active='Y')
	UPDATE dbo.AppUser WITH(ROWLOCK) SET DeactivatedDate=GETDATE() WHERE IdAppUser = @IdAppUser


	UPDATE dbo.AppUser WITH(ROWLOCK)
	SET Password = ISNULL(@Password, Password),
	Active = ISNULL(@Active, Active)
	WHERE IdAppUser = @IdAppUser


	IF @IdAccountGroup = 530 AND @Active = 'N'
	BEGIN
	EXEC [172.20.20.20].[REALESTATE_ADMIN].[dbo].[uspAdmin_Agents_DeleteManuallyEnteredByIdAgent]
		@pIdUser = 10252739 --xcelerate user
      ,@pIdAccountGroup = @IdAccountGroup
      ,@pIdPermission = 93
      ,@pIdAccount = @IdAccount
      ,@pIdAgent = @IdAgent
      ,@pIPAddress = 'Xcelerate CRM'
     END 
     
     
     SELECT IdAppUser ,
	        Email ,
	        FirstName ,
	        LastName ,
	        IdRecord ,
	        RecordType ,
	        ReplyToEmail ,
	        Active ,
	        LeadRoutingEnabled ,
	        TemplateHeaderLogo = @TemplateHeaderLogo
	FROM dbo.AppUser WITH(NOLOCK)
	WHERE IdAppUser = @IdAppUser    
	
END



GO

GRANT EXEC ON [dbo].[usp_Admin_UpdateUser] TO [crm]