SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetIdListingByIdEmailTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetIdListingByIdEmailTemplate
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetIdListingByIdEmailTemplate]
	@IdEmailTemplate INT 
AS
BEGIN
	
	SELECT b.Value AS IdListing 
	FROM EmailTemplate a
	CROSS APPLY dbo.Split(IdListing,',') b
	WHERE IdEmailTemplate = @IdEmailTemplate
	AND b.Id = 1

END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetIdListingByIdEmailTemplate
	TO [crm]

