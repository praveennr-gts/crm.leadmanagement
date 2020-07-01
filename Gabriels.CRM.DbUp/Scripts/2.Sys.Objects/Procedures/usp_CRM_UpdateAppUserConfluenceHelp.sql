SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateAppUserConfluenceHelp') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateAppUserConfluenceHelp
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateAppUserConfluenceHelp] @IdAppUser INT
	,@ConfluenceHelpEnabled BIT = NULL
AS
BEGIN
	UPDATE dbo.AppUser
	SET ConfluenceHelpEnabled = ISNULL(@ConfluenceHelpEnabled, ConfluenceHelpEnabled)
	WHERE IdAppUser = @IdAppUser
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateAppUserConfluenceHelp
	TO [crm]