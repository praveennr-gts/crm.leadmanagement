SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_DeleteCalendarRecurringEvent] @IdRecurringEvent INT
	,@ForceUpdate CHAR(1) = 'N'
	,@RecurringEventStatus VARCHAR(200) = 'DELETED'
	,@IdAppUserContext INT = NULL
AS
BEGIN

	---------------------------------------------------------------------------------------
	-- Temporary Variables
	---------------------------------------------------------------------------------------
	DECLARE @UpdateAnyPublicEvent CHAR(1) = 'N'
		,@RecordType INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(200)
		,@IdAppUser INT

	BEGIN TRANSACTION

	BEGIN TRY

	---------------------------------------------------------------------------------------
	-- Get Credentials
	---------------------------------------------------------------------------------------
	SELECT @IdAgent = CASE RecordType
			WHEN 2
				THEN IdAgent
			ELSE ''
			END
		,@RecordType = RecordType
		,@IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAppUser = IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	---------------------------------------------------------------------------------------
	-- Delete Calendar Event
	---------------------------------------------------------------------------------------
	UPDATE dbo.CalendarEvent
	WITH (ROWLOCK)

	SET IdEventStatus = - 10
		,RecurringEventStatus = @RecurringEventStatus
	WHERE IdRecurringEvent = @IdRecurringEvent
		AND IdEventStatus = 10
		AND (
			--(IdAccountGroup = @IdAccountGroup
			--		AND IdAccount = @IdAccount
			--		AND (ISNULL(IdAgent,'') = @IdAgent
			(
				ISNULL(IdAppuser, '') = @IdAppuser
				OR (IsPrivate = 'N')
				)
			OR @ForceUpdate = 'Y'
			)
	
	IF(@RecurringEventStatus = 'DELETED')
	BEGIN
	------------------------------------------------------------------------------------------------------
	-- To Update Active='N' in CalendarRecurringEvent table, the Active column is not used
	-- for any logic. It's just a reference column to find out the active or non active recurring events.
	------------------------------------------------------------------------------------------------------
	UPDATE dbo.CalendarRecurringEvent
	WITH (ROWLOCK)

	SET RecurringEventStatus = @RecurringEventStatus
		,Active = 'N'
	WHERE IdRecurringEvent = @IdRecurringEvent
		AND (
			(
				IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND (
					ISNULL(IdAgent, '') = @IdAgent
					OR (IsPrivate = 'N')
					)
				)
			OR @ForceUpdate = 'Y'
			)

	----------------------------------------------------------------------------------------
	-- To Update Active='N' in CalendarRecurringEvent table for completed recurring events.
	----------------------------------------------------------------------------------------
	UPDATE dbo.CalendarRecurringEvent
	WITH (ROWLOCK)

	SET Active = 'N'
	WHERE cast(getdate() AS DATE) > cast(enddate AS DATE)
		AND Active = 'Y'
	END
	
	COMMIT TRANSACTION
	END TRY
	
	BEGIN CATCH
	ROLLBACK TRANSACTION
	SELECT
    ERROR_MESSAGE() AS ErrorMessage;
	END CATCH;

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteCalendarRecurringEvent
	TO [crm]