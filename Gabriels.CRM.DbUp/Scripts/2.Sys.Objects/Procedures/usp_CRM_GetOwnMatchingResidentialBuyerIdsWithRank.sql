SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetOwnMatchingResidentialBuyerIdsWithRank') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetOwnMatchingResidentialBuyerIdsWithRank
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetOwnMatchingResidentialBuyerIdsWithRank] @IdContact INT
AS
BEGIN
	DECLARE @Address1 NVARCHAR(150)
		,@Address2 NVARCHAR(150)
		,@Country NVARCHAR(30)
		,@State NVARCHAR(50)
		,@City NVARCHAR(50)
		,@Zip NVARCHAR(20)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(30)

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = IdAgent
	FROM Contact
	WHERE IdContact = @IdContact

	SELECT @Address1 = Address1
		,@Address2 = Address2
		,@Country = Country
		,@State = STATE
		,@City = City
		,@Zip = Zip		
	FROM SellerPreference
	WHERE Idcontact = @IdContact

	SELECT DISTINCT a.IdContact
				,dbo.[udf_CRM_GetContactBuyersRank](a.IdContact, NULL) AS 'Rank'
	FROM contact a
	INNER JOIN ContactPreference e ON a.idcontact = e.IdContact
	INNER JOIN lead g ON a.idcontact = g.IdContact	
	LEFT JOIN LeadRecordAssociation f ON g.IdLead = f.IdLead
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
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
	ON [dbo].usp_CRM_GetOwnMatchingResidentialBuyerIdsWithRank
	TO [crm]