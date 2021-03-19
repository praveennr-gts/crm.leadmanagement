SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_AddUpdateSpamEmails] @IdAppUserContext INT
	,@AccountHierarchy NVARCHAR(100) = NULL
	,@Emails NVarCharTVP READONLY
	,@IsSpam BIT
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	UPDATE C
	SET C.IsSpam = ISNULL(@IsSpam, C.IsSpam)
	FROM SpamEmails C
	JOIN @Emails E ON E.Value = C.Email
	WHERE IdAppUserContext = @IdAppUserContext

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



GO
GRANT EXEC
	ON [dbo].[usp_CRM_AddUpdateSpamEmails]
	TO [crm]