SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_GetContactListingsByIdContact] @IdContact INT
AS
BEGIN
	DECLARE @Idlead INT

	SELECT @Idlead = Idlead
	FROM dbo.Lead WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT LR.IdRecord AS 'IdListing'
		,'' AS 'ListingAddress'
		,CASE 
			WHEN RL.Channel LIKE 's%'
				THEN 'Sales'
			WHEN RL.Channel LIKE 'r%'
				THEN 'Rentals'
			ELSE RL.Channel
			END AS 'Channel'
	FROM LeadRecordAssociation LR WITH (NOLOCK)
	LEFT JOIN dbo.Log_LeadRecordAssociationChange LRA WITH (NOLOCK) ON LR.IdLeadRecordAssociation = LRA.IdleadrecordAssociation
	LEFT JOIN RecordLookup RL WITH (NOLOCK) ON LR.IdRecord = RL.IdRecord
	WHERE IdLead = @Idlead
		AND LR.IdRecord NOT LIKE 'FormSubmission-l-%'
		AND LR.IdRecord NOT LIKE 'contactform-l-%'
		AND LRA.IdleadrecordAssociation IS NULL
	ORDER BY LR.IdRecord
END
GO

GRANT EXEC
	ON [dbo].usp_GetContactListingsByIdContact
	TO [crm]