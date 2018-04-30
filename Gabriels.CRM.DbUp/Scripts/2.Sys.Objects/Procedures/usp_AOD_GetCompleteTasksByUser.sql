SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AOD_GetCompleteTasksByUser') IS NOT NULL
    DROP PROCEDURE usp_AOD_GetCompleteTasksByUser
GO

CREATE PROCEDURE [dbo].[usp_AOD_GetCompleteTasksByUser]
@IdAppUser INT

AS
BEGIN

	SET NOCOUNT ON;

    BEGIN TRY

	IF NOT EXISTS(SELECT 1 FROM Project_Tasks WITH(NOLOCK) WHERE IdTaskType=2 AND Assignee=@IdAppUser AND IdStatus=9)
			RAISERROR ('There are no completed task for the user!', 16, 1);

			SELECT T.IdTask,
           IdWebsite,
           IdParentTask,
           IdListing,
           Title,
           Description,
           IdStatus,           
           T.DateCreated,
           T.DateUpdated,
           CreatedBy,
		   LTRIM(RTRIM(ISNULL(AP1.FirstName,'')+' '+ISNULL(AP1.LastName,''))) AS CreatedBy_FullName ,
		   UpdatedBy,
		   ISNULL(Assignee , 0) AS Assignee,
		   LTRIM(RTRIM(ISNULL(AP2.FirstName,'')+' '+ISNULL(AP2.LastName,''))) AS Assignee_FullName ,
		   StartDate,
           DueDate,
           IsAutoCreated,
           IdTaskRef,
		   Watchers,
		   Type as IdType,
		   IdTaskType,
		   Address
		FROM dbo.Project_Tasks T				
			INNER JOIN AppUser AP1
				ON T.CreatedBy = AP1.IdAppUser
			LEFT JOIN AppUser AP2 -- Assignee could be empty during routing process
				ON T.Assignee = AP2.IdAppUser
		WHERE T.IdTaskType=2 AND T.Assignee=@IdAppUser AND T.IdStatus=22
		AND T.Active=1
		ORDER BY  T.IdTask DESC
	END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		SELECT 1 AS Result;
    END CATCH
	END

GO

GRANT EXEC ON [dbo].[usp_AOD_GetCompleteTasksByUser] TO [crm]