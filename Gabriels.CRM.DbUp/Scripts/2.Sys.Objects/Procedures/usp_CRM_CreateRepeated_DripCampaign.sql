SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateRepeated_DripCampaign]
AS
BEGIN
	DECLARE @MinCount INT = 1
		,@MaxCount INT

	DROP TABLE IF EXISTS #DripMarketingWorkflow
	
		CREATE TABLE #DripMarketingWorkflow (
			Row_Id INT Identity(1, 1)
			,IdDripMarketingWorkflow INT
			)

	INSERT INTO #DripMarketingWorkflow (IdDripMarketingWorkflow)
	SELECT IdDripMarketingWorkflow
	FROM DripMarketingWorkflow WITH (NOLOCK)
	WHERE FixedDate = 'Y'
		AND IsRepeat = 1
		AND [Status] = 10

	SET @MaxCount = (
			SELECT MAX(Row_Id)
			FROM #DripMarketingWorkflow
			)

	WHILE (@MinCount <= @MaxCount)
	BEGIN
		DECLARE @IdDripMarketingWorkflow INT
			,@IdContact INT
			,@IdLead INT
			,@MinId INT
			,@MaxId INT
			,@CreatedBy VARCHAR(150)
			,@IdAppUserContext INT

		SET @IdDripMarketingWorkflow = (
				SELECT IdDripMarketingWorkflow
				FROM #DripMarketingWorkflow
				WHERE Row_Id = @MinCount
				)

		UPDATE DripMarketingWorkflowTask
		SET ScheduledDate = DATEADD(YEAR, 1, ScheduledDate)
		WHERE [Description] = 'Happy New Year''s'

		UPDATE DripMarketingWorkflowTask
		SET ScheduledDate = DATEADD(YEAR, 1, ScheduledDate)
		WHERE [Description] = 'Celebrating Juneteenth Day'

		UPDATE DripMarketingWorkflowTask
		SET ScheduledDate = DATEADD(YEAR, 1, ScheduledDate)
		WHERE [Description] = 'Happy Independence Day'

		UPDATE DripMarketingWorkflowTask
		SET ScheduledDate = DATEADD(YEAR, 1, ScheduledDate)
		WHERE [Description] = 'Holiday Greetings'

		UPDATE DripMarketingWorkflowTask
		SET ScheduledDate = DATEADD(wk, 2, DATEADD(wk, DATEDIFF(wk, 0, dateadd(dd, 6 - datepart(day, DATEADD(YEAR, 1, ScheduledDate)), DATEADD(YEAR, 1, ScheduledDate))), 0))
		WHERE [Description] = 'Celebrating MLK Day'
			AND IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		UPDATE DripMarketingWorkflowTask
		SET ScheduledDate = DATEADD(wk, 2, DATEADD(wk, DATEDIFF(wk, 0, dateadd(dd, 6 - datepart(day, DATEADD(YEAR, 1, ScheduledDate)), DATEADD(YEAR, 1, ScheduledDate))), 0))
		WHERE [Description] = 'Happy Presidents'' Day'
			AND IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		UPDATE DripMarketingWorkflowTask
		SET ScheduledDate = DATEADD(wk, DATEDIFF(wk, 0, dateadd(dd, 6 - datepart(day, DATEADD(YEAR, 1, ScheduledDate)), DATEADD(YEAR, 1, ScheduledDate))), 0)
		WHERE [Description] = 'Happy Labor Day'
			AND IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		UPDATE DripMarketingWorkflowTask
		SET ScheduledDate = DATEADD(dd, - (DATEDIFF(dd, 0, DATEADD(YEAR, 1, ScheduledDate)) % 7), DATEADD(YEAR, 1, ScheduledDate))
		WHERE [Description] = 'Memorial Day Greetings'
			AND IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		UPDATE DripMarketingWorkflowTask
		SET ScheduledDate = DATEADD(DAY, (DATEDIFF(DAY, 3, DATEADD(MONTH, DATEDIFF(MONTH, 0, DATEADD(YEAR, 1, ScheduledDate)), 0)) / 7) * 7 + 28, 3)
		WHERE [Description] = 'Happy Thanksgiving'
			AND IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		INSERT INTO Archive_RepeatedDripCamapigns (
			Id
			,IdDripMarketingWorkflow
			,IdCampaign
			,IdAppUserContext
			,IdLead
			,CreatedBy
			,DateCreated
			)
		SELECT Id
			,IdDripMarketingWorkflow
			,IdCampaign
			,IdAppUserContext
			,IdLead
			,CreatedBy
			,DateCreated
		FROM RepeatedDripCamapigns

		TRUNCATE TABLE RepeatedDripCamapigns

		INSERT INTO RepeatedDripCamapigns (
			IdDripMarketingWorkflow
			,IdCampaign
			,IdAppUserContext
			,IdLead
			,CreatedBy
			,DateCreated
			)
		SELECT a.IdDripMarketingWorkflow
			,b.IdCampaign
			,b.IdAppUserContext
			,b.IdLead
			,b.CreatedBy
			,GETDATE()
		FROM Campaign_DripMarketing A WITH (NOLOCK)
		INNER JOIN Campaign B WITH (NOLOCK) ON A.IdCampaign = B.IdCampaign
		WHERE A.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
			AND B.Active = 'Y'

		DELETE B
		FROM Campaign_DripMarketing A
		INNER JOIN Queue_DripEmail B ON A.IdCampaign = B.IdCampaign
		WHERE A.IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		DELETE B
		FROM Campaign_DripMarketing A
		INNER JOIN Campaign B ON A.IdCampaign = B.IdCampaign
		WHERE A.IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		DELETE
		FROM Campaign_DripMarketing
		WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		IF EXISTS (
				SELECT TOP 1 1
				FROM RepeatedDripCamapigns
				)
		BEGIN
			SET @MinId = 1
			SET @MaxId = (
					SELECT MAX(Id)
					FROM RepeatedDripCamapigns
					)

			WHILE (@MinId <= @MaxId)
			BEGIN
				SET @IdLead = (
						SELECT IdLead
						FROM RepeatedDripCamapigns
						WHERE Id = @MinId
						)
				SET @IdContact = (
						SELECT B.IdContact
						FROM Lead A WITH (NOLOCK)
						INNER JOIN Contact B WITH (NOLOCK) ON A.IdContact = B.IdContact
						WHERE A.IdLead = @IdLead
							AND B.Active = 1
						)
				SET @CreatedBy = (
						SELECT CreatedBy
						FROM RepeatedDripCamapigns
						WHERE Id = @MinId
						)
				SET @IdAppUserContext = (
						SELECT IdAppUserContext
						FROM RepeatedDripCamapigns
						WHERE Id = @MinId
						)

				IF ISNULL(@IdContact, '') <> ''
				BEGIN
					EXEC [usp_CRM_CreateCampaign_DripMarketing] @IdContact = @IdContact
						,@IdDripMarketingWorkflow = @IdDripMarketingWorkflow
						,@CreatedBy = @CreatedBy
						,@IdCampaignType = 50
						,@IdAppUserContext = @IdAppUserContext
				END

				SET @MinId = @MinId + 1
			END
		END

		SET @MinCount = @MinCount + 1
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_CreateRepeated_DripCampaign]
	TO [crm]