SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_Configuration_GetEmailSendingCountLimit @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN AppUser_Contexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUserContext = @IdAppUserContext

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_EmailSendingCountLimit
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite = 0

	SELECT CampaignEmailCount
		,DailyEmailCount
	FROM Configuration_EmailSendingCountLimit
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetEmailSendingCountLimit
	TO [crm]