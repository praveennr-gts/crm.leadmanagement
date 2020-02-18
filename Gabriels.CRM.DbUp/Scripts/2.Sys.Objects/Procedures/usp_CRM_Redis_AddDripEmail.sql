
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_Redis_AddDripEmail') IS NOT NULL
	DROP PROCEDURE usp_CRM_Redis_AddDripEmail
GO

CREATE PROCEDURE [dbo].[usp_CRM_Redis_AddDripEmail] @IdDripEmail INT
AS
BEGIN
	
	SET NOCOUNT ON;

	DECLARE @IdWebsite INT = dbo.udf_GetIdWebsiteByIdDripEmail(@IdDripEmail)
	DECLARE @IdClient INT = dbo.udf_GetRedisPrefixByIdWebsite(@IdWebsite)
	DECLARE @ScheduledDateTime DATETIME;
	DECLARE @ProcessStatus INT,
	@IsRedisEnabled INT = 0

	SELECT @ScheduledDateTime = ScheduledDateTime,
	@ProcessStatus = ProcessStatus
	FROM Queue_DripEmail WITH(NOLOCK)
	WHERE IdDripEmail = @IdDripEmail

	DECLARE @EmailServiceUrl VARCHAR(50) = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl');

	IF EXISTS( Select Top 1 1 From Configuration_RedisClients Where IdWebSite=@IdWebsite)
	SET @IsRedisEnabled=1

	--SET @FileServiceUrl = 'http://10.20.4.124:9401';
	BEGIN TRY
		IF (
				@ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus  WITH(NOLOCK)
					WHERE [NAME] = 'ReadyToProcess'
					)
				OR @ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus  WITH(NOLOCK)
					WHERE [NAME] = 'Scheduled'
					)
				) AND @IsRedisEnabled=1
		BEGIN
			IF (
					@ScheduledDateTime IS NULL
					OR @ScheduledDateTime < GETDATE()
					)
			BEGIN
				EXEC usp_CRM_CLR_RedisDripEmailBacklogLPUSH @IdClient
					,@IdDripEmail
					,@EmailServiceUrl
			END
			ELSE
			BEGIN
				EXEC usp_CRM_CLR_RedisDripEmailScheduledZADD @IdClient
					,@IdDripEmail
					,@ScheduledDateTime
					,@EmailServiceUrl
			END
		END

		PRINT 'SUCCESS'
	END TRY

	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(500);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		EXEC xp_logevent 60000
			,@ErrorMessage
			,'error';

		PRINT ERROR_MESSAGE()
	END CATCH
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_Redis_AddDripEmail
	TO [crm]