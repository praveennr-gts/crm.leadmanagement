SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMatchingResidentialBuyersResultsFromOtherAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMatchingResidentialBuyersResultsFromOtherAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMatchingResidentialBuyersResultsFromOtherAgents] @IdContact INT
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

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = Idagent
	FROM Contact
	WHERE IdContact = @IdContact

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

	SELECT DISTINCT d.IdAppUser
		,d.FirstName + ' ' + d.LastName AS AgentName
		,a.Idcontact
		,a.DateCreated
	INTO #Matching
	FROM contact a
	INNER JOIN lead b ON a.IdContact = b.IdContact
	INNER JOIN Cache_Agent c ON a.IdAgent = c.IdAgent
	INNER JOIN AppUser d ON c.idagent = d.IdRecord
		AND d.RecordType = 2
	INNER JOIN ContactPreference e ON a.idcontact = e.IdContact
	LEFT JOIN ContactListings f ON a.idcontact = f.Idcontact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 1
		AND a.IdAgent <> @IdAgent
		AND ISNULL(e.Bedrooms, 0) >= @Bedrooms
		AND ISNULL(e.Bathrooms, 0) >= @Bathrooms
		AND ISNULL(e.MinPriceResidential, 0) >= @MinPrice
		AND e.MaxPriceResidential <= @MaxPrice
		--AND 1=CASE WHEN ISNULL(@IdListing,'')='' THEN 1
		--			WHEN f.IdListing=@IdListing THEN 1
		--			ELSE 0 END
		AND 1 = CASE 
			WHEN ISNULL(@Address1, '') = ''
				THEN 1
			WHEN ISNULL(f.Address1, '') = @Address1
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@Address2, '') = ''
				THEN 1
			WHEN ISNULL(f.Address2, '') = @Address2
				THEN 1
			ELSE 0
			END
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

	SELECT IdAppUser
		,AgentName
		,Count(*) AS NumberOfLeads
	INTO #Match1
	FROM #Matching
	GROUP BY IdAppUser
		,AgentName

	SELECT IdAppUser
		,count(*) AS NumberOfNewLeads
	INTO #Match2
	FROM #Matching
	WHERE DateCreated > dateadd(hh, - 24, getdate())
	GROUP BY IdAppUser

	SELECT a.IdAppUser
		,AgentName
		,NumberOfLeads
		,NumberOfNewLeads
	FROM #Match1 a
	LEFT JOIN #Match2 b ON a.IdAppUser = b.IdAppUser
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMatchingResidentialBuyersResultsFromOtherAgents
	TO [crm]