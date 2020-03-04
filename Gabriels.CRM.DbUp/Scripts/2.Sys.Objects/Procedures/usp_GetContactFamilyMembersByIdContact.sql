SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetContactFamilyMembersByIdContact') IS NOT NULL
	DROP PROCEDURE usp_GetContactFamilyMembersByIdContact
GO

CREATE PROCEDURE [dbo].[usp_GetContactFamilyMembersByIdContact] @IdContact INT
AS
BEGIN
	SELECT a.IdContact
		,b.IdLead
		,IdContactFamilyMember
		,FirstName
		,LastName
		,IdContactRelationshipType
		,Birthday
		,Notes
		,IdContactConverted
		,STUFF((
				SELECT '^' + convert(VARCHAR, CT.IdContactType)
				FROM ContactTypes CT
				WHERE CT.IdContact = a.IdContactConverted
				FOR XML PATH('')
				), 1, 1, '') AS ContactTypes
		,Email
	FROM ContactFamilyMembers a
	LEFT JOIN Lead b ON a.IdContact = b.IdContact
	WHERE a.Idcontact = @IdContact
	ORDER BY ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '')
END
GO

GRANT EXEC
	ON [dbo].usp_GetContactFamilyMembersByIdContact
	TO [crm]