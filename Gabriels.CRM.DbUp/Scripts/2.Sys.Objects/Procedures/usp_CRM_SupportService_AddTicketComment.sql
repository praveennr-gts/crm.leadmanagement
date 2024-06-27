SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_AddTicketComment] @IdAppUser INT
	,@IdTicket INT
	,@Comment VARCHAR(MAX)
	,@AttachedName VARCHAR(200) = NULL
	,@AttachedUrl VARCHAR(500) = NULL
	,@IdComment INT = NULL
AS
BEGIN
	DECLARE @IdTicketCompletedStatusType INT
		,@IdTicketReopenedStatusType INT
		,@IdTicketOpenStatusType INT
		,@IdTicketInprogressStatusType INT
		,@GTSAssignee INT
		,@IsAvailable BIT = 1
		,@IsSupportMember BIT = 0
		,@IdAppUserContextAgent INT
		,@AgentIdAppUser INT
		,@NotifiData VARCHAR(MAX) = NULL

	SELECT @AgentIdAppUser = IdAppUser
	FROM SupportService_Tickets
	WHERE IdTicket = @IdTicket

	SELECT @IdAppUserContextAgent = IdAppUserContext
	FROM AppUser_Contexts
	WHERE IdAppUser = @AgentIdAppUser
		AND IsDefault = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM vw_AppUser_AppUserContexts A WITH (NOLOCK)
			INNER JOIN AppUser_Context_Roles B WITH (NOLOCK) ON A.IdAppUserContext = B.IdAppUserContext
				AND A.ActiveContext = 1
			INNER JOIN Roles C WITH (NOLOCK) ON C.IdRole = B.IdRole
				AND C.IdWebsite = 493
			WHERE A.IdAppUser = @IdAppUser
				AND A.IdAccountGroup = 493
				AND C.RoleName = 'Support Team Member'
			)
	BEGIN
		SET @IsSupportMember = 1
	END

	SELECT @IdTicketCompletedStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Completed'

	SELECT @IdTicketReopenedStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Reopened'

	SELECT @IdTicketOpenStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Open'

	SELECT @IdTicketInprogressStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'In progress'

	IF ISNULL(@IdComment, '') <> ''
	BEGIN
		UPDATE SupportService_Ticket_Comments
		SET Comment = ISNULL(@Comment, Comment)
			,AttachedName = ISNULL(@AttachedName, AttachedName)
			,AttachedUrl = ISNULL(@AttachedUrl, AttachedUrl)
			,DateUpdated = GETDATE()
		WHERE IdComment = @IdComment
			AND Author = @IdAppUser
			AND IdTicket = @IdTicket
			
		UPDATE SupportService_Tickets
		SET DateUpdated = GETDATE()
		WHERE IdTicket = @IdTicket
	END
	ELSE
	BEGIN
		INSERT INTO SupportService_Ticket_Comments (
			IdTicket
			,Comment
			,AttachedName
			,AttachedUrl
			,DateCreated
			,Author
			)
		SELECT @IdTicket
			,@Comment
			,@AttachedName
			,@AttachedUrl
			,GETDATE()
			,@IdAppUser

		SET @IdComment = SCOPE_IDENTITY()
		
		UPDATE SupportService_Tickets
		SET DateUpdated = GETDATE()
		WHERE IdTicket = @IdTicket

		UPDATE SupportService_Tickets
		SET IdTicketStatusType = @IdTicketReopenedStatusType
			,DateCompleted = NULL
		WHERE IdTicket = @IdTicket
			AND IdTicketStatusType = @IdTicketCompletedStatusType

		IF @IsSupportMember = 1
			AND EXISTS (
				SELECT TOP 1 1
				FROM SupportService_Ticket_Comments
				WHERE IdTicket = @IdTicket
					AND Author = @IdAppuser
				)
		BEGIN
			UPDATE SupportService_Tickets
			SET IdTicketStatusType = @IdTicketInprogressStatusType
				,DateCompleted = NULL
			WHERE IdTicket = @IdTicket
				AND IdTicketStatusType = @IdTicketOpenStatusType
		END

		SELECT @GTSAssignee = GTSAssignee
		FROM SupportService_Tickets
		WHERE IdTicket = @IdTicket

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM SupportService_RoundRobinUsers
				WHERE IdAppUser = @GTSAssignee
					AND IsAvailable = 1
				)
		BEGIN
			SET @IsAvailable = 0
		END

		IF @IsAvailable = 0
			AND @GTSAssignee <> @IdAppUser
		BEGIN
			EXEC [usp_CRM_SupportService_Process_TicketRouting] @IdTicket = @IdTicket
		END

		IF @IsSupportMember = 1
		BEGIN
			SET @NotifiData = (
					SELECT Comment AS [Description]
					FROM SupportService_Ticket_Comments
					WHERE IdComment = @IdComment
					FOR JSON AUTO
					)
			SET @NotifiData = REPLACE(REPLACE(@NotifiData, '[', ''), ']', '')

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 81
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextAgent
				,@NotificationData = @NotifiData
		END
	END

	IF ISNULL(@IdComment, '') = ''
	BEGIN
		SELECT - 1
	END
	ELSE
	BEGIN
		SELECT @IdComment AS IdComment
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_AddTicketComment
	TO [crm]