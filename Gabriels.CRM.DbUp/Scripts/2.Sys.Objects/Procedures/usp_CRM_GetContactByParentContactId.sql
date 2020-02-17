SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactByParentContactId') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactByParentContactId
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactByParentContactId] @IdParentContact INT
AS
BEGIN
	--08/21/15: Adjust DateCreated with UTC offset for display
	SELECT IdContact = a.IdContact
		,IdAgent = a.IdAgent
		,IdAccount = a.IdAccount
		,IdAccountGroup = a.IdAccountGroup		
		,FirstName = a.Firstname
		,LastName = a.LastName
		,Email = ce.Email
		,Phone = cp.Phone
		,Title = a.Title
		,ExtraInfo = a.ExtraInfo
		,Tag = STUFF((
				SELECT ',' + Con.NAME
				FROM ContactTag CT
				INNER JOIN Configuration_Tags con ON CT.IdTag = con.IdTag
				WHERE CT.IdContact = a.IdContact
					AND ISNULL(CT.Active, 1) = 1
				FOR XML PATH('')
				), 1, 1, '')
		,DateCreated = a.DateCreated
		,Active = a.Active
		,IdEmailPreference = a.SubscribedToEmails
	FROM dbo.Contact a
	LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp ON a.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	WHERE a.IdParentContact = @IdParentContact
		AND a.Active = 1
	ORDER BY ISNULL(a.FirstName,'')+' '+ISNULL(a.LastName,'')
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactByParentContactId
	TO [crm]
