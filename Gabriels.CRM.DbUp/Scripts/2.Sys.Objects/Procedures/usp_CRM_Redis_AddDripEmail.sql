SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_Redis_AddDripEmail') IS NOT NULL
    DROP PROCEDURE usp_CRM_Redis_AddDripEmail
GO

CREATE PROCEDURE [dbo].[usp_CRM_Redis_AddDripEmail]
@IdDripEmail INT
AS
BEGIN

	SET NOCOUNT ON;
	
	DECLARE @IdWebsite INT = dbo.udf_GetIdWebsiteByIdDripEmail(@IdDripEmail)
	
	DECLARE @IdClient INT = dbo.udf_GetRedisPrefixByIdWebsite(@IdWebsite)

	DECLARE @ScheduledDateTime DATETIME;
	SELECT @ScheduledDateTime = ScheduledDateTime FROM Queue_DripEmail WHERE IdDripEmail = @IdDripEmail

	DECLARE @ProcessStatus INT;
	SELECT @ProcessStatus = ProcessStatus FROM Queue_DripEmail WHERE IdDripEmail = @IdDripEmail

	DECLARE @FileServiceUrl VARCHAR(50) = dbo.udf_CRM_GetEnvironmentVariable('FileServiceUrl');
	--SET @FileServiceUrl = 'http://10.20.4.124:9411';

	BEGIN TRY
		IF(@ProcessStatus = 0 OR @ProcessStatus = 10)
		BEGIN
			IF(@ScheduledDateTime IS NULL OR @ScheduledDateTime < GETDATE())
			BEGIN
				EXEC usp_CRM_CLR_RedisDripEmailBacklogLPUSH @IdClient, @IdDripEmail, @FileServiceUrl
			END
			ELSE
			BEGIN
				EXEC usp_CRM_CLR_RedisDripEmailScheduledZADD @IdClient, @IdDripEmail, @ScheduledDateTime, @FileServiceUrl
			END		
		END

		SELECT 'SUCCESS'
	END TRY
	BEGIN CATCH
		SELECT ERROR_MESSAGE()
	END CATCH
END

GO

GRANT EXEC ON [dbo].[usp_CRM_Redis_AddDripEmail] TO [crm]