SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

---EXEC [usp_CRM_GetAppUser_PrimaryServiceArea] @IdAppUser = 9280
CREATE
	OR

ALTER PROCEDURE usp_CRM_GetAppUser_PrimaryServiceArea @IdAppUser INT
AS
BEGIN
	SELECT PrimaryServiceArea
	FROM AppUser_PrimaryServiceArea
	WHERE IdAppUser = @IdAppUser
	
	UPDATE AppUser 
	SET DoNotShowPrimaryServiceAreaModel = 1
	WHERE IdAppUser = @IdAppUser
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUser_PrimaryServiceArea
	TO [crm]