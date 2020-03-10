SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('dbo.vw_ListingAlertSummaryReport') IS NOT NULL
	DROP VIEW [dbo].[vw_ListingAlertSummaryReport]
GO

IF OBJECT_ID('ext.vw_ListingAlertSummaryReport') IS NOT NULL
	DROP VIEW [ext].[vw_ListingAlertSummaryReport]
GO


CREATE VIEW [ext].[vw_ListingAlertSummaryReport]
--WITH SCHEMABINDING
AS
    SELECT  
		ISNULL(b.Firstname,'')+' '+ISNULL(b.LastName,'') AS [Lead Name],b.Email AS [Lead Email],
		a.DateCreated AS [Mail Created Date],
		'<a href="/CampaignDetail/'+CONVERT(VARCHAR(20),a.IdCampaign)+'">'+c.name+'</a>' AS [Campaign Name],
		a.IdContact,
		'Email Status'=CASE
							WHEN a.validationstatus='-1' THEN 'Unsubcribed'
							WHEN a.validationstatus='0' THEN 'Unread'
							WHEN a.validationstatus='1' THEN '<font color="#c9922f">Read</font>'
							WHEN a.validationstatus='10' THEN '<font color="#82b346">Click Through</font>'
						END,
		b.IdAgent as [IdAgent]				
FROM dbo.CampaignEmail a WITH(NOLOCK)
			INNER JOIN dbo.Campaign c WITH(NOLOCK)
				ON a.IdCampaign = c.IdCampaign
				INNER JOIN Contact b WITH(NOLOCK)
				ON a.IdContact = b.IdContact
WHERE  c.IdCampaignType=10
	AND C.Active = 'Y'
	AND a.IdCampaign<>0
	AND ValidationStatus <> -100
	AND b.IdAccountGroup = 10
	AND b.IdAccount = 724

GO


