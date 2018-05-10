SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AQ_GetTaskStatuses') IS NOT NULL
    DROP PROCEDURE usp_AQ_GetTaskStatuses
GO

CREATE PROCEDURE [dbo].[usp_AQ_GetTaskStatuses]  
@IdAppUser INT,
@IdTaskType VARCHAR(128)=NULL -- comma separated lists  
  
AS  
BEGIN  
  
	DECLARE @IdRecordType INT  
  
	SELECT @IdRecordType=RecordType FROM AppUser where IdAppUser=@IdAppUser  
  
	SELECT IdStatus, Name
	FROM Project_TaskStatuses  
	WHERE IdStatus IN(SELECT Distinct IdStatus 
					FROM Project_Tasks WITH(NOLOCK) 
					WHERE (Assignee=@IdAppUser OR Reporter=@IdAppUser OR CreatedBy=@IdAppUser OR InitialAssignee=@IdAppUser OR dbo.udf_IsUserAuthorized(@IdAppUser, 'view-aq-task') = 1)
							AND IdTaskType IN (15,16))  
END

GO

GRANT EXEC ON [dbo].[usp_AQ_GetTaskStatuses] TO [crm]