SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_CRM_DeleteLandLordPreference (@IdLandLordPreference INT)
AS
BEGIN
	DELETE
	FROM LandLordPreference
	WHERE IdLandLordPreference = @IdLandLordPreference
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteLandLordPreference
	TO [crm]