SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMatchingResidentialBuyerIdsByAgent') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMatchingResidentialBuyerIdsByAgent
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMatchingResidentialBuyerIdsByAgent] @IdContact INT
	,@IdAppUser INT
AS
BEGIN
	DECLARE @Country NVARCHAR(30)
		,@State NVARCHAR(50)
		,@City NVARCHAR(50)
		,@Zip NVARCHAR(20)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(30)
		,@AccountHierarchy VARCHAR(200)

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = IdRecord
		,@AccountHierarchy = AccountHierarchy
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT @Country = Country
		,@State = STATE
		,@City = City
		,@Zip = Zip		
	FROM SellerPreference
	WHERE Idcontact = @IdContact

	SELECT a.IdContact		
	FROM contact a
	INNER JOIN lead g ON a.idcontact = g.IdContact
	LEFT JOIN LeadRecordAssociation f ON g.IdLead = f.IdLead
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (a.IdAccount = @IdAccount OR a.AccountHierarchy LIKE @AccountHierarchy + '%')
		AND a.Active = 1
		AND a.IdAgent = @IdAgent		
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
		AND a.IdContact <> @IdContact
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMatchingResidentialBuyerIdsByAgent
	TO [crm]