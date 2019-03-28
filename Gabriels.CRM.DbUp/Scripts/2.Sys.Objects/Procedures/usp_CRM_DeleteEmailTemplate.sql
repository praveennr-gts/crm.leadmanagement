SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteEmailTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteEmailTemplate
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteEmailTemplate] @IdEmailTemplate INT
AS
BEGIN
	UPDATE dbo.EmailTemplate
	SET Active = 'N'
	WHERE IdEmailTemplate = @IdEmailTemplate

	DELETE
	FROM EmailTemplate_Users
	WHERE IdEmailTemplate = @IdEmailTemplate

	IF EXISTS (
			SELECT 1
			FROM Project_Tasks a
			INNER JOIN ApprovalQueue_Tasks b ON a.IdTask = b.IdTask
			WHERE b.IdDocumentType = 2
				AND b.IdListingDocument = @IdEmailTemplate
				AND a.IdStatus <> 12
			)
	BEGIN
		DECLARE @IdTask INT

		SELECT @IdTask = IdTask
		FROM ApprovalQueue_Tasks
		WHERE IdDocumentType = 2
			AND IdListingDocument = @IdEmailTemplate

		UPDATE EmailTemplate_Listings
		SET IdApprovalStatus = 3
		WHERE IdEmailTemplate = @IdEmailTemplate

		UPDATE Project_Tasks
		SET IdStatus = 12
		WHERE IdTask = @IdTask
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteEmailTemplate
	TO [crm]