SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AOD_CreateTask') IS NOT NULL
	DROP PROCEDURE usp_AOD_CreateTask
GO

CREATE PROCEDURE [dbo].[usp_AOD_CreateTask]
@Name NVARCHAR(500),
@Type INT,
@Notes VARCHAR(MAX)=NULL,
@Address NVARCHAR(500),
@StartDate DATETIME=NULL,
@EndDate DATETIME,
@IdAppUserContext INT,
@IdAssignee INT

AS
BEGIN

	---SET NOCOUNT ON;

	BEGIN TRY

	DECLARE @IdWebsite INT,
			@IdCreatedBy INT,
			@IdTaskRef VARCHAR(20),
			@TaskCount INT = 0,
			@IdAccountGroup INT,
			@IdAccount INT

			

	SELECT @IdCreatedBy=IdAppuser,@IdAccountGroup=IdAccountGroup,@IdAccount=IdAccount FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext=@IdAppUserContext

	SELECT @IdWebsite=IdWebSite FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup=@IdAccountGroup
	AND IdAccount=@IdAccount

	SELECT @IdCreatedBy=IdAppuser FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext=@IdAppUserContext
		
	SELECT @TaskCount = COUNT(IdTask)+1 FROM AOD_Tasks WHERE IdWebsite = @IdWebsite;
		
	SELECT @IdTaskRef = ReferenceKey + '-' + CAST(@TaskCount AS VARCHAR(10))
	FROM AOD_Config
	WHERE IdWebsite = @IdWebsite

	INSERT INTO AOD_Tasks
		(IdWebsite,Name,Type,Status,DateCreated,DateUpdated,CreatedBy,
		Assignee,StartDate,EndDate,IdTaskRef,Active,Address)

	SELECT IdWebsite	=@IdWebsite,
		Name			=@Name,
		Type			=@Type,
		Status			=1,
		DateCreated		=GetDate(),
		DateUpdated		=GetDate(),
		CreatedBy		=@IdCreatedBy,
		Assignee		=@IdAssignee,
		StartDate		=@StartDate,
		EndDate			=@EndDate,
		IdTaskRef		=@IdTaskRef,
		Active			=1,
		Address			=@Address



	DECLARE @IdTask INT;
		SET @IdTask = SCOPE_IDENTITY();

	IF ISNULL(@Notes,'')<>''
	INSERT INTO Project_Submissions
			(IdTask,IdStatus,Comments,DateCreated,CreatedBy,Active)
	SELECT IdTask	=@IdTask,
		IdStatus		=1,
		Comments	=@Notes,
		DateCreated =getdate(),
		CreatedBy	=@IdCreatedBy,
		Active		=1

	SELECT @IdTask AS Result ;
    END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		Select -1 as Result ;
    END CATCH
    
END
GO

GRANT EXEC ON usp_AOD_CreateTask TO crm
GO