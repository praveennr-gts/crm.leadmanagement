SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_ConfirmService] @IdAppUser INT
	,@IdTicket INT
	,@IsConfirm BIT = 0
AS
BEGIN
	DECLARE @IdTicketCostType INT
		,@NotifiData VARCHAR(MAX) = NULL
		,@IdAppUserContextAgent INT
		,@IdAppUserContextGTSAssignee INT
		,@AgentIdAppUser INT
		,@GTSAssignee INT
		,@IdTicketType INT
		,@ServiceIdTicketType INT
		,@CustomIdTicketType INT

	SELECT @ServiceIdTicketType = IdTicketType
	FROM Configuration_SupportService_TicketTypes
	WHERE Name = 'Service Request: $50 per Request'

	SELECT @CustomIdTicketType = IdTicketType
	FROM Configuration_SupportService_TicketTypes
	WHERE Name = 'Custom'

	SELECT @AgentIdAppUser = IdAppUser
		,@GTSAssignee = GTSAssignee
		,@IdTicketType = IdTicketType
	FROM SupportService_Tickets
	WHERE IdTicket = @IdTicket

	SELECT @IdAppUserContextAgent = IdAppUserContext
	FROM AppUser_Contexts
	WHERE IdAppUser = @AgentIdAppUser
		AND IsDefault = 1

	SELECT @IdAppUserContextGTSAssignee = IdAppUserContext
	FROM AppUser_Contexts
	WHERE IdAppUser = @GTSAssignee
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

	IF @IsConfirm = 1
	BEGIN
		SELECT @IdTicketCostType = IdTicketCostType
		FROM Configuration_SupportService_TicketCostTypes
		WHERE Name = 'Approved'

		UPDATE SupportService_Tickets
		SET IdTicketCostType = @IdTicketCostType
			,DateApproved = GETDATE()
			,DateUpdated = GETDATE()
		WHERE IdTicket = @IdTicket

		IF @IdTicketType = @ServiceIdTicketType
		BEGIN
			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 73
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextAgent
				,@NotificationData = @NotifiData

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 74
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextGTSAssignee
				,@NotificationData = @NotifiData
		END

		IF @IdTicketType = @CustomIdTicketType
		BEGIN
			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 77
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextAgent
				,@NotificationData = @NotifiData

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 78
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextGTSAssignee
				,@NotificationData = @NotifiData
		END
	END
	ELSE
	BEGIN
		SELECT @IdTicketCostType = IdTicketCostType
		FROM Configuration_SupportService_TicketCostTypes
		WHERE Name = 'Declined'

		UPDATE SupportService_Tickets
		SET IdTicketCostType = @IdTicketCostType
			,DateUpdated = GETDATE()
		WHERE IdTicket = @IdTicket

		IF @IdTicketType = @ServiceIdTicketType
		BEGIN
			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 75
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextAgent
				,@NotificationData = @NotifiData

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 76
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextGTSAssignee
				,@NotificationData = @NotifiData
		END

		IF @IdTicketType = @CustomIdTicketType
		BEGIN
			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 79
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextAgent
				,@NotificationData = @NotifiData

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 80
				,@Comments = @IdTicket
				,@IdAppUserContext = @IdAppUserContextGTSAssignee
				,@NotificationData = @NotifiData
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_ConfirmService
	TO [crm]