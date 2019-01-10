SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_RedisNotificationBacklogLPUSH') IS NOT NULL
    DROP PROCEDURE usp_CRM_RedisNotificationBacklogLPUSH
GO

CREATE PROCEDURE [dbo].[usp_CRM_RedisNotificationBacklogLPUSH]
@IdNotificationEmail INT
AS
BEGIN

	SET NOCOUNT ON;
	
	DECLARE @IdWebsite INT = dbo.udf_GetIdWebsiteByIdNotificationEmail(@idNotificationEmail)
	
	DECLARE @IdClient INT = dbo.udf_GetRedisPrefixByIdWebsite(@IdWebsite)

	DECLARE @FileServiceUrl VARCHAR(50) = dbo.udf_CRM_GetEnvironmentVariable('FileServiceUrl');
	--SET @FileServiceUrl = 'http://10.20.4.124:9411';

	BEGIN TRY
		EXEC usp_CRM_CLR_RedisNotificationBacklogLPUSH @IdClient, @IdNotificationEmail, @FileServiceUrl
		SELECT 'SUCCESS'
	END TRY
	BEGIN CATCH
		SELECT ERROR_MESSAGE()
	END CATCH
END

GO

GRANT EXEC ON [dbo].[usp_CRM_RedisNotificationBacklogLPUSH] TO [crm]