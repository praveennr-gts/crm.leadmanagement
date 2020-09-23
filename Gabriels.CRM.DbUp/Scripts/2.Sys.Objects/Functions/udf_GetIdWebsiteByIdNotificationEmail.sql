SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('[udf_GetIdWebsiteByIdNotificationEmail]') IS NOT NULL
    DROP FUNCTION [udf_GetIdWebsiteByIdNotificationEmail]
GO
-- =============================================
-- Author:		Robert Gheorghitoiu
-- Create date: 01.08.2019
-- Description:	The function is used for getting the idWebsite by idNotificationEmail
-- =============================================
--SELECT dbo.udf_GetIdWebsiteByIdNotificationEmail(1)
CREATE FUNCTION [dbo].[udf_GetIdWebsiteByIdNotificationEmail] 
(
	@IdNotificationEmail int
)
RETURNS INT
AS
BEGIN
	IF(EXISTS(SELECT 1 FROM Queue_EmailNotification WHERE IdNotificationEmail = @IdNotificationEmail))
	BEGIN
		DECLARE @IdLead INT, @IdListingAgent VARCHAR(50), @IdAppUser INT

		SELECT @IdLead = IdLead, @IdListingAgent = IdListingAgent, @IdAppUser = IdAppUser FROM Queue_EmailNotification WHERE IdNotificationEmail = @IdNotificationEmail

		IF(@IdLead IS NOT NULL)
		BEGIN 
			RETURN (SELECT TOP 1 IdWebsite FROM Lead WHERE IdLead = @IdLead)
		END

		DECLARE @IdAccount INT, @IdAccountGroup INT;

		SELECT @IdAccount = IdAccount, @IdAccountGroup = IdAccountGroup
		FROM dbo.vw_AppUser_AppUserContexts WHERE IdAppUser = @IdAppUser OR IdAgent = @IdListingAgent AND DefaultContext = 1
		
		RETURN 
			(SELECT TOP 1 IdWebsite
			FROM dbo.Cache_ParentAccounts WITH(NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount))
	END
	
	RETURN NULL;
END
GO