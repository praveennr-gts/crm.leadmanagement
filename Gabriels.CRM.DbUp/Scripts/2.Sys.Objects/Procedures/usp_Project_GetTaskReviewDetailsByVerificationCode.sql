SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_GetTaskReviewDetailsByVerificationCode') IS NOT NULL
	DROP PROCEDURE usp_Project_GetTaskReviewDetailsByVerificationCode
GO

CREATE PROCEDURE [dbo].[usp_Project_GetTaskReviewDetailsByVerificationCode]-- 'FDBE0AFE-7473-4C6C-BD23-44E8E88CD52D'  
@VerificationCode VARCHAR(4000)  
  
AS  
BEGIN  
  
SET NOCOUNT ON;  
  
BEGIN TRY  
BEGIN TRAN  
  
IF NOT EXISTS(SELECT 1 FROM Project_ProcessReviewSubmission WITH(NOLOCK) WHERE VerificationCode=@VerificationCode AND Active=1)  
   RAISERROR ('You cannot add review now', 16, 1);
   
DECLARE @IdAccountGroup INT,
@IdAccount INT,
@IdAppUser INT,
@Host VARCHAR(500)

SELECT @IdAppUser=IdAppUser FROM Project_ProcessReviewSubmission WHERE VerificationCode=@VerificationCode

SELECT @IdAccountGroup=IdAccountGroup,
@IdAccount= dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)
FROM dbo.AppUser_Contexts
WHERE IdAppUser=@IdAppUser AND IsActive = 1

SELECT @Host=WebsiteUrl
FROM dbo.Configuration_AccountGroupCRMUrlAssociation
WHERE IdAccountGroup=@IdAccountGroup
AND (IdAccount=0 OR IdAccount=@IdAccount)
  
  
  
SELECT a.IdAppUser,  
a.IdTask,
b.IdTaskRef,
@Host as Host,  
b.IdListing,  
b.Title,  
b.Address,  
c.FirstName+' '+c.LastName as CreatedBy_FullName
  
FROM dbo.Project_ProcessReviewSubmission a  
INNER JOIN dbo.Project_tasks b  
ON a.IdTask=b.IdTask  
INNER JOIN dbo.Appuser c  
ON a.IdAppUser=c.IdAppUser  
WHERE a.VerificationCode=@VerificationCode  
  
COMMIT TRAN  
    END TRY  
      
    BEGIN CATCH  
 ROLLBACK TRAN  
   
  DECLARE @ErrorMessage NVARCHAR(MAX);  
  SELECT @ErrorMessage = ERROR_MESSAGE();  
  RAISERROR (@ErrorMessage, 16, 1);  
    
  
    END CATCH  
  
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateAppUserConfluenceHelp
	TO [crm]