SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_PushNotificationToRedis') IS NOT NULL
    DROP PROCEDURE usp_CRM_PushNotificationToRedis
GO

CREATE PROCEDURE [dbo].[usp_CRM_PushNotificationToRedis]
@idNotificationEmail INT
AS
BEGIN

	SET NOCOUNT ON;
	
	DECLARE @IdWebsite INT = dbo.udf_GetIdWebsiteByIdNotificationEmail(@idNotificationEmail)
	DECLARE @Host VARCHAR(50) = dbo.udf_GetRedisHostByIdWebsite(@IdWebsite)
	DECLARE @Port INT = dbo.udf_GetRedisPortByIdWebsite(@IdWebsite)
	DECLARE @Prefix INT = dbo.udf_GetRedisPrefixByIdWebsite(@IdWebsite)

	DECLARE @Key VARCHAR(50) = @Prefix + '::notifications::backlog::list'

	EXEC usp_CRM_RedisListLeftPush @Host , @Port, @Key, @idNotificationEmail

END


GO

GRANT EXEC ON [dbo].[usp_CRM_PushNotificationToRedis] TO [crm]