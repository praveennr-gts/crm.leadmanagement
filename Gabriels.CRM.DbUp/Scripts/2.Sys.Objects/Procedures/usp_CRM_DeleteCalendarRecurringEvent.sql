SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteCalendarRecurringEvent') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteCalendarRecurringEvent
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteCalendarRecurringEvent] 
	@IdRecurringEvent INT
	,@ForceUpdate CHAR(1) = 'N'
	,@RecurringEventStatus VARCHAR(200)='DELETED'
	,@IdAppUser INT= NULL
	,@IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(200)
AS
BEGIN

	---------------------------------------------------------------------------------------
	-- Temporary Variables
	---------------------------------------------------------------------------------------

	DECLARE @UpdateAnyPublicEvent CHAR(1) = 'N',
			@RecordType INT

	---------------------------------------------------------------------------------------
	-- Get Credentials
	---------------------------------------------------------------------------------------
	
	SELECT
		@IdAgent		= CASE RecordType 
							WHEN 2 
								THEN @IdAgent 
								ELSE '' 
							END
		,@RecordType	= RecordType
	FROM dbo.AppUser
	WHERE IdAccountGroup =  @IdAccountGroup 
		AND IdAccount = @IdAccount
		AND IdAppUser = @IdAppUser

	---------------------------------------------------------------------------------------
	-- Check Enable Updates On Any Public Event
	---------------------------------------------------------------------------------------

	--Enable for Alta Realty Broker-Level Users
	IF @RecordType > 2
			AND EXISTS (SELECT *
						FROM dbo.Cache_ParentAccounts
						WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount AND IdWebsite = 503)
	BEGIN
		SET @UpdateAnyPublicEvent = 'Y'
	END

	---------------------------------------------------------------------------------------
	-- Delete Calendar Event
	---------------------------------------------------------------------------------------

	UPDATE dbo.CalendarEvent WITH(ROWLOCK)
	SET IdEventStatus = -10,
		RecurringEventStatus=@RecurringEventStatus
	WHERE IdRecurringEvent = @IdRecurringEvent
		AND IdEventStatus = 10
		AND (
		--(IdAccountGroup = @IdAccountGroup
		--		AND IdAccount = @IdAccount
		--		AND (ISNULL(IdAgent,'') = @IdAgent
			(ISNULL(IdAppuser,'') = @IdAppuser
						OR (@UpdateAnyPublicEvent = 'Y' AND IsPrivate = 'N'))
			OR @ForceUpdate = 'Y')

	------------------------------------------------------------------------------------------------------
	-- To Update Active='N' in CalendarRecurringEvent table, the Active column is not used
	-- for any logic. It's just a reference column to find out the active or non active recurring events.
	------------------------------------------------------------------------------------------------------
	UPDATE dbo.CalendarRecurringEvent WITH(ROWLOCK)
	SET RecurringEventStatus=@RecurringEventStatus,
		Active='N'
	WHERE IdRecurringEvent = @IdRecurringEvent
		AND ((IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND (ISNULL(IdAgent,'') = @IdAgent
						OR (@UpdateAnyPublicEvent = 'Y' AND IsPrivate = 'N')))
			OR @ForceUpdate = 'Y')
	----------------------------------------------------------------------------------------
	-- To Update Active='N' in CalendarRecurringEvent table for completed recurring events.
	----------------------------------------------------------------------------------------
	UPDATE dbo.CalendarRecurringEvent WITH(ROWLOCK)
	SET Active='N'
	WHERE  cast(getdate() as date)>cast(enddate as date)
	AND Active='Y'

END	

GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteCalendarRecurringEvent
	TO [crm]