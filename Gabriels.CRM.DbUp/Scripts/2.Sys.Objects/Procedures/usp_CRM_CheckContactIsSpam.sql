SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.usp_CRM_CheckContactIsSpam @IdAppUserContext INT
	,@AccountHierarchy VARCHAR(100) = NULL
	,@IdContact INT
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Contact C
			INNER JOIN ContactEmails E ON E.IdContact = C.IdContact
				AND E.[Primary] = 1
			INNER JOIN SpamEmails S ON S.Email = E.Email
			WHERE S.IdAppUserContext = @IdAppUserContext
				AND c.IdContact = @IdContact
				AND (S.AccountHierarchy = @AccountHierarchy 
				     OR @AccountHierarchy IS NULL)
			)
	BEGIN
		SELECT 1 AS Result --Email Is Markd As Spam
	END
	ELSE
	BEGIN
		SELECT 0 AS Result --- Email is Not Spam 
	END
END

GO

GRANT EXEC
	ON [dbo].[usp_CRM_CheckContactIsSpam]
	TO [crm]