SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_GetContactListings] @IdLead INT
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
			ELSE ISNULL(c.Title, '')
			END
		,Channel = ISNULL(c.Channel, '')
		,PropertyLink = CASE 
			WHEN ISNULL(b.ReferrerUrl, '') <> ''
				THEN b.ReferrerUrl
			WHEN ISNULL(b.ReferrerUrl, '') = ''
				THEN c.PropertyLink
			ELSE COALESCE(b.ReferrerUrl, c.PropertyLink, '')
			END
		,-- Change all notification to display origination url
		RecordType = b.RecordType
		,ReferrerUrl = CASE 
			WHEN ISNULL(b.ReferrerUrl, '') <> ''
				THEN b.ReferrerUrl
			WHEN ISNULL(b.ReferrerUrl, '') = ''
				THEN c.PropertyLink
			ELSE COALESCE(b.ReferrerUrl, c.PropertyLink, '')
			END
		,[Message] = REPLACE(b.[Message], '\n', '<br/>') + ISNULL('<br/>Request Appointment: ' + REPLACE(REPLACE(NULLIF(b.RequestDateTime, ''), '^', ', '), '|', ' - '), '')
		,DateCreated = CONVERT(VARCHAR, b.DateCreated, 20)
		,IdLogMPSEmail = ISNULL(b.IdLogMPSEmail, 0)
		,SeoURL = CASE 
			WHEN ISNULL(b.ReferrerUrl, '') <> ''
				THEN b.ReferrerUrl
			WHEN c.IdRecord LIKE '%-%'
				AND ISNUMERIC(LEFT(c.IdRecord, CHARINDEX('-', c.IdRecord) - 1)) = 1
				THEN dbo.udf_CRM_GetListingUrl_IdListing(c.IdRecord, 'url')
			WHEN ISNULL(b.ReferrerUrl, '') = ''
				THEN c.PropertyLink
			ELSE COALESCE(b.ReferrerUrl, c.PropertyLink, '')
			END
		,IdEntryType = ISNULL(b.IdEntryType, 1)
		,PropertyType = ISNULL(b.PropertyType, '')
		,Bedroom = ISNULL(b.Bedroom, '')
		,Bathroom = ISNULL(b.Bathroom, '')
		,ListingPrice = ISNULL(b.ListingPrice, '')
		,Address = ISNULL(c.Address, '')
		,Address1 = ISNULL(B.Address1, '')
		,SqFeetInterior = ISNULL(b.SqFeetInterior,'')
		,SqFootAvgCost = ISNULL(b.SqFootAvgCost,'')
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
		AND b.Message IS NOT NULL
	ORDER BY b.DateCreated DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactListings
	TO [crm]