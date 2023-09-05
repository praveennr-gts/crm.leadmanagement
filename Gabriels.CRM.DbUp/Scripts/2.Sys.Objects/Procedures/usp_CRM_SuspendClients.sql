SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SuspendClients] (@CL_Name VARCHAR(500))
AS
BEGIN
	BEGIN TRY
		BEGIN TRAN
			DECLARE @IdWeb INT
			DECLARE @ErrorMsg INT
			
			-- View EI_GABRIELS get information of clients from endeca table
			
			SET @IdWeb = (select IdWebSite from vw_Admin_Website WHERE WebsiteName Like '%'+@CL_Name+'%' )
			
			UPDATE A SET Active = 'N'
			FROM appuser A
			INNER JOIN AppUser_Contexts AC
				ON A.IdAppUser = AC.IdAppUser
			INNER JOIN Cache_ParentAccounts B
				ON AC.IdAccount = B.IdAccount
				AND AC.IdAccountGroup = B.IdAccountGroup
			WHERE B.IdWebsite = @IdWeb;
			
			UPDATE A SET IdNotificationPreference = 0
				FROM Configuration_Feature A INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup
				LEFT JOIN Configuration_WebsitePrimaryAccount c ON C.IdWebsite = @IdWeb
	WHERE 
		(
			A.IdAccount = B.IdAccount
			OR (
				A.IdAccount = 0
				AND C.IdWebsite IS NULL
				)
			)
			AND B.IdWebsite = @IdWeb;
			
			COMMIT TRAN
	END TRY
	BEGIN CATCH
		
		IF @@TRANCOUNT > 0
		ROLLBACK TRAN
		
		PRINT '*************Error Detail****************'
		PRINT 'Error Number  :' + CAST(ERROR_NUMBER() AS VARCHAR)
		PRINT 'Error Severity:' + CAST(ERROR_SEVERITY() AS VARCHAR)
		PRINT 'Error State   :' + CAST(ERROR_STATE() AS VARCHAR)
		PRINT 'Error Line    :' + CAST(ERROR_LINE() AS VARCHAR)
		PRINT 'Error Message :' + ERROR_MESSAGE()
	
	END CATCH

END
GO
GRANT EXEC
	ON [dbo].usp_CRM_SuspendClients
	TO [crm]