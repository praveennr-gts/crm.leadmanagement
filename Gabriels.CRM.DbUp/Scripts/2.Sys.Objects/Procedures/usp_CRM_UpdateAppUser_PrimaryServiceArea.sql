SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

---EXEC [usp_CRM_UpdateAppUser_PrimaryServiceArea] @IdAppUser = 9280,@PrimaryServiceArea='Blaster'
CREATE
	OR

ALTER PROCEDURE usp_CRM_UpdateAppUser_PrimaryServiceArea @IdAppUser INT
	,@PrimaryServiceArea VARCHAR(200)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM AppUser_PrimaryServiceArea
			WHERE IdAppUser = @IdAppUser
			)
		UPDATE AppUser_PrimaryServiceArea
		SET PrimaryServiceArea = ISNULL(@PrimaryServiceArea, PrimaryServiceArea)
		WHERE IdAppUser = @IdAppUser
	ELSE
		INSERT INTO AppUser_PrimaryServiceArea (
			IdAppUser
			,PrimaryServiceArea
			)
		SELECT @IdAppUser
			,@PrimaryServiceArea
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateAppUser_PrimaryServiceArea
	TO [crm]