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

	SELECT @IdSMTP = IdSMTPConfig
	FROM Configuration_CustomSMTP
	WHERE IdAccountGroup = 680

	CREATE TABLE #Queue_Email (
		ToAddress VARCHAR(4000)
		,Subject VARCHAR(200)
		,Body VARCHAR(MAX)
		,FromAddress VARCHAR(4000)
		)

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

	INSERT INTO #Queue_Email (
		ToAddress
		,Subject
		,Body
		,FromAddress
		)
	SELECT DISTINCT ISNULL(NULLIF(AU.ContactEmail, ''), AU.Email)
		,ET.Subject
		,REPLACE(REPLACE(REPLACE(ET.Body, '{{AgentName}}', ISNULL(AU.FirstName, '') + ' ' + ISNULL(AU.LastName, '')), '{{Link}}', 'https://' + CU.WebsiteUrl), '{{Product}}', CP.DisplayName)
		,ET.DefaultFrom
	FROM CityHomes_Agent_Fallback_Notification A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts AU WITH (NOLOCK) ON A.IdAppUser = AU.IdAppUser
	INNER JOIN Configuration_PaymentTypes CP WITH (NOLOCK) ON A.IdPaymentType = CP.IdPaymentType
	LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation CU WITH (NOLOCK) ON CU.IdAccountGroup = AU.IdAccountGroup
	LEFT JOIN EmailTemplate ET WITH (NOLOCK) ON ET.Name = 'CityHomesAgentFallbackNotification - VelocityCRM'
		AND ET.Active = 'Y'
	WHERE A.IdPaymentType IN (
			2
			,4
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM #Queue_Email
			)
	BEGIN
		INSERT INTO Queue_Email (
			FromAddress
			,ReplyToAddress
			,ToAddress
			,CCAddress
			,BCCAddress
			,[Subject]
			,Body
			,Headers
			,Attachments
			,DateCreated
			,IdSMTPConfig
			)
		SELECT FromAddress
			,''
			,ToAddress
			,''
			,@BCCAddress
			,Subject
			,Body
			,''
			,''
			,GETDATE()
			,@IdSMTP
		FROM #Queue_Email
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM CityHomes_Agent_Fallback_Notification
			WHERE IdPaymentType = 3
			)
	BEGIN
		INSERT INTO Queue_EmailNotification (
			IdNotificationType
			,ProcessStatus
			,Comments
			,IdAppUser
			)
		SELECT DISTINCT IdNotificationType = 56
			,ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,Comments = a.IdListing
			,IdAppUser = a.IdAppUser
		FROM CityHomes_Agent_Fallback_Notification a
		WHERE a.IdPaymentType = 3
			AND NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = a.IdAppuser AND IdNotificationType = 56)
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CityHomes_Agent_Fallback_Notification
	TO [crm]