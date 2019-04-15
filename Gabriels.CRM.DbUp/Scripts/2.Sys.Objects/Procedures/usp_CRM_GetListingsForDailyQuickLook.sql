SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingsForDailyQuickLook') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingsForDailyQuickLook
GO

CREATE PROCEDURE usp_CRM_GetListingsForDailyQuickLook @IdAppUserContext INT
AS
BEGIN
	SELECT *
	FROM RemoveListingForDailyQuickLook
	WHERE IsRemoved = 1
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingsForDailyQuickLook
	TO [crm]