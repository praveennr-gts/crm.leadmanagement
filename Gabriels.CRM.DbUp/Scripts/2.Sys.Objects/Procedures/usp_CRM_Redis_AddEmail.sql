
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_Redis_AddEmail') IS NOT NULL
	DROP PROCEDURE usp_CRM_Redis_AddEmail
GO

CREATE PROCEDURE [dbo].[usp_CRM_Redis_AddEmail] @IdEmail INT
AS
BEGIN
	RETURN;

	SET NOCOUNT ON;

	DECLARE @IdWebsite INT = 0;

	SELECT @IdWebsite = d.IdWebsite
	FROM Queue_Email a WITH (NOLOCK)
	INNER JOIN CampaignEmail b WITH (NOLOCK) ON a.IdCampaignEmail = b.IdCampaignEmail
	INNER JOIN Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
	INNER JOIN Cache_ParentAccounts d WITH (NOLOCK) ON c.IdAccountGroup = d.IdAccountGroup
		AND c.IdAccount = d.IdAccount
	WHERE a.IdEmail = @IdEmail

	DECLARE @IdClient INT = dbo.udf_GetRedisPrefixByIdWebsite(@IdWebsite)
	DECLARE @EmailServiceUrl VARCHAR(50) = dbo.udf_CRM_GetEnvironmentVariable('EmailServiceUrl');

	--SET @FileServiceUrl = 'http://10.20.4.124:9401';
	BEGIN TRY
		EXEC usp_CRM_CLR_RedisMailQueueBacklogZADD @IdClient
			,@IdEmail
			,@EmailServiceUrl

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
	ON [dbo].usp_CRM_Redis_AddEmail
	TO [crm]