SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AddUpdateSpamEmails] @IdAppUserContext INT
	,@AccountHierarchy NVARCHAR(100) = NULL
	,@Emails NVarCharTVP READONLY
	,@IsSpam BIT
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@RecordType INT
	DECLARE @EmailExists TABLE (Email VARCHAR(100))

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
		,@AccountHierarchy = AccountHierarchy
		,@RecordType = RecordType
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF @RecordType = 3
	BEGIN
		INSERT INTO @EmailExists (Email)
		SELECT a.Email
		FROM SpamEmails a
		INNER JOIN @Emails b ON a.Email = b.Value
		INNER JOIN AppUser_Contexts c ON a.IdAppUserContext = c.IdAppUserContext
		WHERE c.RecordType = 3
			AND c.AccountHierarchy = @AccountHierarchy

		UPDATE a
		SET a.IsSpam = ISNULL(@IsSpam, a.IsSpam)
		FROM SpamEmails a
		INNER JOIN @EmailExists b ON a.Email = b.Email
		INNER JOIN AppUser_Contexts c ON a.IdAppUserContext = c.IdAppUserContext
		WHERE c.RecordType = 3
			AND c.AccountHierarchy = @AccountHierarchy

		INSERT INTO SpamEmails (
			IdAccount
			,IdAccountGroup
			,Email
			,DATETIME
			,IdSpamRule
			,IdAppUserContext
			,AccountHierarchy
			,IsSpam
			)
		SELECT @IdAccount
			,@IdAccountGroup
			,Value
			,GETDATE()
			,0
			,@IdAppUserContext
			,@AccountHierarchy
			,@IsSpam
		FROM @Emails a
		LEFT JOIN @EmailExists b ON a.Value = b.Email
		WHERE b.Email IS NULL
	END
	ELSE
	BEGIN
		UPDATE a
		SET a.IsSpam = ISNULL(@IsSpam, a.IsSpam)
		FROM SpamEmails a
		INNER JOIN @Emails b ON a.Email = b.Value
		WHERE a.IdAppUserContext = @IdAppUserContext

		INSERT INTO SpamEmails (
			IdAccount
			,IdAccountGroup
			,Email
			,DATETIME
			,IdSpamRule
			,IdAppUserContext
			,AccountHierarchy
			,IsSpam
			)
		SELECT @IdAccount
			,@IdAccountGroup
			,a.Value
			,GETDATE()
			,0
			,@IdAppUserContext
			,@AccountHierarchy
			,@IsSpam
		FROM @Emails a
		LEFT JOIN SpamEmails b ON a.Value = b.Email
			AND b.IdAppUserContext = @IdAppUserContext
		WHERE b.Email IS NULL
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_AddUpdateSpamEmails]
	TO [crm]