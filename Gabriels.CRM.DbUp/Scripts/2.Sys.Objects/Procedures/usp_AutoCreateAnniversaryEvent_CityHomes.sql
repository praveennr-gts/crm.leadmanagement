SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE dbo.usp_AutoCreateAnniversaryEvent_CityHomes
AS
BEGIN
	CREATE TABLE #Anniversary (
		IdAnniversary INT Identity
		,IdContact INT
		,Anniversary DATETIME
		,AnniversaryMonth NVARCHAR(5)
		,AnniversaryDay NVARCHAR(5)
		)

	DECLARE @Year NVARCHAR(5)
		,@MinId INT
		,@MaxId INT
		,@IdContact INT
		,@FirstName NVARCHAR(50)
		,@LastName NVARCHAR(50)
		,@EventName NVARCHAR(100)
		,@IdDripMarketingWorkflow INT
		,@IdAccount INT
		,@IdAccountGroup INT = 680
		,@IdAgent VARCHAR(50)
		,@StartDate DATETIME
		,@EndDate DATETIME
		,@Anniversary DATETIME
		,@CheckAnniversaryDate DATETIME
		,@IdAppusercontext INT
		,@IdCampaign INT

	SELECT @Year = DATEPART(YY, GETDATE())

	INSERT INTO #Anniversary (
		IdContact
		,Anniversary
		,AnniversaryMonth
		,AnniversaryDay
		)
	SELECT IdContact
		,Anniversary
		,DATEPART(MM, Anniversary) AS AnniversaryMonth
		,DATEPART(DD, Anniversary) AS AnniversaryDay
	FROM Log_AnniversaryEventsCityHome
	WHERE Active = 1
		AND DATEPART(DD, GETDATE()) = DATEPART(DD, Anniversary)
		AND DATEPART(MM, GETDATE()) = DATEPART(MM, Anniversary);

	WITH cte_MatchAnnDate
	AS (
		SELECT IdContact
			,Anniversary
			,CONVERT(DATE, @Year + '-' + AnniversaryMonth + '-' + AnniversaryDay) AS AnniversaryDate
		FROM #Anniversary
		)
	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY IdContact
			) RowId
	INTO #InsertAnniversary
	FROM cte_MatchAnnDate

	IF EXISTS (
			SELECT TOP 1 1
			FROM #InsertAnniversary
			)
	BEGIN
		SELECT @MinId = MIN(RowId)
			,@MaxId = MAX(RowId)
		FROM #InsertAnniversary

		WHILE @MinId <= @MaxId
		BEGIN
			SELECT @IdContact = IdContact
				,@CheckAnniversaryDate = AnniversaryDate
			FROM #InsertAnniversary
			WHERE RowId = @MinId

			SELECT @IdAccount = IdAccount
				,@Anniversary = CONVERT(DATE, Anniversary)
				,@Idagent = CASE 
					WHEN ISNULL(IdAgent, '') <> ''
						THEN Idagent
					ELSE ''
					END
			FROM CONTACT
			WHERE IdContact = @IdContact
				AND IdAccountGroup = 680
				AND Active = 1

			SELECT TOP 1 @IdAppUserContext = IdAppUserContext
			FROM Appuser_contexts
			WHERE IdAgent = @IdAgent
				AND IdAccountGroup = 680

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM CalendarEvent
					WHERE IdContact = @Idcontact
						AND IdEventStatus = 10
						AND CONVERT(DATE, StartDate) = @CheckAnniversaryDate
						AND Title LIKE '%Anniversary%'
					)
			BEGIN
				SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
				FROM DripMarketingWorkflow
				WHERE [NAME] = 'Happy Anniversary'
					AND IdAccountGroup = 680
					AND [Status] = 10

				EXEC [usp_CRM_CreateCampaign_DripMarketing] @IdContact = @IdContact
					,@IdDripMarketingWorkflow = @IdDripMarketingWorkflow
					,@CreatedBy = @IdAgent
					,@StartDate = @CheckAnniversaryDate
					,@IdListing = ''
					,@IdCampaignType = 50
					,@BCCAddress = NULL
					,@IdAppUserContext = @IdAppUserContext
					,@IdAgent = ''

				DECLARE @IdCalendarEvent INT

				SELECT TOP 1 @IdCalendarEvent = IdCalendarEvent
							,@IdCampaign = IdCampaign
						FROM CalendarEvent a
						INNER JOIN DripMarketingWorkflowTask b
						ON a.IdDripMarketingWorkflowTask =b.IdDripMarketingWorkflowTask
						INNER JOIN DripMarketingWorkflow c
						ON c.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
						WHERE (
								IdContact = @Idcontact
								)
							AND IdEventStatus = 10
							AND c.IdAccountGroup=680
							AND c.Status = 10
							AND c.Name = 'Happy Anniversary'
						ORDER BY IdCalendarEvent DESC

				IF NOT EXISTS (
						SELECT TOP 1 1
						FROM Log_AnniversaryEventsCityHome
						WHERE ACTIVE = 1
							AND IDCONTACT = @Idcontact
							AND Anniversary = @CheckAnniversaryDate
						)
				BEGIN
					INSERT INTO Log_AnniversaryEventsCityHome (
						IdContact
						,IdCalendarEvent
						,IdCampaign
						,Anniversary
						,Active
						,LastUpdatedOn
						)
					SELECT @Idcontact
						,@IdCalendarEvent
						,@IdCampaign
						,@CheckAnniversaryDate
						,1
						,GETDATE()
				END
			END

			SET @MinId = @MinId + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_AutoCreateAnniversaryEvent_CityHomes]
	TO [crm]