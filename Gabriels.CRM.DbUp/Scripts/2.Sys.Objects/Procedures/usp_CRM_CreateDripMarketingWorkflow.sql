SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateDripMarketingWorkflow] @IdAppUserContext  INT,
	@Name VARCHAR(200) = '',
	@Description VARCHAR (2000) = '',
	@IdCampaignType INT = 50,
	@FixedDate CHAR(1) = 'Y',
	@IdDripMarketingWorkflowCopySource INT = NULL,
	@Status INT = 10
AS
BEGIN

	DECLARE @AccountHierarchy NVARCHAR(200),
	@IdAccount INT,
	@IdAccountGroup INT,
	@IdAgent VARCHAR(50) = NULL

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount) 	

	INSERT INTO dbo.DripMarketingWorkflow
	        ( Name ,
	          Description ,
	          IdAgent ,
	          IdAccount ,
	          IdAccountGroup ,
	          [Status] ,
	          IdCampaignType,
	          FixedDate,
			  AccountHierarchy,
			  IsShared
	        )
	VALUES  ( @Name , -- Name - varchar(60)
	          @Description , -- Description - varchar(400)
	          ISNULL(@IdAgent, '') , -- IdAgent - varchar(50)
	          @IdAccount , -- IdAccount - int
	          @IdAccountGroup , -- IdAccountGroup - int
	          @Status ,
	          @IdCampaignType,  -- IdCampaignType - int
	          @FixedDate,
			  @AccountHierarchy,
			  CASE WHEN @Status = 10 THEN 1 
					WHEN @Status = 20 THEN 0 END
	        )

	DECLARE @IdDripMarketingWorkflow INT
	SET @IdDripMarketingWorkflow = SCOPE_IDENTITY() 

	IF @IdDripMarketingWorkflowCopySource IS NOT NULL
		INSERT INTO dbo.DripMarketingWorkflowTask
		        ( IdDripMarketingWorkflow ,
		          Description ,
		          Sequence ,
		          TaskType ,
		          DelayInDays ,
		          Email_Subject ,
		          Email_Body ,
		          CalendarEvent_Title ,
		          CalendarEvent_Description ,
		          DateModified,
		          Email_From,
		          Email_BCC,
		          DelayUnit,
		          DelayValue,
		          ScheduledDate
		        )
		SELECT @IdDripMarketingWorkflow,
			Description,
			Sequence,
			TaskType,
			DelayInDays,
			Email_Subject,
			Email_Body,
			CalendarEvent_Title,
			CalendarEvent_Description,
			GETDATE(),
			Email_From,
			Email_BCC,
			ISNULL(DelayUnit,''),
			ISNULL(DelayValue,''),
			ISNULL(ScheduledDate,'')
		FROM dbo.DripMarketingWorkflowTask WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflowCopySource
		AND Active = 'Y'


	SELECT @IdDripMarketingWorkflow AS IdDripMarketingWorkflow
	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateDripMarketingWorkflow
	TO [crm]