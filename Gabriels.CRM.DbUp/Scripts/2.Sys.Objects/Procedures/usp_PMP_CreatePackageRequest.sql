SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_CreatePackageRequest') IS NOT NULL
	DROP PROCEDURE usp_PMP_CreatePackageRequest
GO

CREATE PROCEDURE [dbo].[usp_PMP_CreatePackageRequest]
    @CreatedBy INT,
    @Assignee INT,
    @IdPackage INT,
    @ExtraOptions VARCHAR(500) = NULL,
    @IdListing VARCHAR(500) = NULL,
    @Address NVARCHAR(500) = NULL,
    @CustomUrl VARCHAR(500) = NULL,
    @IncludePriceOnBrochure BIT = 0,
    @IncludeCoListingAgent BIT = 0,
    @ImagesList VARCHAR(MAX) = NULL,
    @Notes VARCHAR(MAX) = NULL
    
AS
BEGIN

    SET NOCOUNT ON;

	IF EXISTS(SELECT 1 FROM Project_Tasks WHERE IdTaskType in(9)
                AND IdListing=@IdListing
                AND (CreatedBy=@CreatedBy OR Assignee=@CreatedBy OR InitialAssignee=@CreatedBy OR dbo.udf_IsUserAuthorized(@CreatedBy, 'pmp-task-admin') = 1 OR (Reporter=@CreatedBy AND dbo.udf_IsUserAuthorized(@CreatedBy, 'view-pmp-task') = 1)) AND IdStatus<>12)
	RAISERROR ('PMP Package Request Already Exists', 16, 1);
    
    DECLARE @idTaskType INT = 9
    DECLARE @idParentTask INT
    DECLARE @packageName VARCHAR(128)
    DECLARE @description NVARCHAR(MAX)
	DECLARE @title NVARCHAR(MAX), @OriginalAssignee INT,
	@CreateTask BIT=1,
	@ExistingPropertyWebsiteUrl VARCHAR(MAX)=NULL,
	@ExistingPropertyDomain VARCHAR(200),
	@CreatePropertyWebsiteTask BIT

	
	SELECT @ExistingPropertyWebsiteUrl=ISNULL(DedicatedDomain,WebsiteUrl),
	@ExistingPropertyDomain=DedicatedDomain
	FROM Listing_PropertyWebsite
	WHERE IdListing=@IdListing

	SET @CreatePropertyWebsiteTask=
	CASE WHEN ISNULL(@ExistingPropertyWebsiteUrl,'')='' THEN 1
			WHEN ISNULL(@ExistingPropertyWebsiteUrl,'')<>'' AND ISNULL(@ExistingPropertyDomain,'')='' AND ISNULL(@CustomUrl,'')<>'' THEN 1 
			ELSE 0 END

	DECLARE @designerForSpecificTasks INT
	SELECT @designerForSpecificTasks = IdAppuser
		FROM AppUser WHERE email='valerie@atlantafinehomes.com'

	SET @OriginalAssignee=@Assignee
    
    CREATE TABLE #PackageExtraOption
    	(	OrderNo INT,
    		IdExtraOption VARCHAR(50)
	)
	
    INSERT INTO #PackageExtraOption
	SELECT a.Id, a.Value
	FROM dbo.Split(@ExtraOptions,',') a
	WHERE ISNULL(a.Value,'') <> ''
	ORDER BY a.Id

	SET @CreateTask=CASE WHEN EXISTS(SELECT 1 FROM #PackageExtraOption WHERE IdExtraOption IN(1,5,10,11,12)) 
					THEN 0 ELSE 1 END
    
	-- get the package name
    SELECT @packageName = Name FROM PropertyMarketing_Packages WHERE IdPackage = @IdPackage

    -- build task description
    SET @description = 'Property Marketing Package - ' + @packageName
    SET @description = @description + '<br /><br />'
	SET @description = @description + 'Package Individual Task Types: <br />'+
		SUBSTRING(
            (SELECT Name + 'brr' AS [text()] 
                FROM PropertyMarketing_Packages_TaskTypes
                WHERE IdPackage=@IdPackage
				AND 1=CASE WHEN IdPackageTaskType IN(2,7,13) AND @CreateTask=0 THEN 0
				ELSE 1 END  FOR XML PATH ('')
        ), 0, 1000)
	SET @description = @description + '<br /><br />'
    SET @description = @description + 'Extra options selected: <br />'+
        ISNULL(SUBSTRING(
            (SELECT Name + 'brr' AS [text()] 
                FROM PropertyMarketing_Packages_ExtraOptions
                WHERE IdPackage=@IdPackage AND IdExtraOption IN (SELECT IdExtraOption FROM #PackageExtraOption) FOR XML PATH ('')
        ), 0, 1000),'')
    SET @description = @description + '<br /><br />'
	SET @description = @description + ('Include price on brochure: ' + (CASE @IncludePriceOnBrochure WHEN 1 THEN 'Yes' ELSE 'No' END))
    SET @description = @description + '<br />'
    SET @description = @description + ('Include co-listing agent: ' + (CASE @IncludeCoListingAgent WHEN 1 THEN 'Yes' ELSE 'No' END))

	SET @description=REPLACE(@description,'brr','<br />')
    
    
    

	SET @title='Property Marketing Package - ' + @packageName

    -- create parent task
    EXEC @idParentTask = usp_Project_CreateTask 
        @IdListing = @IdListing, 
        @Title = @title,
        @Description = @description,
        @CreatedBy = @CreatedBy,
        @Assignee = @Assignee,
        --@Notes = @Notes,
        @Address = @Address,
        @Type = -1,
        @IdTaskType = @idTaskType


		
   
    
    DECLARE @subtaskType INT
    DECLARE @subtaskId INT
    DECLARE @subtaskName VARCHAR(300),
	@IdPackageTaskType INT
    ---DECLARE @ExtraOptionName VARCHAR(300)
    
    -- create subtasks for each of the items in the package
    DECLARE cursor_packageItemsSubtasks CURSOR FOR  
        SELECT IdTaskType, Name , IdPackageTaskType
        FROM PropertyMarketing_Packages_TaskTypes
        WHERE IdPackage = @IdPackage
		AND 1=CASE WHEN IdPackageTaskType IN(2,7,13) AND @CreateTask=0 THEN 0
				ELSE 1 END

    OPEN cursor_packageItemsSubtasks   
    FETCH NEXT FROM cursor_packageItemsSubtasks INTO @subtaskType, @subtaskName, @IdPackageTaskType

    WHILE @@FETCH_STATUS = 0   
    BEGIN
            -- by default, no description for subtasks
            SET @description = NULL

			SET @title = NULL
            
            -- for property website task, append custom URL to description
            IF @subtaskType = 11 
            BEGIN
                SET @description = ISNULL(@description, '') + (CASE WHEN ISNULL(@CustomUrl,'')=''  THEN 'This property website does not use custom domain.' ELSE 'Property website domain: <a href="http://' + @CustomUrl+'">'+@CustomUrl+'</a>' END) + ' <br />'
				SET @description = ISNULL(@description, '')+ (CASE WHEN ISNULL(@ExistingPropertyWebsiteUrl,'')<>'' THEN 'Existing URL- <a href="http://'+@ExistingPropertyWebsiteUrl+'">'+@ExistingPropertyWebsiteUrl+'</a>' ELSE '' END)
				
            END
            
            -- for brochures, append option for price to description
            IF @subtaskType = 13 
            BEGIN
                SET @description = ISNULL(@description, '') + ('Include price on brochure: ' + (CASE @IncludePriceOnBrochure WHEN 1 THEN 'Yes' ELSE 'No' END)) + ' <br />'
            END

            -- for brochures or eblast, append option for co-listing agent to description
            IF @subtaskType = 13 OR @subtaskType = 10 
            BEGIN
                SET @description = ISNULL(@description, '') + ('Include co-listing agent: ' + (CASE @IncludeCoListingAgent WHEN 1 THEN 'Yes' ELSE 'No' END)) + ' <br />'
            END

			SET @title=CASE WHEN @IdPackageTaskType=14 THEN @packageName + ' Package Subtask - ' + @subtaskName+' - Custom'
							ELSE @packageName + ' Package Subtask - ' + @subtaskName END

			IF @description IS NULL
				SET @description= @subtaskName

			SET @Assignee=CASE 
								WHEN @IdPackage IN(1,2) AND @IdPackageTaskType IN(3,8) AND @subtaskType = 13 THEN @designerForSpecificTasks 
								ELSE @OriginalAssignee 
							END
            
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
            
            IF ISNULL(@CustomUrl,'')<>'' AND @subtaskType=11 AND @CreatePropertyWebsiteTask=1
				INSERT INTO PropertyMarketing_Tasks_PropertyWebsiteDomains
				SELECT @subtaskId,@CustomUrl

			IF @CreatePropertyWebsiteTask=0 AND @subtaskType=11
			BEGIN

			DECLARE @CloseComment VARCHAR(2000)

			SET @CloseComment='This task was automatically closed because this property already has a website created with URL as <a href="http://'+@ExistingPropertyWebsiteUrl+'">'+@ExistingPropertyWebsiteUrl+'</a>'

			EXEC [usp_Project_CreateSubmission]
    		@IdTask =@subtaskId,
    		@Comments =@CloseComment,
			@CreatedBy =@CreatedBy,
			@ReturnValue=0,
			@AttachmentUrl ='',
			@AttachmentName ='',
			@TriggerNotifications =0

			UPDATE Project_Tasks SET Active = 0,IdStatus=6 WHERE IdTask = @subtaskId

			END


            
            FETCH NEXT FROM cursor_packageItemsSubtasks INTO @subtaskType, @subtaskName, @IdPackageTaskType
    END   

    CLOSE cursor_packageItemsSubtasks
    DEALLOCATE cursor_packageItemsSubtasks
    
    -- create subtasks for each of the extra options
    IF EXISTS(SELECT 1 FROM #PackageExtraOption)
    BEGIN
    
    
        DECLARE cursor_packageItemsExtraOptions CURSOR FOR  
            SELECT IdTaskType, Name ,IdExtraOption
            FROM PropertyMarketing_Packages_ExtraOptions
            WHERE IdPackage = @IdPackage
            AND IdExtraOption IN (SELECT IdExtraOption FROM #PackageExtraOption)

    	
		OPEN cursor_packageItemsExtraOptions   
		FETCH NEXT FROM cursor_packageItemsExtraOptions INTO @subtaskType, @subtaskName, @IdPackageTaskType

		WHILE @@FETCH_STATUS = 0   
		BEGIN
				-- by default, no description for subtasks
				SET @description = NULL


				-- for property website task, append custom URL to description
				IF @subtaskType = 11 
				BEGIN
					SET @description = ISNULL(@description, '') + (CASE @CustomUrl WHEN NULL THEN 'This property website does not use custom domain.' ELSE 'Property website domain: <a href="http://' + @CustomUrl+'">'+@CustomUrl+'</a>' END) + ' <br />'
				END
            
				-- for brochures, append option for price to description
				IF @subtaskType = 13 
				BEGIN
					SET @description = ISNULL(@description, '') + ('Include price on brochure: ' + (CASE @IncludePriceOnBrochure WHEN 1 THEN 'Yes' ELSE 'No' END)) + ' <br />'
				END

				-- for brochures or eblast, append option for co-listing agent to description
				IF @subtaskType = 13 OR @subtaskType = 10 
				BEGIN
					SET @description = ISNULL(@description, '') + ('Include co-listing agent: ' + (CASE @IncludeCoListingAgent WHEN 1 THEN 'Yes' ELSE 'No' END)) + ' <br />'
				END

				SET @title = @packageName + ' Package Extra Option - ' + @subtaskName

			
				IF @description IS NULL
					SET @description= @subtaskName

				SET @Assignee=CASE 
									WHEN @IdPackageTaskType IN(2,3,6,7) AND @subtaskType = 13 THEN @designerForSpecificTasks 
									ELSE @OriginalAssignee 
								END

            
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
            
				FETCH NEXT FROM cursor_packageItemsExtraOptions INTO @subtaskType, @subtaskName ,@IdPackageTaskType
		END   

		CLOSE cursor_packageItemsExtraOptions
		DEALLOCATE cursor_packageItemsExtraOptions 

	END
    
   
       
    -- create submissions for each image in the list
    
    EXEC [usp_Project_CreateSubmission]
    	@IdTask =@IdParentTask,
    	@Comments ='Package Request Selected Photos',
    	@AttachmentUrl =@ImagesList,
    	@AttachmentName =@ImagesList,
		@CreatedBy =@CreatedBy,
		@ReturnValue=0,
		@TriggerNotifications =0

	IF ISNULL(@Notes,'')<>''
	 EXEC [usp_Project_CreateSubmission]
    	@IdTask =@IdParentTask,
    	@Comments =@Notes,
		@CreatedBy =@CreatedBy,
		@AttachmentUrl ='',
    	@AttachmentName ='',
		@ReturnValue=0,
		@TriggerNotifications =0

	SELECT @idParentTask as 'Result';
    

END 

GO

GRANT EXEC
	ON [dbo].usp_PMP_CreatePackageRequest
	TO [crm]