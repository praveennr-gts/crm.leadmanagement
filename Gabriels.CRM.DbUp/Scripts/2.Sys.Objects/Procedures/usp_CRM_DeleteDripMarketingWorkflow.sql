SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_DeleteDripMarketingWorkflow] @IdAppUserContext VARCHAR(500)
	,@IdDripMarketingWorkflow INT
AS
BEGIN
	DECLARE @IdAccount INT
	DECLARE @IdAccountGroup INT
	DECLARE @IdAgent VARCHAR(50)
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.[vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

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
		SET [Status] = -10
		WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteDripMarketingWorkflow
	TO [crm]