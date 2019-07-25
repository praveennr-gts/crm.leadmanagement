SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMatchingRentersByAgent') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMatchingRentersByAgent
GO

--CREATE PROCEDURE [dbo].[usp_CRM_GetMatchingRentersByAgent] @IdContact INT,@IdAppUser INT
--AS
--BEGIN
--	DECLARE @IdListing NVARCHAR(25)
--		,@Address1 NVARCHAR(150)
--		,@Address2 NVARCHAR(150)
--		,@Country NVARCHAR(30)
--		,@State NVARCHAR(50)
--		,@City NVARCHAR(50)
--		,@Zip NVARCHAR(20)
--		,@Bedrooms INT
--		,@Bathrooms INT
--		,@MinPrice DECIMAL(18, 0)
--		,@MaxPrice DECIMAL(18, 0)
--		,@IdAccount INT
--		,@IdAccountGroup INT
--		,@IdAgent VARCHAR(30)

--	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
--		,@IdAccountGroup = IdAccountGroup
--		,@IdAgent = IdRecord
--	FROM AppUser
--	WHERE IdAppUser = @IdAppUser

--	SELECT @IdListing = IdListing
--		,@Address1 = Address1
--		,@Address2 = Address2
--		,@Country = Country
--		,@State = STATE
--		,@City = City
--		,@Zip = Zip
--		,@Bedrooms = ISNULl(Bedrooms, 0)
--		,@Bathrooms = ISNULL(Bathrooms, 0)
--		,@MinPrice = ISNULL(MinPrice, 0)
--		,@MaxPrice = ISNULL(MaxPrice, 0)
--	FROM LandlordPreference
--	WHERE Idcontact = @IdContact

--	SELECT a.IdContact
--		,a.Name
--		,h.Email
--	FROM contact a
--	INNER JOIN RenterPreference e ON a.idcontact = e.IdContact
--	inner JOIN lead g ON a.idcontact = g.IdContact
--	LEFT JOIN ContactEmails h ON a.IdContact = h.IdContact
--		AND h.[Primary] = 1
--	WHERE a.IdAccountGroup = @IdAccountGroup
--		AND a.IdAccount = @IdAccount
--		AND a.Active = 1
--		AND a.IdAgent = @IdAgent
--		AND ISNULL(e.Bedrooms, 0) <= @Bedrooms
--		AND ISNULL(e.Bathrooms, 0) <= @Bathrooms
--		AND (e.MinPrice IS NULL OR e.MaxPrice IS NULL OR (e.MinPrice <= @MaxPrice AND e.MaxPrice >= @MinPrice))
--		AND 1 = CASE 
--			WHEN ISNULL(@Country, '') = ''
--				THEN 1
--			WHEN ISNULL(e.Country, '') = @Country
--				THEN 1
--			ELSE 0
--			END
--		AND 1 = CASE 
--			WHEN ISNULL(@State, '') = ''
--				THEN 1
--			WHEN ISNULL(e.STATE, '') = @State
--				THEN 1
--			ELSE 0
--			END
--		AND 1 = CASE 
--			WHEN ISNULL(@City, '') = ''
--				THEN 1
--			WHEN ISNULL(e.City, '') = @City
--				THEN 1
--			ELSE 0
--			END
--		AND 1 = CASE 
--			WHEN ISNULL(@Zip, '') = ''
--				THEN 1
--			WHEN ISNULL(e.Zip, '') = @Zip
--				THEN 1
--			ELSE 0
--			END
--		AND a.IdContact<>@IdContact
--END

--Go
--GRANT EXEC
--	ON [dbo].usp_CRM_GetMatchingRentersByAgent
--	TO [crm]