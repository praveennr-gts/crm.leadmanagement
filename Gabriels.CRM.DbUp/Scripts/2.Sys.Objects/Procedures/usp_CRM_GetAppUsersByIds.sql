SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetAppUsersByIds]
	@IdAppUsers IntTVP ReadOnly
AS
BEGIN
	SELECT *, DATEPART(YYYY, GETDATE()) AS [Year] FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUser IN (
			SELECT [value]
			FROM @IdAppUsers
			)
		AND DefaultContext = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUsersByIds
	TO [crm]