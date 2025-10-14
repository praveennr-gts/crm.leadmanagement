SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_SupportService_GetTicketTypes] @IdAppUser INT = 0
AS
BEGIN
	DECLARE @IdWebsite INT = 0

	SELECT @IdWebsite = B.IdWebsite
	FROM vw_AppUser_AppUserContexts A WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
	WHERE A.IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_SupportService_TicketTypes
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT IdTicketType AS Id
			,Name AS [Value]
		FROM Configuration_SupportService_TicketTypes
		WHERE IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		SELECT IdTicketType AS Id
			,Name AS [Value]
		FROM Configuration_SupportService_TicketTypes
		WHERE IdWebsite = 0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_SupportService_GetTicketTypes
	TO [crm]