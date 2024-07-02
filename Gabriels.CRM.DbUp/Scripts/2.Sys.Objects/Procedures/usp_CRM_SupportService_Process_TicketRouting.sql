SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_Process_TicketRouting] @IdTicket INT
AS
BEGIN
	DECLARE @RoutingUserList VARCHAR(MAX) = NULL
		,@NewUser INT
		,@UserCount INT
		,@NotifiData VARCHAR(MAX) = NULL
		,@IdAppUserContext INT
		,@IdAppUserContextGTSAssignee INT
		,@IdAppUser INT

	SELECT @RoutingUserList = RoutingUserList
	FROM Configuration_SupportService_TicketRouting

	SELECT @IdAppUser = IdAppUser
	FROM SupportService_Tickets
	WHERE IdTicket = @IdTicket

	SELECT @IdAppUserContext = IdAppUserContext
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUser
		AND IsDefault = 1

	SELECT Comment
		,ROW_NUMBER() OVER (
			PARTITION BY IdTicket ORDER BY IdComment ASC
			) AS RowNo
	INTO #TicketComments
	FROM SupportService_Ticket_Comments
	WHERE IdTicket = @IdTicket

	SET @NotifiData = (
			SELECT Comment AS [Description]
			FROM #TicketComments
			WHERE RowNo = 1
			FOR JSON AUTO
			)
	SET @NotifiData = REPLACE(REPLACE(@NotifiData, '[', ''), ']', '')

	IF ISNULL(@RoutingUserList, '') <> ''
	BEGIN
		SELECT @NewUser = Value
		FROM dbo.Split(@RoutingUserList, ',')
		WHERE Id = 1

		SELECT @UserCount = COUNT(*)
		FROM dbo.Split(@RoutingUserList, ',')

		UPDATE SupportService_Tickets
		SET GTSAssignee = @NewUser
			,DateUpdated = GETDATE()
		WHERE IdTicket = @IdTicket

		IF @UserCount > 1
		BEGIN
			SET @RoutingUserList = RIGHT(REPLACE(@RoutingUserList, @NewUser, ''), LEN(@RoutingUserList) - 1)
			SET @RoutingUserList = RIGHT(@RoutingUserList, LEN(@RoutingUserList) - 1) + ',' + CAST(@NewUser AS VARCHAR)
		END

		UPDATE Configuration_SupportService_TicketRouting
		SET RoutingUserList = @RoutingUserList
			,LastAssignedUser = @NewUser

		EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 71
			,@Comments = @IdTicket
			,@IdAppUserContext = @IdAppUserContext
			,@NotificationData = @NotifiData

		IF ISNULL(@NewUser, '') <> ''
		BEGIN
			SELECT @IdAppUserContextGTSAssignee = IdAppUserContext
			FROM AppUser_Contexts
			WHERE IdAppUser = @NewUser
				AND IsDefault = 1

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 72
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextGTSAssignee
				,@NotificationData = @NotifiData
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_Process_TicketRouting
	TO [crm]