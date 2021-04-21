SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateDripMarketingWorkflow]
	@IdAppUserContext INT,
	@IdDripMarketingWorkflow INT,
	@Name VARCHAR(200) = NULL,
	@Description VARCHAR (2000) = NULL,
	@FixedDate CHAR(1) = NULL,
	@Status INT = NULL
AS
BEGIN

	DECLARE @IdAccount INT
	DECLARE @IdAccountGroup INT
	DECLARE @IdAgent VARCHAR(50)
		,@AccountHierarchy NVARCHAR(200)
		,@IdAppuser INT
		,@IsShared BIT
		,@CheckPrivate BIT = 0

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAppuser = IdAppuser
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM [vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @IsShared = IsShared
	FROM DripMarketingWorkflow
	WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow

	IF (
			@IsShared = 0
			AND NOT EXISTS (
				SELECT 1
				FROM WorkflowShare
				WHERE IdWorkflow = @IdDripMarketingWorkflow
				)
			AND NOT EXISTS (
				SELECT 1
				FROM [Workflow_Users]
				WHERE IdWorkflow = @IdDripMarketingWorkflow
				)
			)
	BEGIN
		SET @CheckPrivate = 1
	END

	IF (@Status = 20)
	BEGIN
		DELETE
		FROM WorkflowShare
		WHERE [IdWorkflow] = @IdDripMarketingWorkflow
			AND IdAppuserContext = @IdAppUserContext

		DELETE
		FROM [Workflow_Users]
		WHERE [IdWorkflow] = @IdDripMarketingWorkflow
			AND IdAppuser = @IdAppuser

		UPDATE dbo.DripMarketingWorkflow
		SET IsShared = 0
		WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
	END

	IF EXISTS (
			SELECT *
			FROM dbo.DripMarketingWorkflow
			WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
				AND IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR @IdAccount = 0
					OR AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
			)
	BEGIN
		UPDATE dbo.DripMarketingWorkflow
		SET Name = ISNULL(@Name, Name)
			,Description = ISNULL(@Description, Description)
			,FixedDate = ISNULL(@FixedDate, FixedDate)
			,[Status] = CASE 
				WHEN (@CheckPrivate = 1)
					THEN 20
				ELSE ISNULL(@Status, [Status])
				END
			,IsShared = CASE WHEN (@Status = 10) THEN 1
							WHEN (@Status = 20) THEN 0 END	
		WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
	END	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateDripMarketingWorkflow
	TO [crm]