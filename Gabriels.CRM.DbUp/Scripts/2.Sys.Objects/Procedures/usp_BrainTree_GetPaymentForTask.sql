SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_BrainTree_GetPaymentForTask') IS NOT NULL
    DROP PROCEDURE usp_BrainTree_GetPaymentForTask
GO

CREATE PROCEDURE [dbo].[usp_BrainTree_GetPaymentForTask]
@IdAppUser INT,
@IdTask INT

AS
BEGIN

SET NOCOUNT ON;
	
	BEGIN TRY

		-- Return error if you are not the valid user
		IF NOT EXISTS(SELECT 1 FROM Project_Tasks WHERE IdTask = @IdTask AND  (CreatedBy=@IdAppUser OR Assignee=@IdAppUser OR InitialAssignee=@IdAppUser OR dbo.udf_IsUserAuthorized(@IdAppUser, 'aod-task-admin') = 1))
			RAISERROR ('You don''t have access to this task', 16, 1);

	select IdTask,IdTransaction,CreatedAt,IdCustomer,PaymentToken,UpdatedAt,IdAppUser from BrainTree_Task_Transactions where IdTask=@IdTask

		
    END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		SELECT 1 AS Result;
    END CATCH
    
END
GO

GRANT EXEC ON [dbo].[usp_BrainTree_GetPaymentForTask] TO [crm]