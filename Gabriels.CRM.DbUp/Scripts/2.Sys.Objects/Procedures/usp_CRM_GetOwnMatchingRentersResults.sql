SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetOwnMatchingRentersResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetOwnMatchingRentersResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetOwnMatchingRentersResults] @IdContact INT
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
		,@IdWebsite INT
		,@IdWebsite_Status INT = 0

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = IdAgent
	FROM Contact WITH(NOLOCK)
	WHERE IdContact = @IdContact
	
	
	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		
	IF EXISTS (
		SELECT TOP 1 1
		FROM dbo.Configuration_LeadStatus WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite
		)
	SET @IdWebsite_Status = @IdWebsite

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
	FROM LandlordPreference
	WHERE Idcontact = @IdContact

	SELECT DISTINCT a.IdContact
		,a.Name
		,h.Name AS LeadStatusName
		,i.Name AS LeadTypeName
		,(CASE WHEN CHARINDEX(ISNULL(@Address1, ''), ISNULL(e.Address1, '')) > 0 THEN 1 ELSE 0 END) AS MatchType
	FROM Contact a WITH(NOLOCK)
	INNER JOIN RenterPreference e WITH(NOLOCK) ON a.idcontact = e.IdContact
	INNER JOIN Lead g WITH(NOLOCK) ON a.idcontact = g.IdContact
	INNER JOIN Configuration_LeadStatus h WITH(NOLOCK) ON g.IdLeadStatus = h.IdLeadStatus AND h.IdWebsite = @IdWebsite_Status
	INNER JOIN LeadType i WITH(NOLOCK) ON g.IdLeadType = i.IdLeadType
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 1
		AND a.IdAgent = @IdAgent
		AND ISNULL(e.Bedrooms, 0) <= @Bedrooms
		AND ISNULL(e.Bathrooms, 0) <= @Bathrooms
		AND (e.MinPrice IS NULL OR e.MaxPrice IS NULL OR (e.MinPrice <= @MaxPrice AND e.MaxPrice >= @MinPrice))
		AND 1 = CASE 
			WHEN ISNULL(@Country, '') = ''
				THEN 1
			WHEN ISNULL(e.Country, '') = @Country
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@State, '') = ''
				THEN 1
			WHEN ISNULL(e.STATE, '') = @State
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@City, '') = ''
				THEN 1
			WHEN ISNULL(e.City, '') = @City
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@Zip, '') = ''
				THEN 1
			WHEN ISNULL(e.Zip, '') = @Zip
				THEN 1
			ELSE 0
			END
		AND a.IdContact <> @IdContact
	ORDER BY MatchType DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetOwnMatchingRentersResults
	TO [crm]