SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (
		SELECT 1
		FROM sysobjects
		WHERE id = object_id(N'[dbo].[usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate]')
			AND OBJECTPROPERTY(id, N'IsProcedure') = 1
		)
BEGIN
	DROP PROCEDURE [dbo].[usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate]
END
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate] @IdListing VARCHAR(30)
	,@IdEmailTemplate INT
AS
BEGIN
	DELETE
	FROM EmailTemplate_Listings
	WHERE IdListing = @IdListing
		AND IdEmailTemplate = @IdEmailTemplate

	UPDATE EmailTemplate
	SET Active = 'N'
	WHERE IdEmailTemplate = @IdEmailTemplate
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_DeleteListingEmailTemplateByIdListingAndIdEmailTemplate]
	TO [crm]