SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdateEmailSESVerified] @IdAppUserContext INT
	,@Email VARCHAR(200)
	,@IsEmailSESVerfied BIT
AS
BEGIN
	UPDATE a
	SET a.ContactEmail = @Email
		,a.IsEmailSESVerfied = @IsEmailSESVerfied
	FROM AppUser a
	INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
	WHERE b.IdAppUserContext = @IdAppUserContext
		AND b.IsDefault = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateEmailSESVerified
	TO [crm]