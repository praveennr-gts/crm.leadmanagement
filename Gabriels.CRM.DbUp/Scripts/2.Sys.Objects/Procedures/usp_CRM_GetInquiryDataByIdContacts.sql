SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetInquiryDataByIdContacts') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetInquiryDataByIdContacts
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetInquiryDataByIdContacts] @IdContacts INTTVP READONLY
AS
BEGIN
	SELECT b.IdContact
		,b.InquirySource
		,a.Message AS InquiryInfo
	FROM LeadRecordAssociation a
	INNER JOIN (
		SELECT b.IdContact
			,b.IdLead
			,d.NAME AS InquirySource
			,Max(c.IdLeadRecordAssociation) AS IdRecentInquiry
		FROM @IdContacts a
		INNER JOIN Lead b WITH (NOLOCK) ON a.value = b.IdContact
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdLead = c.IdLead
		INNER JOIN LeadType d WITH (NOLOCK) ON b.IdLeadType = d.IdLeadType
		WHERE ISNULL(c.ReferrerUrl, '') <> ''
		GROUP BY b.IdContact
			,b.IdLead
			,d.NAME
		) b ON a.IdLead = b.IdLead
		AND a.IdLeadRecordAssociation = b.IdRecentInquiry
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetInquiryDataByIdContacts
	TO [crm]