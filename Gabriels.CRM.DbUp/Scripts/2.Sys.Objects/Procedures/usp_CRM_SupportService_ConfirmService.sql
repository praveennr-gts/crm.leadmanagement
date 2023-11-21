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

	IF @IsConfirm = 1
	BEGIN
		SELECT @IdTicketCostType = IdTicketCostType
		FROM Configuration_SupportService_TicketCostTypes
		WHERE Name = 'Approved'

		UPDATE SupportService_Tickets
		SET IdTicketCostType = @IdTicketCostType
			,DateApproved = GETDATE()
		WHERE IdTicket = @IdTicket
			AND IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		SELECT @IdTicketCostType = IdTicketCostType
		FROM Configuration_SupportService_TicketCostTypes
		WHERE Name = 'Declined'

		UPDATE SupportService_Tickets
		SET IdTicketCostType = @IdTicketCostType
		WHERE IdTicket = @IdTicket
			AND IdAppUser = @IdAppUser
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_ConfirmService
	TO [crm]