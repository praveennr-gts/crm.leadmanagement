SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [usp_CRM_CheckIfEmailIsAvailable] @Email VARCHAR(500)
	,@IdWebsite INT
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM AppUser A
			INNER JOIN AppUser_Contexts B ON A.IdAppUser = B.IdAppUser
				AND B.IsDefault = 1
			INNER JOIN Cache_ParentAccounts C ON B.IdAccountGroup = C.IdAccountGroup
				AND B.IdAccount = C.IdAccount
			WHERE Email = @Email
				AND (
					C.IdWebsite = @IdWebsite
					OR C.ClientIdWebSite = @IdWebsite
					)
			)
		SELECT 1 AS Result
	ELSE
		SELECT 0 AS Result
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CheckIfEmailIsAvailable
	TO [crm]