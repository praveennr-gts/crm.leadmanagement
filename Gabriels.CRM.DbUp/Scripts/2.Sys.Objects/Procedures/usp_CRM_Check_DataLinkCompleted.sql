SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_CRM_Check_DataLinkCompleted @IdAppUser INT
	
AS
BEGIN

	SELECT ISNULL(DoNotResendVerificationEmail, 0) AS DoNotResendVerificationEmail
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_Check_DataLinkCompleted
	TO [crm]