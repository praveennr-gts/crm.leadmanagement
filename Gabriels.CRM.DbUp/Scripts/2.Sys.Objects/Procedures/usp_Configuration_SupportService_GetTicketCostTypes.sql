SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_SupportService_GetTicketCostTypes] @IdAppUser INT = 0
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SupportService_TicketCostTypes
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		SELECT IdTicketCostType AS Id
			,Name AS [Value]
		FROM Configuration_SupportService_TicketCostTypes
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		SELECT IdTicketCostType AS Id
			,Name AS [Value]
		FROM Configuration_SupportService_TicketCostTypes
		WHERE IdAppUser = 0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_SupportService_GetTicketCostTypes
	TO [crm]