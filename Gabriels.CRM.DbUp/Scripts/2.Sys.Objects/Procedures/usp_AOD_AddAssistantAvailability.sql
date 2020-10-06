SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AOD_AddAssistantAvailability') IS NOT NULL
	DROP PROCEDURE usp_AOD_AddAssistantAvailability
GO

CREATE PROCEDURE [dbo].[usp_AOD_AddAssistantAvailability] -- '9B16B70D-0260-4914-9602-9DCCDBA56083','Y','Daily','2017-07-24 08:02:53.793','2017-08-24 20:02:53.793'
	@IdAppUserContext INT
	,
	--@IsRepeat bit=0,On Irina Request
	@IsRepeating BIT = 0
	,@RepeatType BIT
	,@StartDateTime DATETIME
	,@EndDateTime DATETIME
	,@AvailabilityType BIT = 0
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAppUser INT
		,@IdWebsite INT
		,@IdAvailabilityLog INT
		,@Title VARCHAR(100)
		,@IdAvailabilityMatch INT = 0
		,@TempStartDateTime DATETIME
		,@TempEndDateTime DATETIME
		,@MatchedStartDateTime DATETIME
		,@MatchedEndDateTime DATETIME
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IsRepeat BIT = 0

	SET @IsRepeat = CASE 
			WHEN @IsRepeating = 1
				THEN 1
			ELSE 0
			END

	SELECT @IdAppUser = IdAppUser
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE @IdAccountGroup = IdAccountGroup
		AND IdAccount = @IdAccount

	INSERT INTO AOD_AssistantAvailabilityLog (
		IdAppUser
		,IsRepeat
		,RepeatType
		,StartDateTime
		,EndDateTime
		,DateCreated
		,AvailabilityType
		)
	SELECT IdAppUser = @IdAppuser
		,IsRepeat = @IsRepeat
		,RepeatType = @RepeatType
		,StartDateTime = @StartDateTime
		,EndDateTime = @EndDateTime
		,DateCreated = getdate()
		,AvailabilityType = @AvailabilityType

	SET @IdAvailabilityLog = SCOPE_IDENTITY()

	IF @IsRepeat = 0
	BEGIN
		SET @Title = RIGHT(CONVERT(VARCHAR(30), @StartDateTime), 7) + '-' + RIGHT(CONVERT(VARCHAR(30), @EndDateTime), 7)
		SET @TempStartDateTime = @StartDateTime
		SET @TempEndDateTime = @EndDateTime

		IF CONVERT(DATE, @TempStartDateTime) = CONVERT(DATE, @TempEndDateTime)
		BEGIN
			SELECT @IdAvailabilityMatch = IdAvailability
			FROM dbo.AOD_AssistantAvailability
			WHERE IdAppuser = @IdAppuser
				AND (
					(
						@StartDateTime BETWEEN StartDate
							AND EndDate
						)
					OR (
						@EndDateTime BETWEEN StartDate
							AND EndDate
						)
					)
				AND Active = 1

			IF @IdAvailabilityMatch > 0
			BEGIN
				SELECT @MatchedStartDateTime = StartDate
					,@MatchedEndDateTime = EndDate
				FROM AOD_AssistantAvailability
				WHERE IdAvailability = @IdAvailabilityMatch

				IF @MatchedStartDateTime < @StartDateTime
					SET @TempStartDateTime = @MatchedStartDateTime

				IF @MatchedEndDateTime > @EndDateTime
					SET @TempEndDateTime = @MatchedEndDateTime

				UPDATE AOD_AssistantAvailability
				SET Active = 0
				WHERE IdAvailability = @IdAvailabilityMatch

				SET @Title = RIGHT(CONVERT(VARCHAR(30), @TempStartDateTime), 7) + '-' + RIGHT(CONVERT(VARCHAR(30), @TempEndDateTime), 7)
			END

			INSERT INTO AOD_AssistantAvailability (
				IdAppuser
				,StartDate
				,EndDate
				,Active
				,Title
				,IdAvailabilityLog
				,AvailabilityType
				)
			SELECT IdAppuser = @IdAppuser
				,StartDate = @TempStartDateTime
				,EndDate = @TempEndDateTime
				,Active = 1
				,Title = @Title
				,IdAvailabilityLog = @IdAvailabilityLog
				,AvailabilityType = @AvailabilityType
		END
	END

	IF @IsRepeat = 1
	BEGIN
		--IF @RepeatType='Daily'
		--BEGIN
		SET @TempStartDateTime = @StartDateTime
		SET @TempEndDateTime = CONVERT(VARCHAR(10), @StartDateTime, 126) + ' ' + CONVERT(VARCHAR(12), @EndDateTime, 114)

		WHILE (datediff(dd, @TempStartDateTime, @EndDateTime) >= 0)
		BEGIN
			IF (
					(
						@RepeatType = 0
						AND DATEPART(DW, @TempStartDateTime) NOT IN (
							1
							,7
							)
						)
					OR @RepeatType = 1
					)
				IF CONVERT(DATE, @TempStartDateTime) = CONVERT(DATE, @TempEndDateTime)
				BEGIN
					SET @Title = RIGHT(CONVERT(VARCHAR(30), @TempStartDateTime), 7) + '-' + RIGHT(CONVERT(VARCHAR(30), @TempEndDateTime), 7)
					SET @IdAvailabilityMatch = 0

					SELECT @IdAvailabilityMatch = IdAvailability
					FROM dbo.AOD_AssistantAvailability
					WHERE IdAppuser = @IdAppuser
						AND (
							(
								@TempStartDateTime BETWEEN StartDate
									AND EndDate
								)
							OR (
								@TempEndDateTime BETWEEN StartDate
									AND EndDate
								)
							)
						AND Active = 1

					IF @IdAvailabilityMatch > 0
					BEGIN
						SELECT @MatchedStartDateTime = StartDate
							,@MatchedEndDateTime = EndDate
						FROM AOD_AssistantAvailability
						WHERE IdAvailability = @IdAvailabilityMatch

						IF @MatchedStartDateTime < @TempStartDateTime
							SET @TempStartDateTime = @MatchedStartDateTime

						IF @MatchedEndDateTime > @TempEndDateTime
							SET @TempEndDateTime = @MatchedEndDateTime

						UPDATE AOD_AssistantAvailability
						SET Active = 0
						WHERE IdAvailability = @IdAvailabilityMatch

						SET @Title = RIGHT(CONVERT(VARCHAR(30), @TempStartDateTime), 7) + '-' + RIGHT(CONVERT(VARCHAR(30), @TempEndDateTime), 7)
					END

					INSERT INTO AOD_AssistantAvailability (
						IdAppuser
						,StartDate
						,EndDate
						,Active
						,Title
						,IdAvailabilityLog
						,AvailabilityType
						)
					SELECT IdAppuser = @IdAppuser
						,StartDate = @TempStartDateTime
						,EndDate = @TempEndDateTime
						,Active = 1
						,Title = @Title
						,IdFloorDutyLog = @IdAvailabilityLog
						,AvailabilityType = @AvailabilityType

					PRINT @TempStartDateTime;
					PRINT @TempEndDateTime;
					PRINT @EndDateTime;
				END

			SET @TempStartDateTime = DATEADD(day, 1, @TempStartDateTime)
			SET @TempEndDateTime = DATEADD(day, 1, @TempEndDateTime)
		END
				--END
				--IF @RepeatType='Weekly'
				--BEGIN
				--SET @TempStartDateTime=@StartDateTime
				--SET @TempEndDateTime= CONVERT(VARCHAR(10), @StartDateTime,126)+' '+CONVERT(VARCHAR(12),@EndDateTime,114)
				--WHILE (datediff(dd,@TempStartDateTime,@EndDateTime)>=0 )
				--BEGIN
				--IF CONVERT(DATE,@TempStartDateTime)=CONVERT(DATE,@TempEndDateTime)
				--BEGIN
				--SET @Title=RIGHT(CONVERT(VARCHAR(30),@TempStartDateTime),7)+'-'+RIGHT(CONVERT(VARCHAR(30),@TempEndDateTime),7)
				--SET @IdAvailabilityMatch=0
				--SELECT @IdAvailabilityMatch=IdAvailability FROM dbo.AOD_AssistantAvailability
				--WHERE IdAppuser=@IdAppuser
				--AND ((@TempStartDateTime BETWEEN StartDate AND EndDate) OR (@TempEndDateTime BETWEEN StartDate AND EndDate))
				--AND Active=1
				--IF @IdAvailabilityMatch>0
				--BEGIN
				--SELECT @MatchedStartDateTime=StartDate,
				--		@MatchedEndDateTime=EndDate
				--FROM AOD_AssistantAvailability WHERE IdAvailability=@IdAvailabilityMatch
				--IF @MatchedStartDateTime<@TempStartDateTime
				--SET @TempStartDateTime=@MatchedStartDateTime
				--IF @MatchedEndDateTime>@TempEndDateTime
				--SET @TempEndDateTime=@MatchedEndDateTime
				--UPDATE AOD_AssistantAvailability SET Active=0 WHERE IdAvailability=@IdAvailabilityMatch
				--SET @Title=RIGHT(CONVERT(VARCHAR(30),@TempStartDateTime),7)+'-'+RIGHT(CONVERT(VARCHAR(30),@TempEndDateTime),7)
				--END
				--INSERT INTO AOD_AssistantAvailability
				--	(IdAppuser,StartDate,EndDate,Active,Title,IdAvailabilityLog,AvailabilityType)
				--SELECT 
				--	IdAppuser				=@IdAppuser,
				--	StartDate				=@TempStartDateTime,
				--	EndDate					=@TempEndDateTime,
				--	Active					=1,
				--	Title					=@Title,
				--	IdFloorDutyLog			=@IdAvailabilityLog,
				--	AvailabilityType		=@AvailabilityType
				--	SET @TempStartDateTime=DATEADD(day,7,@TempStartDateTime)
				--	SET @TempEndDateTime=DATEADD(day,7,@TempEndDateTime)
				--	PRINT  @TempStartDateTime;
				--	PRINT @TempEndDateTime;
				--	PRINT @EndDateTime;
				--END
				--END
				--END
				--IF @RepeatType='Monthly'
				--BEGIN
				--SET @TempStartDateTime=@StartDateTime
				--SET @TempEndDateTime= CONVERT(VARCHAR(10), @StartDateTime,126)+' '+CONVERT(VARCHAR(12),@EndDateTime,114)
				--WHILE (datediff(dd,@TempStartDateTime,@EndDateTime)>=0 )
				--BEGIN
				--IF CONVERT(DATE,@TempStartDateTime)=CONVERT(DATE,@TempEndDateTime)
				--BEGIN
				--SET @Title=RIGHT(CONVERT(VARCHAR(30),@TempStartDateTime),7)+'-'+RIGHT(CONVERT(VARCHAR(30),@TempEndDateTime),7)
				--SET @IdAvailabilityMatch=0
				--SELECT @IdAvailabilityMatch=IdAvailability FROM dbo.AOD_AssistantAvailability
				--WHERE IdAppuser=@IdAppuser
				--AND ((@TempStartDateTime BETWEEN StartDate AND EndDate) OR (@TempEndDateTime BETWEEN StartDate AND EndDate))
				--AND Active=1
				--IF @IdAvailabilityMatch>0
				--BEGIN
				--SELECT @MatchedStartDateTime=StartDate,
				--		@MatchedEndDateTime=EndDate
				--FROM AOD_AssistantAvailability WHERE IdAvailability=@IdAvailabilityMatch
				--IF @MatchedStartDateTime<@TempStartDateTime
				--SET @TempStartDateTime=@MatchedStartDateTime
				--IF @MatchedEndDateTime>@TempEndDateTime
				--SET @TempEndDateTime=@MatchedEndDateTime
				--UPDATE AOD_AssistantAvailability SET Active=0 WHERE IdAvailability=@IdAvailabilityMatch
				--SET @Title=RIGHT(CONVERT(VARCHAR(30),@TempStartDateTime),7)+'-'+RIGHT(CONVERT(VARCHAR(30),@TempEndDateTime),7)
				--END
				--INSERT INTO AOD_AssistantAvailability
				--	(IdAppuser,StartDate,EndDate,Active,Title,IdAvailabilityLog,AvailabilityType)
				--SELECT
				--	IdAppuser				=@IdAppuser,
				--	StartDate				=@TempStartDateTime,
				--	EndDate					=@TempEndDateTime,
				--	Active					=1,
				--	Title					=@Title,
				--	IdFloorDutyLog			=@IdAvailabilityLog,
				--	AvailabilityType		=@AvailabilityType
				--	SET @TempStartDateTime=DATEADD(Month,1,@TempStartDateTime)
				--	SET @TempEndDateTime=DATEADD(Month,1,@TempEndDateTime)
				--	PRINT  @TempStartDateTime;
				--	PRINT @TempEndDateTime;
				--	PRINT @EndDateTime;
				--END
				--END
				--END
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_AOD_AddAssistantAvailability]
	TO [crm]