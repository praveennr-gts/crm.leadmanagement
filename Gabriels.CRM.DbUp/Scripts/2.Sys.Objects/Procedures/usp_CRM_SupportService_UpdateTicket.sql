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
AS
BEGIN
	DECLARE @RecordType INT
		,@IdTicketStatusType INT

	SELECT @IdTicketStatusType = IdTicketStatusType
	FROM Configuration_SupportService_TicketStatusTypes
	WHERE Name = 'Completed'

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
	WHERE IdTicket = @IdTicket
		AND @RecordType > 2

	IF @IsCompleted = 1
	BEGIN
		UPDATE SupportService_Tickets
		SET IdTicketStatusType = @IdTicketStatusType
			,DateCompleted = GETDATE()
		WHERE IdTicket = @IdTicket
			AND @RecordType > 2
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