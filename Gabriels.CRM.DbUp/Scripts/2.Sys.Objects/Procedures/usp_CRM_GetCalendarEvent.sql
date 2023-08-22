SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetCalendarEvent] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent NVARCHAR(50) = NULL
	,@IdListing NVARCHAR(100) = NULL
	,@IdAppUserContext INT = NULL
	,@SyncProviderType INT = NULL
	,@LastSyncTimeStamp DATETIME = NULL
	,@IdAgents NVarCharTVP READONLY
	,@SelectedDate DATETIME = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@PrimaryAccount INT
		,@ListingCalendarEventsSharing BIT = 0
		,@IdAppuser INT
		,@IdTeam NVARCHAR(400) = NULL
		,@IdWebsite INT

	SET @IdAppuser = (
			SELECT IdAppuser
			FROM AppUser_Contexts
			WHERE IdAppUserContext = @IdAppUserContext
			)

	DECLARE @IdAppUsers_Table TABLE (IdAppUser INT PRIMARY KEY)
	DECLARE @CalendarEvents_FilteredTable TABLE (IdCalendarEvent INT)

	IF @IdAppUserContext IS NOT NULL
	BEGIN
		-- User's own event
		INSERT INTO @IdAppUsers_Table (IdAppUser)
		VALUES (@IdAppuser)

		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@IdAgent = CASE 
				WHEN RecordType = 2
					THEN IdAgent
				ELSE ''
				END
			,@AccountHierarchy = AccountHierarchy
			,@PrimaryAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
		WHERE IdAppuserContext = @IdAppUserContext
	END
	
	SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	-- If a listing has co-agents, consider the events assoicated with that listing to show under co-agent login as well
	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Feature a
			LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(a.Configuration, 'enableListingCalendarEventsSharing') = 'true'
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR (
						a.IdAccount = 0
						AND b.IdWebsite IS NULL
						)
			)
			)
		AND EXISTS (
			SELECT TOP 1 1
			FROM @IdAgents
			)
	BEGIN
		SET @ListingCalendarEventsSharing = 1

		INSERT INTO @IdAppUsers_Table (IdAppUser)
		SELECT IdAppuser
		FROM AppUser_Contexts
		WHERE IdAgent IN (
				SELECT ISNULL(CASE 
							WHEN (VALUE LIKE '%-a-%')
								THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
							ELSE VALUE
							END, '')
				FROM @IdAgents
				)
			AND IsDefault = 1
			AND IdAppUser NOT IN (
				SELECT IdAppUser
				FROM @IdAppUsers_Table
				)
	END

	-- Company public event
	INSERT INTO @CalendarEvents_FilteredTable (IdCalendarEvent)
	SELECT a.IdCalendarEvent
	FROM dbo.AppUser_Contexts ap WITH (NOLOCK)
	INNER JOIN CalendarEvent a ON a.IdAppUser = ap.IdAppUser
	INNER JOIN AppUser_Context_Roles cr ON ap.IdAppUserContext = cr.IdAppUserContext
	INNER JOIN Roles r ON cr.IdRole = r.IdRole
	INNER JOIN RolePermissions rp ON r.IdRole = rp.IdRole
	INNER JOIN Permissions p ON rp.IdPermission = p.IdPermission
		AND p.[Key] = 'view-calendar-public-events'
	LEFT JOIN (
		SELECT Le.IdLead
		FROM Contact Con
		INNER JOIN Lead Le ON Con.IdContact = Le.IdContact
		WHERE Con.IdAccountGroup = @IdAccountGroup
			AND Con.IdAccount = @PrimaryAccount
			AND Con.IdAgent = @IdAgent
			AND Con.Active = 1
		) c ON a.IdLead = c.IdLead
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
			OR IdAccount = 0
			OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
			)
		AND a.IsPrivate = 'N'
		AND ap.RecordType > 2
		AND (
			a.IdLead IS NULL
			OR c.IdLead IS NOT NULL
			)

	--- TeamLeader Public Events
	SELECT @IdTeam = T.IdTeam
	FROM AppUser_Contexts AC
	INNER JOIN Team T ON AC.IdAccountGroup = T.IdAccountGroup
	INNER JOIN TeamAgentAssociation TA ON T.IdTeam = TA.IdTeam
		AND AC.IdAgent = TA.IdAgent
	WHERE AC.IdAppUserContext = @IdAppUserContext
		AND AC.IdAccountGroup = @IdAccountGroup
		AND T.Active = 'Y'

	IF ISNULL(@IdTeam, '') <> ''
	BEGIN
		INSERT INTO @CalendarEvents_FilteredTable (IdCalendarEvent)
		SELECT C.IdCalendarEvent
		FROM dbo.AppUser_Contexts AC WITH (NOLOCK)
		INNER JOIN CalendarEvent C ON AC.IdAppUser = C.IdAppUser
		INNER JOIN TeamAgentAssociation TA ON AC.IdAgent = TA.IdAgent
		WHERE TA.IdTeam = @IdTeam
			AND TA.IsTeamLeader = 'Y'
			AND C.IsPrivate = 'N'
	END

	-- GGSIR public event access to Decker and Dreyfus
	IF @IdAccountGroup = 10
	BEGIN
		INSERT INTO @CalendarEvents_FilteredTable (IdCalendarEvent)
		SELECT a.IdCalendarEvent
		FROM dbo.AppUser_Contexts ap WITH (NOLOCK)
		INNER JOIN CalendarEvent a ON a.IdAppUser = ap.IdAppUser
		INNER JOIN AppUser_Context_Roles cr ON ap.IdAppUserContext = cr.IdAppUserContext
		INNER JOIN Roles r ON cr.IdRole = r.IdRole
		INNER JOIN RolePermissions rp ON r.IdRole = rp.IdRole
		INNER JOIN Permissions p ON rp.IdPermission = p.IdPermission
			AND p.[Key] = 'view-calendar-public-events'
		LEFT JOIN @CalendarEvents_FilteredTable cft ON a.IdCalendarEvent = cft.IdCalendarEvent
		WHERE IdAccountGroup = 10
			AND (
				ap.IdAccount = CASE 
					WHEN (
							@IdAccount IN (
								98
								,517
								,632
								,702
								,907
								,2152
								,2196
								,3266
								,3313
								,3501
								,3927
								,4019
								,4208
								,4381
								,4887
								,83362
								,83363
								)
							)
						THEN 517
					WHEN (
							@IdAccount IN (
								2795
								,3001
								,3002
								,3003
								,3006
								,4201
								,4297
								,83462
								,83464
								,83623
								)
							)
						THEN 3001
					WHEN (
							@IdAccount IN (
								94
								,130
								,518
								,621
								,689
								,698
								,932
								,2000
								,2984
								,3052
								,3151
								,3351
								,5012
								,82509
								,83476
								,83478
								,83480
								,83482
								,83484
								,83486
								,83488
								)
							)
						THEN 689
					END
				OR IdAccount = @IdAccount
				)
			AND a.IsPrivate = 'N'
			AND cft.IdCalendarEvent IS NULL;
	END

	-- INDBWR-208: Beth Wolff Realtors - Enable Agent added event(s) to be visible under Admin account
	IF @IdAccountGroup = 598
		AND ISNULL(@IdAgent, '') = ''
	BEGIN
		INSERT INTO @CalendarEvents_FilteredTable (IdCalendarEvent)
		SELECT c.IdCalendarEvent
		FROM CalendarEvent c
		LEFT JOIN @CalendarEvents_FilteredTable cft ON c.IdCalendarEvent = cft.IdCalendarEvent
		WHERE AccountHierarchy = @AccountHierarchy
			AND cft.IdCalendarEvent IS NULL
			AND c.Title NOT LIKE '%Follow Up%'
	END

	-- CHC-127: Events added by admin on the agents lead should show up on the agent login.
	INSERT INTO @CalendarEvents_FilteredTable (IdCalendarEvent)
	SELECT a.IdCalendarEvent
	FROM CalendarEvent a
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
		AND c.IdAgent = ISNULL(CAST(@IdAgent AS VARCHAR(50)), c.IdAgent)
		AND C.IdAccountGroup = @IdAccountGroup
	LEFT JOIN @CalendarEvents_FilteredTable cft ON a.IdCalendarEvent = cft.IdCalendarEvent
	WHERE a.AccountHierarchy LIKE @AccountHierarchy + '%'
		AND cft.IdCalendarEvent IS NULL;

	-- Final Result
	SELECT IdAgent = @IdAgent
		,IdCalendarEvent = a.IdCalendarEvent
		,IdEventType = a.IdEventType
		,IdEventStatus = a.IdEventStatus
		,Title = a.Title
		,[Description] = ISNULL(a.[Description], '')
		,IsPrivate = a.IsPrivate
		,IsAllDay = a.IsAllDay
		,StartDate = a.StartDate
		,EndDate = a.EndDate
		,IdLead = ISNULL(a.IdLead, 0)
		,LeadName = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
		,DateCreated = dbo.udf_CRM_GetUTCAdjustedDateTime(@IdAccountGroup, @IdAccount, a.DateCreated, NULL)
		,AllowUpdate = CASE 
			WHEN a.IdAppUser = @IdAppUser
				OR (
					@ListingCalendarEventsSharing = 1
					AND a.IdAppUser IN (
						SELECT IdAppUser
						FROM @IdAppUsers_Table
						)
					)
				THEN 'Y'
			ELSE 'N'
			END
		,IdRecurringEvent = a.IdRecurringEvent
		,IdListing = a.IdListing
		,ListingTitle = f.Title
		,ExternalSyncId = CASE 
			WHEN ISNULL(@SyncProviderType, '') <> ''
				THEN ISNULL(ces.ExternalSyncId, '')
			ELSE NULL
			END
		,DateModified = ISNULL(a.DateModified, '')
		,IdContact = ISNULL(C.IdContact, 0)
		,IdAppUser = a.IdAppUser
		,CreatedBy = AU.FirstName + ' ' + AU.LastName
	INTO #FinalData
	FROM dbo.CalendarEvent a WITH (NOLOCK)
	LEFT JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	LEFT JOIN dbo.Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
	LEFT JOIN dbo.AppUser AU WITH (NOLOCK) ON a.IdAppUser = AU.IdAppUser
	LEFT JOIN dbo.RecordLookup f WITH (NOLOCK) ON a.IdListing = f.IdRecord
	LEFT JOIN Calendar_ExternalSync ces WITH (NOLOCK) ON a.IdCalendarEvent = ces.IdCalendar
		AND ces.SyncProviderType = @SyncProviderType
	WHERE (
			a.IdAppUser IN (
				SELECT IdAppUser
				FROM @IdAppUsers_Table
				)
			OR a.IdCalendarEvent IN (
				SELECT IdCalendarEvent
				FROM @CalendarEvents_FilteredTable
				)
			)
		AND (
			ISNULL(@LastSyncTimeStamp, '') = ''
			OR a.DateCreated > @LastSyncTimeStamp
			OR a.DateModified > @LastSyncTimeStamp
			)
		AND ISNULL(a.IdListing, '') = COALESCE(@IdListing, a.IdListing, '')
		AND (
			ISNULL(@SelectedDate, '') = ''
			OR (
				ISNULL(@SelectedDate, '') <> ''
				AND CONVERT(DATE, @SelectedDate) = CONVERT(DATE, a.StartDate)
				)
			)

	SELECT *
	FROM #FinalData
	ORDER BY CASE 
			WHEN @OrderAscending = 1
				THEN CASE 
						WHEN @OrderBy = 'Title'
							THEN Title
						WHEN @OrderBy = 'LeadName'
							THEN LeadName
						ELSE CONVERT(CHAR(20), StartDate, 120)
						END
			END ASC
		,CASE 
			WHEN @OrderAscending = 0
				THEN CASE 
						WHEN @OrderBy = 'Title'
							THEN Title
						WHEN @OrderBy = 'LeadName'
							THEN LeadName
						ELSE CONVERT(CHAR(20), StartDate, 120)
						END
			END DESC
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetCalendarEvent
	TO [crm]
	
