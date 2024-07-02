SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_UpdateTicket] @IdAppUser INT
	,@IdTicket INT
	,@IdProductType INT
	,@IdTicketType INT
	,@Title VARCHAR(200)
	,@Amount MONEY = NULL
	,@GTSAssignee INT
	,@IsCompleted BIT = 0
	,@IdCostType INT = 0
AS
BEGIN
	DECLARE @RecordType INT
		,@IdTicketCompletedStatusType INT
		,@IdTicketReopenedStatusType INT
		,@PreviousCompletedDate DATETIME
		,@IsSupportMember BIT = 0
		,@IdTicketApprovedCostType INT
		,@OldGTSAssignee INT
		,@IdAppUserContextGTSAssignee INT
		,@NotifiData VARCHAR(MAX) = NULL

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

	SELECT @OldGTSAssignee = GTSAssignee
	FROM SupportService_Tickets
	WHERE IdTicket = @IdTicket

	SELECT @IdTicketApprovedCostType = IdTicketCostType
	FROM Configuration_SupportService_TicketCostTypes
	WHERE Name = 'Approved'

	SELECT @IdTicketCompletedStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Completed'

	SELECT @IdTicketReopenedStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Reopened'

	SELECT @PreviousCompletedDate = DateCompleted
	FROM SupportService_Tickets
	WHERE IdTicket = @IdTicket

	SELECT @RecordType = RecordType
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	UPDATE SupportService_Tickets
	SET IdProductType = @IdProductType
		,IdTicketType = @IdTicketType
		,Title = @Title
		,Amount = @Amount
		,GTSAssignee = @GTSAssignee
		,IdTicketCostType = @IdCostType
		,DateUpdated = GETDATE()
	WHERE IdTicket = @IdTicket
		AND (
			@RecordType > 2
			OR @IsSupportMember = 1
			)

	IF @IdCostType = @IdTicketApprovedCostType
	BEGIN
		UPDATE SupportService_Tickets
		SET DateApproved = GETDATE()
		WHERE IdTicket = @IdTicket
			AND (
				@RecordType > 2
				OR @IsSupportMember = 1
				)
	END

	IF @IsCompleted = 1
	BEGIN
		UPDATE SupportService_Tickets
		SET IdTicketStatusType = @IdTicketCompletedStatusType
			,DateCompleted = GETDATE()
		WHERE IdTicket = @IdTicket
			AND (
				@RecordType > 2
				OR @IsSupportMember = 1
				)
	END

	IF @IsCompleted = 0
		AND ISNULL(@PreviousCompletedDate, '') <> ''
	BEGIN
		UPDATE SupportService_Tickets
		SET IdTicketStatusType = @IdTicketReopenedStatusType
			,DateCompleted = NULL
		WHERE IdTicket = @IdTicket
			AND (
				@RecordType > 2
				OR @IsSupportMember = 1
				)
	END

	IF @OldGTSAssignee <> @GTSAssignee
	BEGIN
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

		EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 72
			,@Comments = @IdTicket
			,@IdAppUserContext = @IdAppUserContextGTSAssignee
			,@NotificationData = @NotifiData
	END

	IF ISNULL(@IdTicket, '') = ''
	BEGIN
		SELECT - 1
	END
	ELSE
	BEGIN
		SELECT @IdTicket AS IdTicket
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_UpdateTicket
	TO [crm]