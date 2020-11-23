SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetContactListingsByIdContact') IS NOT NULL
	DROP PROCEDURE usp_GetContactListingsByIdContact
GO

CREATE PROCEDURE [dbo].[usp_GetContactListingsByIdContact] @IdContact INT
AS
BEGIN
	DECLARE @Idlead INT

	SELECT @Idlead = Idlead
	FROM dbo.Lead WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT IdRecord AS 'IdListing'
		,'' AS 'ListingAddress'
	FROM LeadRecordAssociation LR WITH (NOLOCK)
	LEFT JOIN dbo.Log_LeadRecordAssociationChange LRA WITH (NOLOCK) ON LR.IdLeadRecordAssociation = LRA.IdleadrecordAssociation
	WHERE IdLead = @Idlead
		AND IdRecord NOT LIKE 'FormSubmission-l-%'
		AND IdRecord NOT LIKE 'contactform-l-%'
		AND LRA.IdleadrecordAssociation IS NULL
	ORDER BY IdRecord
END
GO

GRANT EXEC
	ON [dbo].usp_GetContactListingsByIdContact
	TO [crm]