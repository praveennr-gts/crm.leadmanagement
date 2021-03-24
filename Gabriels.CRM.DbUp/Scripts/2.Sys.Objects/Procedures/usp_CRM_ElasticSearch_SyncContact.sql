
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ElasticSearch_SyncContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_ElasticSearch_SyncContact
GO
--exec usp_CRM_ElasticSearch_SyncContact 524257, 2340928, 'update'
CREATE PROCEDURE [dbo].[usp_CRM_ElasticSearch_SyncContact] @IdContactChangeLog INT, @IdContact INT, @Action VARCHAR(50)
AS
BEGIN
	
	SET NOCOUNT ON;

	DECLARE @ApplicationServiceUrl VARCHAR(250) = dbo.udf_CRM_GetEnvironmentVariable('ApplicationServiceUrl') + '/api/ElasticSearchContactSync/PerformSynchronizationFireAndForget';
	--PRINT @ApplicationServiceUrl
	BEGIN TRY
		EXEC usp_CRM_CLR_SyncContactToElasticSearch @IdContactChangeLog
			,@IdContact
			,@Action
			,@ApplicationServiceUrl

		--PRINT 'SUCCESS'
	END TRY

	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(500);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		EXEC xp_logevent 60000
			,@ErrorMessage
			,'error';

		--PRINT ERROR_MESSAGE()
	END CATCH
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_ElasticSearch_SyncContact
	TO [crm]