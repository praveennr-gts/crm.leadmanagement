SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_SupportService_GetTicketTypes] @IdAppUser INT = 0
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SupportService_TicketTypes
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		SELECT IdTicketType As Id
			,Name As [Value]
		FROM Configuration_SupportService_TicketTypes
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		SELECT IdTicketType As Id
			,Name As [Value]
		FROM Configuration_SupportService_TicketTypes
		WHERE IdAppUser = 0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_SupportService_GetTicketTypes
	TO [crm]