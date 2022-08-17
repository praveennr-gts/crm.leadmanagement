SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_CityHomes_Agent_Fallback_Notification]
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @BCCAddress VARCHAR(4000) = 'crm_db_team@gabriels.net'
		,@IdSMTP INT
		,@IdNotificationType INT

	SELECT @IdSMTP = IdSMTPConfig
	FROM Configuration_CustomSMTP
	WHERE IdAccountGroup = 680

	INSERT INTO Archive_CityHomes_Agent_Fallback_Notification (
		Id
		,IdAppUser
		,IdPaymentType
		,PaymentStatus
		,IdListing
		,DateCreated
		)
	SELECT Id
		,IdAppUser
		,IdPaymentType
		,PaymentStatus
		,IdListing
		,DateCreated
	FROM CityHomes_Agent_Fallback_Notification

	TRUNCATE TABLE CityHomes_Agent_Fallback_Notification

	DROP TABLE

	IF EXISTS #CityHomesAgentFallbackNotification
		SELECT IdAppUser
			,IdPaymentType
			,PaymentStatus
			,IdListing
			,ROW_NUMBER() OVER (
				PARTITION BY IdAppUser
				,IdPaymentType ORDER BY IdPayment DESC
				) AS RowNo
		INTO #CityHomesAgentFallbackNotification
		FROM Payments_Logs WITH (NOLOCK)
		WHERE CONVERT(VARCHAR(10), DateCreated, 101) = CONVERT(VARCHAR(10), GETDATE() - 1, 101)

	INSERT INTO CityHomes_Agent_Fallback_Notification (
		IdAppUser
		,IdPaymentType
		,PaymentStatus
		,IdListing
		,DateCreated
		)
	SELECT IdAppUser
		,IdPaymentType
		,PaymentStatus
		,IdListing
		,GETDATE()
	FROM #CityHomesAgentFallbackNotification
	WHERE RowNo = 1
		AND PaymentStatus = 'unpaid'

	/* 
	Agent WebSite Not Purchased 
	*/
	IF EXISTS (
			SELECT TOP 1 1
			FROM CityHomes_Agent_Fallback_Notification
			WHERE IdPaymentType = 2
			)
	BEGIN
		SELECT @IdNotificationType = IdNotificationType
		FROM NotificationType
		WHERE Description = 'Agent Website Not Purchased'

		INSERT INTO Queue_EmailNotification (
			IdNotificationType
			,ProcessStatus
			,Comments
			,IdAppUser
			,[Subject]
			)
		SELECT DISTINCT IdNotificationType = @IdNotificationType
			,ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,Comments = 'Agent WebSite Not Purchased'
			,IdAppUser = a.IdAppUser
			,[Subject] = 'Still Interested?'
		FROM CityHomes_Agent_Fallback_Notification a
		WHERE a.IdPaymentType = 2
			AND NOT EXISTS (
				SELECT TOP 1 1
				FROM [Configuration_UnsubscribedNotifications]
				WHERE IdAppuser = a.IdAppuser
					AND IdNotificationType = @IdNotificationType
				)
	END

	/* 
	Property WebSite Not Purchased 
	*/
	IF EXISTS (
			SELECT TOP 1 1
			FROM CityHomes_Agent_Fallback_Notification
			WHERE IdPaymentType = 3
			)
	BEGIN
		SELECT @IdNotificationType = IdNotificationType
		FROM NotificationType
		WHERE Description = 'Property Website Not Purchased'

		INSERT INTO Queue_EmailNotification (
			IdNotificationType
			,ProcessStatus
			,Comments
			,IdAppUser
			)
		SELECT DISTINCT IdNotificationType = @IdNotificationType
			,ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,Comments = a.IdListing
			,IdAppUser = a.IdAppUser
		FROM CityHomes_Agent_Fallback_Notification a
		WHERE a.IdPaymentType = 3
			AND NOT EXISTS (
				SELECT TOP 1 1
				FROM [Configuration_UnsubscribedNotifications]
				WHERE IdAppuser = a.IdAppuser
					AND IdNotificationType = @IdNotificationType
				)
	END

	/* 
	Velocity CRM Not Purchased
	*/
	IF EXISTS (
			SELECT TOP 1 1
			FROM CityHomes_Agent_Fallback_Notification
			WHERE IdPaymentType = 4
			)
	BEGIN
		SELECT @IdNotificationType = IdNotificationType
		FROM NotificationType
		WHERE Description = 'Velocity CRM Not Purchased'

		INSERT INTO Queue_EmailNotification (
			IdNotificationType
			,ProcessStatus
			,Comments
			,IdAppUser
			,[Subject]
			)
		SELECT DISTINCT IdNotificationType = @IdNotificationType
			,ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,Comments = 'Velocity CRM Not Purchased'
			,IdAppUser = a.IdAppUser
			,[Subject] = 'Still Interested?'
		FROM CityHomes_Agent_Fallback_Notification a
		WHERE a.IdPaymentType = 4
			AND NOT EXISTS (
				SELECT TOP 1 1
				FROM [Configuration_UnsubscribedNotifications]
				WHERE IdAppuser = a.IdAppuser
					AND IdNotificationType = @IdNotificationType
				)
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CityHomes_Agent_Fallback_Notification
	TO [crm]