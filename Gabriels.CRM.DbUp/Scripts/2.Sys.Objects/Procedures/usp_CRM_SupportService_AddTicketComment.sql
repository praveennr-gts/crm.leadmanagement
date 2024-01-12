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
AS
BEGIN
	DECLARE @IdComment INT
		,@IdTicketCompletedStatusType INT
		,@IdTicketReopenedStatusType INT
		,@GTSAssignee INT
		,@IsAvailable BIT = 1

	SELECT @IdTicketCompletedStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Completed'

	SELECT @IdTicketReopenedStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Reopened'

	INSERT INTO SupportService_Ticket_Comments (
		IdTicket
		,Comment
		,AttachedName
		,AttachedUrl
		,DateUpdated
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
	SET IdTicketStatusType = @IdTicketReopenedStatusType
		,DateCompleted = NULL
	WHERE IdTicket = @IdTicket
		AND IdTicketStatusType = @IdTicketCompletedStatusType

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