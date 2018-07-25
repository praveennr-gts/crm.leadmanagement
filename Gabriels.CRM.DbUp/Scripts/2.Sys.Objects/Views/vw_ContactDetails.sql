SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_ContactDetails') IS NOT NULL
	DROP VIEW vw_ContactDetails
GO

CREATE VIEW [dbo].[vw_ContactDetails]
AS
SELECT Idcontact
	,IdAccountGroup
	,IdAccount
	,IdContactGroup
	,IdParentContact
	,IdAgent
	,NAME
	,ExtraInfo
	,DateCreated
	,Active
	,SubscribedToEmails
	,Consultant
	,Budget
	,IdCompany
	,STUFF((
			SELECT '^' + Con.NAME
			FROM ContactTag CT WITH (NOLOCK)
			INNER JOIN Configuration_Tags con ON CT.IdTag = con.IdTag
			WHERE CT.IdContact = a.IdContact
				AND ISNULL(CT.Active, 1) = 1
				AND ISNULL(CT.Tag, '') <> ''
			FOR XML PATH('')
			), 1, 1, '') AS tag
	,STUFF((
			SELECT '^' + Ce.Email
			FROM ContactEmails Ce WITH (NOLOCK)
			WHERE Ce.IdContact = a.IdContact
				AND ISNULL(ce.Email, '') <> ''
			ORDER BY ce.[Primary] DESC
			FOR XML PATH('')
			), 1, 1, '') AS Email
	,STUFF((
			SELECT '^' + Cp.Phone
			FROM ContactPhones Cp WITH (NOLOCK)
			WHERE Cp.IdContact = a.IdContact
				AND ISNULL(Cp.Phone, '') <> ''
			ORDER BY cp.[Primary] DESC
			FOR XML PATH('')
			), 1, 1, '') AS Phone
FROM contact a WITH (NOLOCK)
WHERE a.active = 1
GO

