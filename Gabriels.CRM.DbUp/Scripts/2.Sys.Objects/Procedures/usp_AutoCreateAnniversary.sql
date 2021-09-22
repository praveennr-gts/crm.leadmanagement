SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE dbo.usp_AutoCreateAnniversary
AS
BEGIN
	CREATE TABLE #Anniversary (
		IdAnniversary INT Identity
		,IdContact INT
		,IdLead INT
		,Anniversary DATETIME
		,AnniversaryMonth NVARCHAR(5)
		,AnniversaryDay NVARCHAR(5)
		)

	DECLARE @Year NVARCHAR(5)
		,@MinId INT
		,@MaxId INT
		,@IdLead INT
		,@IdContact INT
		,@FirstName NVARCHAR(50)
		,@LastName NVARCHAR(50)
		,@EventName NVARCHAR(100)
		,@IdDripMarketingWorkflow INT
		,@IdAccount INT
		,@IdAccountGroup INT = 618
		,@IdAgent VARCHAR(50)
		,@StartDate DATETIME
		,@EndDate DATETIME
		,@Anniversary DATETIME
		,@IdAppusercontext INT

	SELECT @Year = DATEPART(YY, GETDATE())

	INSERT INTO #Anniversary (
		IdContact
		,IdLead
		,Anniversary
		,AnniversaryMonth
		,AnniversaryDay
		)
	SELECT C.IdContact
		,L.IdLead
		,Anniversary
		,DATEPART(MM, Anniversary) AS AnniversaryMonth
		,DATEPART(DD, Anniversary) AS AnniversaryDay
	FROM Contact C
	INNER JOIN Lead L ON L.IdContact = C.Idcontact
	WHERE IdAccountGroup = 618
		AND ISNULL(Anniversary, '') <> ''
		AND Anniversary >= '1900-01-01'
		AND C.Active = 1

	SELECT C.IdContact
		,L.IdLead
		,Anniversary
		,ROW_NUMBER() OVER (
			ORDER BY C.idcontact
			) RowId
	INTO #DeleteAnniversary
	FROM Contact C
	INNER JOIN Lead L ON L.IdContact = C.Idcontact
	WHERE IdAccountGroup = 618
		AND ISNULL(Anniversary, '') <> ''
		AND (
			Anniversary = '1753-01-01 00:00:00.000'
			OR C.Active = 0
			);

	WITH cte_MatchAnnDate
	AS (
		SELECT IdContact
			,IdLead
			,Anniversary
			,CONVERT(DATE, @Year + '-' + AnniversaryMonth + '-' + AnniversaryDay) AS AnnDateFormate
			,CONVERT(DATE, DATEADD(dd, 7, GETDATE())) CheckAnnDate
		FROM #Anniversary
		)
	SELECT *
		,ROW_NUMBER() OVER (
			ORDER BY IdContact
			) RowId
	INTO #InsertAnniversary
	FROM cte_MatchAnnDate
	WHERE AnnDateFormate = CheckAnnDate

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
				,@IdLead = IdLead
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
				AND IdAccountGroup = 618
				AND Active = 1

			SELECT TOP 1 @IdAppUserContext = IdAppUserContext
			FROM Appuser_contexts
			WHERE IdAgent = @IdAgent
				AND IdAccountGroup = 618

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM CalendarEvent
					WHERE (
							IdContact = @Idcontact
							OR Idlead = @Idlead
							)
						AND IdEventStatus = 10
						AND CONVERT(DATE, StartDate) = @Anniversary
						AND Title LIKE '%Anniversary%'
					)
			BEGIN
				SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
				FROM DripMarketingWorkflow
				WHERE NAME = 'Happy Anniversary'
					AND IdAccountGroup = 618
					AND [Status] = 10

				EXEC [usp_CRM_CreateCampaign_DripMarketing] @IdContact = @IdContact
					,@IdDripMarketingWorkflow = @IdDripMarketingWorkflow
					,@CreatedBy = @IdAgent
					,@StartDate = @Anniversary
					,@IdListing = ''
					,@IdCampaignType = 50
					,@BCCAddress = NULL
					,@IdAppUserContext = @IdAppUserContext
					,@IdAgent = ''
			END

			SET @MinId = @MinId + 1
		END
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM #DeleteAnniversary
			)
	BEGIN
		SELECT @MinId = MIN(RowId)
			,@MaxId = MAX(RowId)
		FROM #DeleteAnniversary

		WHILE @MinId <= @MaxId
		BEGIN
			SELECT @IdContact = IdContact
				,@IdLead = IdLead
			FROM #DeleteAnniversary
			WHERE RowId = @MinId

			SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
			FROM DripMarketingWorkflow
			WHERE NAME = 'Happy Anniversary'
				AND IdAccountGroup = 618
				AND [Status] = 10

			UPDATE Campaign
			SET Active = 'N'
			WHERE IdAccountGroup = 618
				AND Idlead = @IdLead
				AND Active = 'Y'
				AND IDCampaign IN (
					SELECT IDCampaign
					FROM CalendarEvent
					WHERE IDLEAD = @Idlead
						AND IdEventStatus = 10
						AND IdDripMarketingWorkflowTask IN (
							(
								SELECT IdDripMarketingWorkflowTask
								FROM DripMarketingWorkflowTask
								WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
								)
							)
					)

			UPDATE CalendarEvent
			SET IdEventStatus = - 10
			WHERE (
					Idlead = @Idlead
					OR IdContact = @IdContact
					)
				AND IdDripMarketingWorkflowTask IN (
					SELECT IdDripMarketingWorkflowTask
					FROM DripMarketingWorkflowTask
					WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
					)

			UPDATE Queue_DripEmail
			SET ProcessStatus = - 1
			WHERE IdContacts = CAST(@IdContact AS VARCHAR)
				AND IdDripMarketingWorkflowTask IN (
					SELECT IdDripMarketingWorkflowTask
					FROM DripMarketingWorkflowTask
					WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
					)

			SET @MinId = @MinId + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_AutoCreateAnniversary]
	TO [crm]