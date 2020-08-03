SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetServiceProviderCategory') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetServiceProviderCategory
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetServiceProviderCategory]
	@IdAppUserContext INT
AS
BEGIN

	SELECT IdServiceProviderCategory, [Description]
	FROM dbo.ServiceProviderCategory
	ORDER BY [Description] ASC

END 
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetServiceProviderCategory
	TO [crm]

