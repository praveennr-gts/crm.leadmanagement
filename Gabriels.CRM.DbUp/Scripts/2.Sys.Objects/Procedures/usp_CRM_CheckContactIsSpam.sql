SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CheckContactIsSpam] @IdAppUserContext INT
	,@AccountHierarchy VARCHAR(100)
	,@IdContact INT
AS
BEGIN
	DECLARE @Email NVARCHAR(200)

	SELECT @Email = Email
	FROM ContactEmails
	WHERE IdContact = @IdContact
		AND [Primary] = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM SpamEmails
			WHERE IdAppUserContext = @IdAppUserContext
				AND Email = @Email
			)
		SELECT IsSpam AS Result
		FROM SpamEmails
		WHERE IdAppUserContext = @IdAppUserContext
			AND Email = @Email
	ELSE IF EXISTS (
			SELECT TOP 1 1
			FROM AppUser_Contexts a
			INNER JOIN SpamEmails b ON a.IdAppUserContext = b.IdAppUserContext
				AND b.IsSpam = 1
			WHERE @AccountHierarchy LIKE a.AccountHierarchy + '%'
				AND RecordType > 2
				AND B.Email=@Email
			)
		SELECT 1 AS Result
	ELSE
		SELECT 0 AS Result
END

GO
GRANT EXEC
	ON [dbo].[usp_CRM_CheckContactIsSpam]
	TO [crm]