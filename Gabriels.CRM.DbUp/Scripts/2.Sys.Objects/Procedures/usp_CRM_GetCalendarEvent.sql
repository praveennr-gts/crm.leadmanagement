SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCalendarEvent') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCalendarEvent
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCalendarEvent] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent NVARCHAR(50) = NULL
	,@IdListing NVARCHAR(100) = NULL
	,@IdAppUser INT = NULL
	,@SyncProviderType INT = NULL
	,@LastSyncTimeStamp DATETIME = NULL
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@PrimaryAccount INT
		,@ListingCalendarEventsSharing BIT = 0

	IF @IdAppUser IS NOT NULL
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@IdAgent = CASE 
				WHEN RecordType = 2
					THEN IdRecord
				ELSE ''
				END
			,@AccountHierarchy = AccountHierarchy
			,@PrimaryAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		FROM dbo.AppUser WITH (NOLOCK)
		WHERE IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Feature
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(Configuration, 'enableListingCalendarEventsSharing') = 'true'
				AND IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @PrimaryAccount
					OR IdAccount = 0
					)
			)
		AND EXISTS (
			SELECT TOP 1 1
			FROM @IdAgents
			)
	BEGIN
		SET @ListingCalendarEventsSharing = 1
	END

	DECLARE @IdAppUserTable TABLE (IdAppUser INT PRIMARY KEY)

	INSERT INTO @IdAppUserTable
	SELECT IdAppuser
	FROM Appuser
	WHERE Idrecord IN (
			SELECT ISNULL(CASE 
						WHEN (VALUE LIKE '%-a-%')
							THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
						ELSE VALUE
						END, '')
			FROM @IdAgents
			)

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
						FROM @IdAppUserTable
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
	FROM dbo.CalendarEvent a WITH (NOLOCK)
	LEFT JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	LEFT JOIN dbo.Contact c WITH (NOLOCK) ON b.IdContact = c.IdContact
	LEFT JOIN dbo.AppUser AU WITH (NOLOCK) ON a.IdAppUser = AU.IdAppUser
	LEFT JOIN dbo.RecordLookup f WITH (NOLOCK) ON a.IdListing = f.IdRecord
	LEFT JOIN Calendar_ExternalSync ces WITH (NOLOCK) ON a.IdCalendarEvent = ces.IdCalendar
		AND ces.SyncProviderType = @SyncProviderType
	WHERE (
			(
				(
					a.IdAppUser = @IdAppUser -- user's own event
					OR (
						@ListingCalendarEventsSharing = 1
						AND a.IdAppUser IN (
							SELECT IdAppUser
							FROM @IdAppUserTable
							)
						)
					OR (
						a.IdAppUser IN (
							-- Company public event
							SELECT IdAppUser
							FROM dbo.AppUser WITH (NOLOCK)
							WHERE IdAccountGroup = @IdAccountGroup
								AND (
									IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
									OR IdAccount = 0
									OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
									OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
									)
								AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar-public-events') = 1
							)
						AND a.IsPrivate = 'N'
						)
					OR (
						a.IdAppUser IN (
							-- GGSIR public event access to Decker and Dreyfus
							SELECT IdAppUser
							FROM dbo.AppUser WITH (NOLOCK)
							WHERE IdAccountGroup = 10
								AND (
									IdAccount = CASE 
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
								--AND (83246 = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount))
								AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar-public-events') = 1
							)
						AND a.IsPrivate = 'N'
						--AND @IdAccountGroup=10 AND dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount) IN(517,3001,689)
						)
					)
				AND ISNULL(a.IdListing, '') = COALESCE(@IdListing, a.IdListing, '')
				AND (
					ISNULL(@LastSyncTimeStamp, '') = ''
					OR a.DateCreated > @LastSyncTimeStamp
					OR a.DateModified > @LastSyncTimeStamp
					)
				)
			OR (
				a.AccountHierarchy = @AccountHierarchy
				AND ISNULL(@IdAgent, '') = ''
				AND @IdAccountGroup = 598
				)
			OR (
				c.IdAgent = @IdAgent
				AND C.IdAccountGroup = @IdAccountGroup
				)
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCalendarEvent
	TO [crm]