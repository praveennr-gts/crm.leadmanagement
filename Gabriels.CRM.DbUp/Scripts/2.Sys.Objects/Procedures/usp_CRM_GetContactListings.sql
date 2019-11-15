SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactListings') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactListings
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactListings] @IdLead INT
AS
BEGIN
	--08/21/15: Adjust DateCreated with UTC offset for display
	--11/03/15: CLM-1557 - User ReferrerUrl for PropertyLink for AFH SIR leads
	SELECT IdLeadRecordAssociation = b.IdLeadRecordAssociation
		,IdRecord = c.IdRecord
		,PropertyThumbnail = c.PropertyThumbnail
		,Title = CASE 
			WHEN (
					c.Title = ''
					AND b.RecordType = 2
					)
				THEN ISNULL(e.AgentNameFirst + ' ' + e.AgentNameLast, 'Agent Inquiry - General')
			WHEN (
					c.Title = ''
					AND b.RecordType = 3
					)
				THEN ISNULL(f.WebsiteName, 'Broker Inquiry - General')
			WHEN ISNULL(c.Title, '') <> ''
				AND d.IdAccountGroup = 567
				THEN REPLACE(c.Title, '.00', '')
			ELSE ISNULL(c.Title, '')
			END
		,Channel = ISNULL(c.Channel, '')
		,PropertyLink = -- CASE WHEN d.IdAccountGroup = 10 AND d.IdAccount = 948 THEN ISNULL(b.ReferrerUrl,'')
		--   ELSE ISNULL(c.PropertyLink, '') END,
		COALESCE(b.ReferrerUrl, c.PropertyLink, '')
		,-- Change all notification to display origination url
		RecordType = b.RecordType
		,ReferrerUrl = b.ReferrerUrl
		,[Message] = REPLACE(b.[Message], '\n', '<br/>') + ISNULL('<br/>Request Appointment: ' + REPLACE(REPLACE(NULLIF(b.RequestDateTime, ''), '^', ', '), '|', ' - '), '')
		,DateCreated = CONVERT(VARCHAR, b.DateCreated, 20)
		,IdLogMPSEmail = ISNULL(b.IdLogMPSEmail, 0)
		,SeoURL = CASE 
			WHEN c.IdRecord LIKE '526-l%'
				OR c.IdRecord LIKE '510-l%'
				OR c.IdRecord LIKE '512-l%'
				OR c.IdRecord LIKE '527-l%'
				OR c.IdRecord LIKE '591-l%'
				OR c.IdRecord LIKE '593-l%'
				OR c.IdRecord LIKE '594-l%'
				OR c.IdRecord LIKE '595-l%'
				OR c.IdRecord LIKE '611-l%'
				OR c.IdRecord LIKE '612-l%'
				THEN 'http://www.elliman.com/' + dbo.udf_CRM_GetListing_IdMLS(c.IdRecord)
			ELSE CASE 
					WHEN c.IdRecord LIKE '%-%'
						THEN CASE 
								WHEN ISNUMERIC(LEFT(c.IdRecord, CHARINDEX('-', c.IdRecord) - 1)) = 1
									THEN dbo.udf_CRM_GetListingUrl_IdListing(c.IdRecord, 'url')
								ELSE b.ReferrerUrl
								END
					END
			END
	FROM dbo.[Lead] a
	INNER JOIN dbo.LeadRecordAssociation b ON a.IdLead = b.IdLead
	INNER JOIN dbo.RecordLookup c ON b.IdRecord = c.IdRecord
	INNER JOIN dbo.Contact d ON a.IdContact = d.IdContact
	LEFT JOIN dbo.Cache_ParentAccounts f ON d.IdAccount = f.IdAccount
		AND d.IdAccountGroup = f.IdAccountGroup
	LEFT JOIN dbo.Cache_Agent e ON d.IdAgent = e.IdAgent
		AND d.IdAccount = e.IdAccount
		AND d.IdAccountGroup = e.IdAccountGroup
		AND f.IdWebsite = e.IdWebsite
	LEFT JOIN dbo.Log_LeadRecordAssociationChange g ON b.IdLeadRecordAssociation = g.IdleadrecordAssociation
	WHERE a.IdLead = @IdLead
		AND g.IdleadrecordAssociation IS NULL
	ORDER BY b.DateCreated DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactListings
	TO [crm]