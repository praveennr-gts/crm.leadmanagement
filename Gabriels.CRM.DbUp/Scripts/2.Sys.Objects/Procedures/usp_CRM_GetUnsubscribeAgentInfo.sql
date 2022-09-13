SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetUnsubscribeAgentInfo] @ValidationGuid VARCHAR(200)
AS
BEGIN
	--------------------------------------
	-- Temporary Variables
	--------------------------------------
	DECLARE @IdCampaign INT
		,@IdContact INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@Email VARCHAR(200)
		,@Disclaimer VARCHAR(1000)
		,@IdRecord VARCHAR(50)
		,@RecordType INT = 0
		,@IdDripEmail INT
		,@IdWebsite INT = 0
		,@AgentIdAccount INT
		,@Notification_IdAppuser INT
		,@Notification_IdLead INT
		,@Notification_IdAgent NVARCHAR(50)
		,@Notification_IdnotificationType INT
		,@Notification_NotificationTypeName VARCHAR(500)
		,@IdAppUser INT

	IF (@ValidationGuid LIKE '%notification%')
	BEGIN

		SELECT @Notification_IdAppuser = IdAppuser
			,@Notification_IdLead = IdLead
			,@Notification_IdnotificationType = IdNotificationType
		FROM Queue_EmailNotification WITH (NOLOCK)
		WHERE PublicAccessToken = @ValidationGuid

		IF (ISNULL(@Notification_IdAppuser, '') <> '')
		BEGIN
			SET @Notification_NotificationTypeName = (
					SELECT [Description]
					FROM NotificationType
					WHERE IdNotificationType = @Notification_IdnotificationType
					)

			SELECT Email AS AgentEmail
				,@Notification_NotificationTypeName AS NotificationTypeName
			FROM Appuser
			WHERE Idappuser = @Notification_IdAppuser
		END
		ELSE
		BEGIN
			SET @Notification_NotificationTypeName = (
					SELECT [Description]
					FROM NotificationType
					WHERE IdNotificationType = @Notification_IdnotificationType
					)
			SET @Notification_IdAgent = (
					SELECT a.IdAgent
					FROM Contact a WITH (NOLOCK)
					INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
					WHERE b.Idlead = @Notification_IdLead
					)
			SET @Notification_IdAppuser = (
					SELECT DISTINCT IdAppuser
					FROM vw_AppUser_AppUserContexts
					WHERE IdAgent = @Notification_IdAgent
					)
			IF (ISNULL(@Notification_IdAppuser, '') <> '')
			BEGIN
				SELECT Email AS AgentEmail
					,@Notification_NotificationTypeName AS NotificationTypeName
				FROM Appuser
				WHERE Idappuser = @Notification_IdAppuser
			END
			ELSE
			BEGIN
				SELECT AgentEmail
					,@Notification_NotificationTypeName AS NotificationTypeName
				FROM Cache_agent
				WHERE IdAgent = @Notification_IdAgent
			END	
		END	
	END
	ELSE
	BEGIN
		--------------------------------------
		-- Unsubscribe
		--------------------------------------	
		SELECT @IdDripEmail = a.IdDripEmail
			,@IdCampaign = a.IdCampaign
			,@IdContact = a.IdContact
		FROM dbo.CampaignEmail a
		WHERE a.ValidationGuid = @ValidationGuid

		SELECT @Email = ce.Email
			,@IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@IdAgent = ISNULL(IdAgent, '')
		FROM dbo.Contact a
		LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		WHERE a.IdContact = @IdContact

		SELECT @IdWebsite = ClientIdWebSite
		FROM Cache_ParentAccounts
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		IF @IdDripEmail = 0 AND ISNULL(@IdAgent,'')<>'' --Listing Alert
		BEGIN
			SET @IdRecord = @IdAgent
			SET @RecordType = 2
		END
		ELSE
			--SELECT @IdRecord = c.IdRecord
			--	,@RecordType = c.RecordType
			--FROM Queue_DripEmail b
			--INNER JOIN AppUser c ON b.AuthenticationToken = c.AuthenticationToken
			--WHERE b.IdDripEmail = @IdDripEmail
			SELECT @IdRecord = c.IdAgent
				,@RecordType = c.RecordType
			FROM Queue_DripEmail b
			INNER JOIN [vw_AppUser_AppUserContexts] c ON b.AuthenticationToken = c.AuthenticationToken
			WHERE b.IdDripEmail = @IdDripEmail
				AND DefaultContext = 1

		IF @RecordType = 2
		BEGIN
			SET @IdAgent = @IdRecord

			SELECT @AgentIdAccount = IdAccount
				,@IdWebsite = IdWebsite
			FROM Cache_Agent
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAgent = @IdAgent
		END

		IF ISNULL(@IdAgent,'')=''
		BEGIN
		SELECT @IdAppUser = IdAppuser
		FROM Campaign 
		WHERE IdCampaign= @IdCampaign
		END
		--------------------------------------
		-- Return Email and Disclaimer
		--------------------------------------
		SELECT @Disclaimer = ISNULL(a.AccountName, '') + ', ' + ISNULL(b.AccountAddress1, '') + ', ' + ISNULL(b.AccountAddressCity, '') + ', ' + ISNULL(b.AccountAddressState, '') + ' ' + ISNULL(b.AccountAddressZip, '') + '.'
		FROM vw_Admin_Accounts a
		INNER JOIN [dbo].[Cache_Accounts_LocationInfo] b ON a.IdAccount = b.IdAccount
			AND a.IdAccountGroup = b.IdAccountGroup
		WHERE a.IdAccount = @IdAccount
			AND a.IdAccountGroup = @IdAccountGroup

		IF @IdWebsite IN (
				288
				,398
				,561
				)
			SET @Disclaimer = 'Golden Gate Sotheby''s International Realty'

        IF ISNULL(@IdAgent,'')=''
		BEGIN 
		SELECT DISTINCT @Email AS Email
			,@Disclaimer AS Disclaimer
			,CASE WHEN C.RecordType= 3 THEN  '' ELSE C.IdAgent END  AS IdAgent
			,ISNULL(C.FirstName + ' ' + C.LastName,'') AS AgentName
			,CASE 
				WHEN @IdWebsite IN (
						288
						,398
						,561
						)
					THEN 'Golden Gate Sotheby''s International Realty'
				ELSE a.WebsiteName
				END AS CompanyName
			,CASE 
				WHEN @IdWebsite = 452
					AND @RecordType = 2
					THEN 0
				ELSE 1
				END AS 'AllowUnsubscribeFromCompany'
		FROM dbo.Cache_ParentAccounts a
		LEFT JOIN vw_AppUser_AppUserContexts C ON C.IdAppUser = @IdAppUser
		AND C.IdAccount=a.IdAccount
		AND C.IdAccountGroup = a.IdAccountGroup
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND a.ClientIdWebSite = @IdWebsite
			AND a.IdAccount =  @IdAccount
        END 
		ELSE
		BEGIN
		SELECT DISTINCT @Email AS Email
			,@Disclaimer AS Disclaimer
			,ISNULL(b.IdAgent, '') AS IdAgent
			,ISNULL(AgentNameFirst + ' ' + AgentNameLast,'') AS AgentName
			,CASE 
				WHEN @IdWebsite IN (
						288
						,398
						,561
						)
					THEN 'Golden Gate Sotheby''s International Realty'
				ELSE a.WebsiteName
				END AS CompanyName
			,CASE 
				WHEN @IdWebsite = 452
					AND @RecordType = 2
					THEN 0
				ELSE 1
				END AS 'AllowUnsubscribeFromCompany'
		FROM dbo.Cache_ParentAccounts a
		LEFT JOIN dbo.Cache_Agent b ON b.IdAccount = @AgentIdAccount
			AND a.IdAccountGroup = b.IdAccountGroup
			AND a.ClientIdWebSite = b.IdWebsite
			AND b.IdAgent = @IdAgent      
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND a.ClientIdWebSite = @IdWebsite
			AND a.IdAccount = CASE 
				WHEN @RecordType = 2
					THEN @AgentIdAccount
				ELSE @IdAccount
				END
	END
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetUnsubscribeAgentInfo
	TO [crm]