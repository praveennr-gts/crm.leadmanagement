SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Mobile_GetPushNotificationList') IS NOT NULL
	DROP PROCEDURE usp_Mobile_GetPushNotificationList
GO

CREATE PROCEDURE [dbo].[usp_Mobile_GetPushNotificationList]
	@LastNotificationTimeStamp DATETIME = NULL
AS
BEGIN

	-----------------------------------------------------------------------------------
	-- Temporary Variables	
	-----------------------------------------------------------------------------------

	DECLARE @DBLastNotificationTimeStamp DATETIME


	-----------------------------------------------------------------------------------
	-- Determine Latest Notification Time
	-----------------------------------------------------------------------------------

	SET @DBLastNotificationTimeStamp = dbo.udf_CRM_GetEnvironmentVariable('LastNotificationTimeStamp')
	
	SET @LastNotificationTimeStamp = ISNULL(@LastNotificationTimeStamp,@DBLastNotificationTimeStamp)


	-----------------------------------------------------------------------------------
	-- Get Latest Unprocessed Mobile Notifications
	-----------------------------------------------------------------------------------

	SELECT
		IdMobileNotification	= a.IdMobileNotification,
		IdLead					= a.IdLead,
		IdAccountGroup			= c.IdAccountGroup,
		IdAccount				= c.IdAccount,
		Name					= ISNULL(c.Firstname,'')+' '+ISNULL(c.LastName,''),
		IdUser					= a.IdUser,
		[Platform]				= d.[Platform],
		IdRegistration			= d.IdRegistration,
		DateCreated				= a.DateCreated
	INTO #MobileNotificationList
	FROM dbo.Queue_MobileNotification a
		INNER JOIN dbo.Lead b
			ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact c
			ON b.IdContact = c.IdContact
		INNER JOIN dbo.Mobile_PushNotificationRegistration d
			ON c.IdAccountGroup = d.IdAccountGroup
				AND c.IdAccount = d.IdAccount
				AND a.IdUser = d.IdUser
	WHERE a.ProcessStatus = 0
		AND a.DateCreated > @LastNotificationTimeStamp


	-----------------------------------------------------------------------------------
	-- Return Mobile Notifications
	-----------------------------------------------------------------------------------
	
	;WITH #LatestMobileNotifications AS
	(
		SELECT
			IdLead,
			IdRegistration,
			DateCreated			= MAX(DateCreated)
		FROM #MobileNotificationList
		GROUP BY IdLead, IdRegistration
	)
	SELECT
		IdLead,
		IdAccountGroup,
		IdAccount,
		Name,
		IdUser,
		[Platform],
		IdRegistration,
		DateCreated
	FROM #MobileNotificationList x
	WHERE EXISTS (SELECT *
				  FROM #LatestMobileNotifications
				  WHERE IdLead = x.IdLead AND IdRegistration = x.IdRegistration AND DateCreated = x.DateCreated)
	ORDER BY DateCreated


	-----------------------------------------------------------------------------------
	-- Flag Processed Mobile Notifications
	-----------------------------------------------------------------------------------
	
	UPDATE x
	SET ProcessStatus = 1
	FROM dbo.Queue_MobileNotification x
	WHERE EXISTS (SELECT *
				  FROM #MobileNotificationList
				  WHERE IdMobileNotification = x.IdMobileNotification)
	

	-----------------------------------------------------------------------------------
	-- Update Latest Mobile Notification Time
	-----------------------------------------------------------------------------------

	IF (@DBLastNotificationTimeStamp IS NULL)
		BEGIN
			INSERT INTO Configuration_EnvironmentVariable
			(
				VariableName, VariableValue
			)
			VALUES
			(
				'LastNotificationTimeStamp', GETDATE()
			)
		END

	ELSE
		BEGIN
			UPDATE Configuration_EnvironmentVariable
			SET VariableValue = GETDATE()
			WHERE VariableName = 'LastNotificationTimeStamp'
		END

END


	GO

GRANT EXEC
	ON [dbo].usp_Mobile_GetPushNotificationList
	TO [crm]

