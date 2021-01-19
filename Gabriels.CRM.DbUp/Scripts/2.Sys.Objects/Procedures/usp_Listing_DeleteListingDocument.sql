SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_DeleteListingDocument] @IdDocument INT
	,@IdAppuser INT = NULL
	,@AuthenticationToken VARCHAR(MAX) = NULL
AS
BEGIN
	DECLARE @RecordType INT

	IF (ISNULL(@IdAppuser, '') = '')
	BEGIN
		SELECT @IdAppuser = IdAppuser
		FROM AppUser
		WHERE AuthenticationToken = @AuthenticationToken
	END

	SELECT @RecordType = RecordType
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppuser
	AND DefaultContext = 1

	UPDATE [PrintDocuments]
	SET Active = 'N'
	WHERE IdDocument = @IdDocument
		AND (
			IdAppuser = @IdAppuser
			OR @RecordType >= 3
			)

	IF (@@ROWCOUNT > 0)
		AND EXISTS (
			SELECT 1
			FROM Project_Tasks a
			INNER JOIN ApprovalQueue_Tasks b ON a.IdTask = b.IdTask
			WHERE b.IdDocumentType = 1
				AND b.IdListingDocument = @IdDocument
				AND a.IdStatus <> 12
			)
	BEGIN
		DECLARE @IdTask INT

		UPDATE PrintDocuments
		SET IdApprovalStatus = 3
		WHERE IdDocument = @IdDocument

		SELECT @IdTask = IdTask
		FROM ApprovalQueue_Tasks
		WHERE IdDocumentType = 1
			AND IdListingDocument = @IdDocument

		UPDATE Project_Tasks
		SET IdStatus = 12
		WHERE IdTask = @IdTask
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_DeleteListingDocument
	TO [crm]