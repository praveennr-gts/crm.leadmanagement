SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMatchingResidentialBuyersByAgent') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMatchingResidentialBuyersByAgent
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMatchingResidentialBuyersByAgent] @IdContact INT
	,@IdAppUser INT
AS
BEGIN
	DECLARE @IdListing NVARCHAR(25)
		,@Address1 NVARCHAR(150)
		,@Address2 NVARCHAR(150)
		,@Country NVARCHAR(30)
		,@State NVARCHAR(50)
		,@City NVARCHAR(50)
		,@Zip NVARCHAR(20)
		,@Bedrooms INT
		,@Bathrooms INT
		,@MinPrice DECIMAL(18, 0)
		,@MaxPrice DECIMAL(18, 0)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(30)

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = IdRecord
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT @IdListing = IdListing
		,@Address1 = Address1
		,@Address2 = Address2
		,@Country = Country
		,@State = STATE
		,@City = City
		,@Zip = Zip
		,@Bedrooms = ISNULl(Bedrooms, 0)
		,@Bathrooms = ISNULL(Bathrooms, 0)
		,@MinPrice = ISNULL(MinPrice, 0)
		,@MaxPrice = ISNULL(MaxPrice, 0)
	FROM SellerPreference
	WHERE Idcontact = @IdContact

	SELECT a.IdContact
		,a.NAME
		,h.Email
		,dbo.[udf_CRM_GetContactBuyersRank](a.IdContact, NULL) AS 'Rank'
	FROM contact a
	INNER JOIN ContactPreference e ON a.idcontact = e.IdContact
	INNER JOIN lead g ON a.idcontact = g.IdContact
	LEFT JOIN ContactEmails h ON a.IdContact = h.IdContact
		AND h.[Primary] = 1
	LEFT JOIN LeadRecordAssociation f ON g.IdLead = f.IdLead
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 1
		AND a.IdAgent = @IdAgent
		AND ISNULL(e.Bedrooms, 0) <= @Bedrooms
		AND ISNULL(e.Bathrooms, 0) <= @Bathrooms
		AND (
			e.MinPriceResidential IS NULL
			OR e.MaxPriceResidential IS NULL
			OR (
				e.MinPriceResidential <= @MaxPrice
				AND e.MaxPriceResidential >= @MinPrice
				)
			)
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
	ON [dbo].usp_CRM_GetMatchingResidentialBuyersByAgent
	TO [crm]