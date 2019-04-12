SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_Redis_AddNotification') IS NOT NULL
    DROP PROCEDURE usp_CRM_Redis_AddNotification
GO

CREATE PROCEDURE [dbo].[usp_CRM_Redis_AddNotification]
@IdNotificationEmail INT
AS
BEGIN

	RETURN;

	SET NOCOUNT ON;
	
	DECLARE @IdWebsite INT = dbo.udf_GetIdWebsiteByIdNotificationEmail(@idNotificationEmail)
	
	DECLARE @IdClient INT = dbo.udf_GetRedisPrefixByIdWebsite(@IdWebsite)

	DECLARE @EmailServiceUrl VARCHAR(50) = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl');
	--SET @FileServiceUrl = 'http://10.20.4.124:9401';

	BEGIN TRY
		EXEC usp_CRM_CLR_RedisNotificationBacklogLPUSH @IdClient, @IdNotificationEmail, @EmailServiceUrl
		PRINT 'SUCCESS'
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(500);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		EXEC xp_logevent 60000, @ErrorMessage, 'error'; 

		PRINT ERROR_MESSAGE()
	END CATCH
END

GO

GRANT EXEC ON [dbo].[usp_CRM_Redis_AddNotification] TO [crm]