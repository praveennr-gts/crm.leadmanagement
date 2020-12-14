SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateDripMarketingWorkflow') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateDripMarketingWorkflow
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateDripMarketingWorkflow]
	@IdAccount INT,
	@IdAccountGroup INT,
	@IdAgent VARCHAR(50) = NULL,
	@Name VARCHAR(200) = '',
	@Description VARCHAR (2000) = '',
	@IdCampaignType INT = 50,
	@FixedDate CHAR(1) = 'Y',
	@IdDripMarketingWorkflowCopySource INT = NULL
AS
BEGIN

	DECLARE @AccountHierarchy NVARCHAR(200)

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
	          Active ,
	          IdCampaignType,
	          FixedDate,
			  AccountHierarchy
	        )
	VALUES  ( @Name , -- Name - varchar(60)
	          @Description , -- Description - varchar(400)
	          ISNULL(@IdAgent, '') , -- IdAgent - varchar(50)
	          @IdAccount , -- IdAccount - int
	          @IdAccountGroup , -- IdAccountGroup - int
	          'Y' , -- Active - char(1)
	          @IdCampaignType,  -- IdCampaignType - int
	          @FixedDate,
			  @AccountHierarchy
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