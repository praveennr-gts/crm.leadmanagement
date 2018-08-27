SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMatchingResidentialBuyersByAgent') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMatchingResidentialBuyersByAgent
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMatchingResidentialBuyersByAgent] @IdAppUser INT
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(30)

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = IdRecord
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT a.Idcontact
		,a.Name
		,h.Email
	FROM contact a
	INNER JOIN ContactPreference e ON a.idcontact = e.IdContact
	INNER JOIN lead g ON a.idcontact = g.IdContact
	LEFT JOIN ContactEmails h ON a.IdContact = h.IdContact
		AND h.[Primary] = 1
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 1
		AND a.IdAgent = @IdAgent
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMatchingResidentialBuyersByAgent
	TO [crm]