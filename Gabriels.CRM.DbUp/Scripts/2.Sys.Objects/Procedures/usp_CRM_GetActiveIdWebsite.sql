SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetActiveIdWebsite') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetActiveIdWebsite
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetActiveIdWebsite]
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT DISTINCT ClientIdWebSite as 'IdWebsite'
	FROM dbo.Cache_ParentAccounts
	
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetActiveIdWebsite
	TO [crm]