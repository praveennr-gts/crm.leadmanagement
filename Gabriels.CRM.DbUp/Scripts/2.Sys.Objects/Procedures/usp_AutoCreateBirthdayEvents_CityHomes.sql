SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE dbo.usp_AutoCreateBirthdayEvents_CityHomes
AS
BEGIN
	CREATE TABLE #Birthday (
		IdBirthday INT Identity
		,IdContact INT
		,Birthday DATETIME
		,BirthdayMonth NVARCHAR(5)
		,BirthdayDay NVARCHAR(5)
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
		,@Birthday DATETIME
		,@CheckBirthdayDate DATETIME
		,@IdAppusercontext INT
		,@IdCampaign INT

	SELECT @Year = DATEPART(YY, GETDATE())

	INSERT INTO #Birthday (
		IdContact
		,Birthday
		,BirthdayMonth
		,BirthdayDay
		)
	SELECT IdContact
		,Birthday
		,DATEPART(MM, Birthday) AS BirthdayMonth
		,DATEPART(DD, Birthday) AS BirthdayDay
	FROM Log_BirthdayEventsCityHome
	WHERE Active = 1
		AND DATEPART(DD, GETDATE()) = DATEPART(DD, Birthday)
		AND DATEPART(MM, GETDATE()) = DATEPART(MM, Birthday);

	WITH cte_MatchBirthdayDate
	AS (
		SELECT IdContact
			,Birthday
			,CONVERT(DATE, @Year + '-' + BirthdayMonth + '-' + BirthdayDay) AS BirthdayDate
		FROM #Birthday
		)
	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY IdContact
			) RowId
	INTO #InsertBirthday
	FROM cte_MatchBirthdayDate

	IF EXISTS (
			SELECT TOP 1 1
			FROM #InsertBirthday
			)
	BEGIN
		SELECT @MinId = MIN(RowId)
			,@MaxId = MAX(RowId)
		FROM #InsertBirthday

		WHILE @MinId <= @MaxId
		BEGIN
			SELECT @IdContact = IdContact
				,@CheckBirthdayDate = BirthdayDate
			FROM #InsertBirthday
			WHERE RowId = @MinId

			SELECT @IdAccount = IdAccount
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
						AND CONVERT(DATE, StartDate) = @CheckBirthdayDate
						AND Title LIKE '%Happy Birthday Event%'
					)
			BEGIN
				SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
				FROM DripMarketingWorkflow
				WHERE [NAME] = 'Happy Birthday'
					AND IdAccountGroup = 680
					AND [Status] = 10

				EXEC [usp_CRM_CreateCampaign_DripMarketing] @IdContact = @IdContact
					,@IdDripMarketingWorkflow = @IdDripMarketingWorkflow
					,@CreatedBy = @IdAgent
					,@StartDate = @CheckBirthdayDate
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
							AND c.Name = 'Happy Birthday'
						ORDER BY IdCalendarEvent DESC

				IF NOT EXISTS (
						SELECT TOP 1 1
						FROM Log_BirthdayEventsCityHome
						WHERE ACTIVE = 1
							AND IDCONTACT = @Idcontact
							AND Birthday = @CheckBirthdayDate
						)
				BEGIN
					INSERT INTO Log_BirthdayEventsCityHome (
						IdContact
						,IdCalendarEvent
						,IdCampaign
						,Birthday
						,Active
						,LastUpdatedOn
						)
					SELECT @Idcontact
						,@IdCalendarEvent
						,@IdCampaign
						,@CheckBirthdayDate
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
	ON [dbo].[usp_AutoCreateBirthdayEvents_CityHomes]
	TO [crm]