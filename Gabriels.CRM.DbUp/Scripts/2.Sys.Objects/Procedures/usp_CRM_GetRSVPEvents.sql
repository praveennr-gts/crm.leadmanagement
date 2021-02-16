SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetRSVPEvents] @IdAgent VARCHAR(50) = NULL
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAppUser INT
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @AccountHierarchy = AccountHierarchy
		,@IdAppUser = IdAppUser
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF @IdAgent IS NULL
		SELECT a.IdRSVPEvent
			,Name
			,Description
			,StartDate
			,EndDate
			,IsAllDay
			,ParticipantLimit
			,ISNULL(b.CNT, 0) AS ConfirmedParticipantCount
			,DateCreated
			,IsConfirmed = ''
		FROM dbo.RSVPEvent a
		LEFT JOIN (
			SELECT IdRSVPEvent
				,COUNT(*) AS CNT
			FROM dbo.CalendarEvent ca
			LEFT JOIN dbo.vw_AppUser_AppUserContexts au ON ca.IdAppUser = au.IdAppUser
				AND au.DefaultContext = 1
			WHERE au.IdAccountGroup = @IdAccountGroup
				AND IdEventStatus >= 0
			GROUP BY IdRSVPEvent
			) b ON a.IdRSVPEvent = b.IdRSVPEvent
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccount
				OR @IdAccount = 0
				OR AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND Active = 'Y'
	ELSE
		SELECT a.IdRSVPEvent
			,a.Name
			,a.Description
			,a.StartDate
			,a.EndDate
			,a.IsAllDay
			,ParticipantLimit
			,ISNULL(b.CNT, 0) AS ConfirmedParticipantCount
			,a.DateCreated
			,IsConfirmed = CASE 
				WHEN c.IdCalendarEvent IS NULL
					THEN 'N'
				ELSE 'Y'
				END
		FROM dbo.RSVPEvent a
		LEFT JOIN (
			SELECT IdRSVPEvent
				,COUNT(*) AS CNT
			FROM dbo.CalendarEvent ca
			LEFT JOIN dbo.vw_AppUser_AppUserContexts au ON ca.IdAppUser = au.IdAppUser
				AND DefaultContext = 1
			WHERE au.IdAccountGroup = @IdAccountGroup
				AND IdEventStatus >= 0
			GROUP BY IdRSVPEvent
			) b ON a.IdRSVPEvent = b.IdRSVPEvent
		LEFT JOIN dbo.CalendarEvent c ON a.IdRSVPEvent = c.IdRSVPEvent
			AND c.IdAppUser = @IdAppUser
			AND c.IdEventStatus >= 0
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccount
				OR @IdAccount = 0
				OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRSVPEvents
	TO [crm]