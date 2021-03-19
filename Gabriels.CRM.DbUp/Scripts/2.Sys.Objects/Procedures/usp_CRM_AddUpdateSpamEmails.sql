SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE 	OR ALTER PROCEDURE [dbo].[usp_CRM_AddUpdateSpamEmails] @IdAppUserContext INT
	,@AccountHierarchy NVARCHAR(100) 
	,@Emails NVarCharTVP READONLY
	,@IsSpam BIT
	,@Comments NVARCHAR(1000) = NULL
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT 1
			FROM SpamEmails S
			INNER JOIN @Emails E ON E.Value = S.Email
			WHERE S.IdAppUserContext = @IdAppUserContext
			)
	BEGIN
		UPDATE C
		SET C.IsSpam = ISNULL(@IsSpam, C.IsSpam)
		FROM SpamEmails C
		JOIN @Emails E ON E.Value = C.Email
		WHERE IdAppUserContext = @IdAppUserContext
			AND AccountHierarchy = @AccountHierarchy

		SELECT 'Updated ' + + cast(@@ROWCOUNT AS VARCHAR(20)) + ' ' + 'Rows'
	END
	ELSE
	BEGIN
		INSERT INTO SpamEmails (
			IdAccount
			,IdAccountGroup
			,Email
			,DATETIME
			,IdSpamRule
			,Comments
			,IdAppUserContext
			,AccountHierarchy
			,IsSpam
			)
		SELECT @IdAccount
			,@IdAccountGroup
			,Value
			,GETDATE()
			,0
			,@Comments
			,@IdAppUserContext
			,@AccountHierarchy
			,@IsSpam
		FROM @Emails

		SELECT S.*
		FROM SpamEmails S
		INNER JOIN @Emails E ON E.Value = S.Email
		WHERE S.IdAppUserContext = @IdAppUserContext
	END
END

GO
GRANT EXEC
	ON [dbo].[usp_CRM_AddUpdateSpamEmails]
	TO [crm]