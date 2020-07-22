SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMatchingResidentialBuyersIdsFromOtherAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMatchingResidentialBuyersIdsFromOtherAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMatchingResidentialBuyersIdsFromOtherAgents] @IdContact INT
	,@Country NVARCHAR(30) = NULL
	,@State NVARCHAR(50) = NULL
	,@City NVARCHAR(50) = NULL
	,@Zip NVARCHAR(20) = NULL
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(30)

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = Idagent
	FROM Contact
	WHERE IdContact = @IdContact

	SELECT DISTINCT a.Idcontact
	FROM contact a
	INNER JOIN lead b ON a.IdContact = b.IdContact
	INNER JOIN AppUser d ON a.IdAgent = d.IdRecord
		AND d.RecordType = 2
	LEFT JOIN LeadRecordAssociation f ON b.IdLead = f.IdLead
	INNER JOIN Cache_ParentAccounts CP ON CP.IdAccountGroup = a.IdAccountGroup
	LEFT JOIN Configuration_WebsitePrimaryAccount PA ON CP.IdWebsite = PA.IdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			(
				a.IdAccount = @IdAccount
				AND PA.IdWebsite IS NOT NULL
				)
			OR PA.IdWebsite IS NULL
			)
		AND a.Active = 1
		AND a.IdAgent <> @IdAgent
		AND 1 = CASE 
			WHEN ISNULL(@Country, '') = ''
				THEN 1
			WHEN ISNULL(f.Country, '') = @Country
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@State, '') = ''
				THEN 1
			WHEN ISNULL(f.STATE, '') = @State
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@City, '') = ''
				THEN 1
			WHEN ISNULL(f.City, '') = @City
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@Zip, '') = ''
				THEN 1
			WHEN ISNULL(f.Zip, '') = @Zip
				THEN 1
			ELSE 0
			END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMatchingResidentialBuyersIdsFromOtherAgents
	TO [crm]