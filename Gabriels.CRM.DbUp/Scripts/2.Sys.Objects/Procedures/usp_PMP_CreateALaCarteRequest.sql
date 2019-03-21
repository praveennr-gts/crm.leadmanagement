SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_CreateALaCarteRequest') IS NOT NULL
	DROP PROCEDURE usp_PMP_CreateALaCarteRequest
GO

CREATE PROCEDURE [dbo].[usp_PMP_CreateALaCarteRequest]
    @CreatedBy INT,
    @Assignee INT,
    @Services VARCHAR(500) = NULL,
    @IdListing VARCHAR(500) = NULL,
    @Address NVARCHAR(500) = NULL
    
AS
BEGIN

    SET NOCOUNT ON;

	IF EXISTS(SELECT 1 FROM Project_Tasks WHERE IdTaskType in(3)
                AND IdListing=@IdListing
                AND (CreatedBy=@CreatedBy OR Assignee=@CreatedBy OR InitialAssignee=@CreatedBy OR dbo.udf_IsUserAuthorized(@CreatedBy, 'pmp-task-admin') = 1 OR (Reporter=@CreatedBy AND dbo.udf_IsUserAuthorized(@CreatedBy, 'view-pmp-task') = 1)) AND IdStatus<>12)
	RAISERROR ('ALa Carte Request Already Exists', 16, 1);

    
    DECLARE @idTaskType INT = 3
    DECLARE @idParentTask INT
    DECLARE @description NVARCHAR(MAX)
	DECLARE @title NVARCHAR(MAX)

    
    CREATE TABLE #Services
    (	
		OrderNo INT,
    	IdService INT
	)
	
    INSERT INTO #Services
	SELECT a.Id, CAST(a.Value AS INT)
	FROM dbo.Split(@Services,',') a
	WHERE ISNULL(a.Value,'') <> ''
	ORDER BY a.Id
    
    -- build task description
    SET @description = 'Property Marketing A La Carte Request'
    SET @description = @description + '<br /><br />'
    SET @description = @description + 'Services selected: <br />'+
        SUBSTRING(
            (SELECT ', ' + ServiceName AS [text()] 
                FROM PropertyMarketing_Services
                WHERE IdService IN (SELECT IdService FROM #Services) FOR XML PATH ('')
        ), 3, 1000)

	SET @title='Property Marketing A La Carte Request'

    -- create parent task
    EXEC @idParentTask = usp_Project_CreateTask 
        @IdListing = @IdListing, 
        @Title = @title,
        @Description = @description,
        @CreatedBy = @CreatedBy,
        @Assignee = @Assignee,
        @Address = @Address,
        @Type = -1,
        @IdTaskType = @idTaskType

    
    DECLARE @serviceId INT
    DECLARE @subtaskId INT
	DECLARE @subtaskType INT
    
    -- create subtasks for each of the items in the list of services
    DECLARE cursor_aLaCarteItemsSubtasks CURSOR FOR  
        SELECT IdService
        FROM #Services

    OPEN cursor_aLaCarteItemsSubtasks   
    FETCH NEXT FROM cursor_aLaCarteItemsSubtasks INTO @serviceId

    WHILE @@FETCH_STATUS = 0   
    BEGIN
			-- build title and description, and get task type
			SELECT 
					@title = a.ServiceName + '(' + b.CategoryName + ')',
					@description = b.Notes + '<br /><br />' + a.Description,
					@subtaskType = a.IdTaskType
				FROM PropertyMarketing_Services a
					INNER JOIN PropertyMarketing_ServiceCategories b ON a.IdCategory = b.IdCategory
				WHERE a.IdService=@serviceId
            
            -- insert the task
            EXEC @subtaskId = usp_Project_CreateTask
                @IdParentTask = @idParentTask,
                @IdListing = @IdListing, 
                @Title = @title,
                @Description = @description,
                @CreatedBy = @CreatedBy,
                @Assignee = @Assignee,
                @Address = @Address,
                @Type = -1,
                @IdTaskType = @subtaskType
                
            -- mark the task as not active (tasks will be active only when the parent task get accepted)
            UPDATE Project_Tasks SET Active = 0 WHERE IdTask = @subtaskId
            
            FETCH NEXT FROM cursor_aLaCarteItemsSubtasks INTO @serviceId  
    END   

    CLOSE cursor_aLaCarteItemsSubtasks
    DEALLOCATE cursor_aLaCarteItemsSubtasks


	SELECT @idParentTask as 'Result'; 

END 

GO

GRANT EXEC
	ON [dbo].usp_PMP_CreateALaCarteRequest
	TO [crm]