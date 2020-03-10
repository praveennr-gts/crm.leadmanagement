SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCalendarRecurringEvent') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCalendarRecurringEvent
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCalendarRecurringEvent]
	@IdAccountGroup INT,
	@IdAgent NVARCHAR(50) = NULL,
	@IdAccount INT	
AS
BEGIN
--08/27/15: Adjust dates with UTC offset for display
	
	
	-------------------------------------------------------------------------------------------------------------------
	-- Check Enable Updates On Any Public Event
	-------------------------------------------------------------------------------------------------------------------

	DECLARE @UpdateAnyPublicEvent CHAR(1) = 'N'
	
	
	--Enable for Alta Realty Broker-Level Users
	IF ISNULL(@IdAgent,'') = ''
			AND EXISTS (SELECT *
						FROM dbo.Cache_ParentAccounts
						WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount AND IdWebsite = 503)
		BEGIN
			SET @UpdateAnyPublicEvent = 'Y'
		END
	
	
	-------------------------------------------------------------------------------------------------------------------
	-- Agent User
	-------------------------------------------------------------------------------------------------------------------
	IF ISNULL(@IdAgent,'') <> ''
			BEGIN
				SELECT 
					IdAgent				= a.IdAgent,
					IdRecurringEvent	= a.IdRecurringEvent,
					IdEventType			= a.IdEventType,
					Title				= a.Title,
					[Description]		= a.[Description],
					IsPrivate			= a.IsPrivate,
					IsAllDay			= a.IsAllDay,
					IsRepeating			= a.IsRepeating,
					RepeatType          = a.RepeatType,
					RepeatDays			= a.RepeatDays,
					StartDate			= a.StartDate,
					EndDate				= a.EndDate,
					StartTime			= RIGHT(CONVERT(CHAR(20), a.StartTime, 22), 11),
					EndTime				= RIGHT(CONVERT(CHAR(20), a.EndTime, 22), 11),
					IdLead				= a.IdLead,
					LeadName			= ISNULL(c.FirstName,'')+' '+ISNULL(c.LastName,''),
					--IdContact			= a.IdContact,
					--ContactName		= ISNULL(d.FirstName,'')+' '+ISNULL(d.LastName,''),
					DateCreated			= a.DateCreated, 
					AllowUpdate			= CASE WHEN @UpdateAnyPublicEvent = 'Y' AND a.IsPrivate = 'N' THEN 'Y'
											   WHEN ISNULL(a.IdAgent,'') = '' THEN 'N'
											   ELSE 'Y' END
				FROM dbo.CalendarRecurringEvent a
					LEFT JOIN dbo.Lead b
						ON a.IdLead = b.IdLead
					LEFT JOIN dbo.Contact c
						ON b.IdContact = c.IdContact
					--LEFT JOIN dbo.Contact d
					--	ON a.IdContact = d.IdContact
				WHERE (a.IdAgent = @IdAgent
							OR (ISNULL(a.IdAgent, '') = '' AND (a.IsPrivate = 'N' OR c.IdAgent = @IdAgent)))	-- Broker's public Events
					AND a.IdAccount = @IdAccount 
					AND a.IdAccountGroup = @IdAccountGroup
					AND a.EndDate>GETDATE()
			END
			
			
		-------------------------------------------------------------------------------------------------------------------
		-- Broker User
		-------------------------------------------------------------------------------------------------------------------
		
			ELSE
				BEGIN
					SELECT 
						IdAgent				= a.IdAgent,
						IdRecurringEvent	= a.IdRecurringEvent,
						IdEventType			= a.IdEventType,
						Title				= a.Title,
						[Description]		= a.[Description],
						IsPrivate			= a.IsPrivate,
						IsAllDay			= a.IsAllDay,
						IsRepeating			= a.IsRepeating,
						RepeatType          = a.RepeatType,
						RepeatDays			= a.RepeatDays,
						StartDate			= a.StartDate,
						EndDate				= a.EndDate,
						StartTime			= RIGHT(CONVERT(CHAR(20), a.StartTime, 22), 11),
						EndTime				= RIGHT(CONVERT(CHAR(20), a.EndTime, 22), 11),
						IdLead				= a.IdLead,
						LeadName			= ISNULL(c.FirstName,'')+' '+ISNULL(c.LastName,''),
						--IdContact			= a.IdContact,
						--ContactName		= ISNULL(d.FirstName,'')+' '+ISNULL(d.LastName,''),
						DateCreated			= a.DateCreated,
						AllowUpdate			= CASE WHEN @UpdateAnyPublicEvent = 'Y' AND a.IsPrivate = 'N' THEN 'Y'
												   WHEN ISNULL(a.IdAgent,'') = '' THEN 'Y'
												   ELSE 'N' END
					FROM dbo.CalendarRecurringEvent a
						LEFT JOIN dbo.Lead b
							ON a.IdLead = b.IdLead
						LEFT JOIN dbo.Contact c
							ON b.IdContact = c.IdContact
						--LEFT JOIN dbo.Contact d
						--	ON a.IdContact = d.IdContact
					WHERE a.IdAccount = @IdAccount
						AND a.IdAccountGroup = @IdAccountGroup
						AND (a.IsPrivate = 'N' OR ISNULL(a.IdAgent, '') = '')
						AND a.EndDate>GETDATE()
				END
		END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCalendarRecurringEvent
	TO [crm]

