SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_Affinity_Agent_Data_Sync] @IdWebsite INT = NULL
	,@IdAgent VARCHAR(50)
AS
BEGIN
	DECLARE @IdAccountGroup INT = NULL

	SELECT @IdAccountGroup = IdAccountGroup
	FROM Cache_ParentAccounts
	WHERE IdWebsite = @IdWebsite

	UPDATE A
	SET A.FacebookUrl = ISNULL(A.FacebookUrl, D.FacebookUrl)
		,A.TwitterUrl = ISNULL(A.TwitterUrl, D.TwitterUrl)
		,A.LinkedInUrl = ISNULL(A.LinkedInUrl, D.LinkedInUrl)
		,A.InstagramUrl = ISNULL(A.InstagramUrl, D.InstagramUrl)
		,A.ContactEmail = ISNULL(A.ContactEmail, D.PrimaryContactEmail)
		,A.ContactMobile = ISNULL(A.ContactMobile, C.AgentPhonePrimary)
		,A.AgentTitle = ISNULL(A.AgentTitle, C.AgentTitle)
		,A.AgentLogo = ISNULL(A.AgentLogo, D.AgentLogo)
		,A.Bio = ISNULL(A.Bio, D.AgentProfile)
		,A.YoutubeUrl = ISNULL(A.YoutubeUrl, D.YoutubeUrl)
		,A.VimeoUrl = ISNULL(A.VimeoUrl, D.VimeoUrl)
		,A.PinterestUrl = ISNULL(A.PinterestUrl, D.PinterestUrl)
	FROM AppUser A
	INNER JOIN AppUser_Contexts B ON A.IdAppUser = B.IdAppUser
	INNER JOIN Cache_Agent C ON B.IdAgent = C.IdAgent
		AND B.IdAccountGroup = C.IdAccountGroup
	LEFT JOIN Cache_Agent_ContactInfo D ON C.IdAgent = D.IdAgent
		AND D.IdAccountGroup = C.IdAccountGroup
	WHERE B.IdAccountGroup = @IdAccountGroup
		AND B.RecordType = 2
		AND B.IdAgent = ISNULL(@IdAgent, B.IdAgent)

	UPDATE A
	SET A.Address1 = ISNULL(A.Address1, C.AgentAddress1)
		,A.Address2 = ISNULL(A.Address2, C.AgentAddress2)
		,A.Country = ISNULL(A.Country, C.AgentCountry)
		,A.STATE = ISNULL(A.STATE, C.AgentAddressState)
		,A.City = ISNULL(A.City, C.AgentAddressCity)
		,A.Neighborhood = ISNULL(A.Neighborhood, C.AgentAddressNeighborhood)
		,A.Zip = ISNULL(A.Zip, C.AgentAddressZip)
	FROM Appuser_Addresses A
	INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAppUser = B.IdAppUser
	INNER JOIN Cache_Agent C ON B.IdAgent = C.IdAgent
		AND B.IdAccountGroup = C.IdAccountGroup
	WHERE B.IdAccountGroup = @IdAccountGroup
		AND B.IdAgent = ISNULL(@IdAgent, B.IdAgent)

	INSERT INTO Appuser_Addresses (
		IdAppUser
		,Address1
		,Address2
		,Country
		,STATE
		,City
		,Neighborhood
		,Zip
		)
	SELECT A.IdAppUser
		,B.AgentAddress1
		,B.AgentAddress2
		,B.AgentCountry
		,B.AgentAddressState
		,B.AgentAddressCity
		,B.AgentAddressNeighborhood
		,B.AgentAddressZip
	FROM vw_AppUser_AppUserContexts A
	INNER JOIN Cache_Agent B ON A.IdAgent = B.IdAgent
		AND B.IdAccountGroup = A.IdAccountGroup
	LEFT JOIN Appuser_Addresses C ON A.IdAppUser = C.IdAppUser
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND C.IdAppUser IS NULL
		AND (
			ISNULL(B.AgentAddress1, '') <> ''
			OR ISNULL(B.AgentAddress2, '') <> ''
			OR ISNULL(B.AgentCountry, '') <> ''
			OR ISNULL(B.AgentAddressState, '') <> ''
			OR ISNULL(B.AgentAddressCity, '') <> ''
			OR ISNULL(B.AgentAddressNeighborhood, '') <> ''
			OR ISNULL(B.AgentAddressZip, '') <> ''
			)
		AND A.IdAgent = ISNULL(@IdAgent, A.IdAgent)

	UPDATE A
	SET A.OfficePhone = ISNULL(A.OfficePhone, D.AgentPhoneOffice)
		,A.HomePhone = ISNULL(A.HomePhone, D.AgentPhoneHome)
		,A.Fax = ISNULL(A.Fax, D.AgentFax)
	FROM AppUser_Phones A
	INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAppUser = B.IdAppUser
	INNER JOIN Cache_Agent C ON B.IdAgent = C.IdAgent
		AND B.IdAccountGroup = C.IdAccountGroup
	LEFT JOIN Cache_Agent_ContactInfo D ON C.IdAgent = D.IdAgent
		AND C.IdAccountGroup = D.IdAccountGroup
	WHERE B.IdAccountGroup = @IdAccountGroup
		AND B.IdAgent = ISNULL(@IdAgent, B.IdAgent)

	INSERT INTO AppUser_Phones (
		IdAppuser
		,OfficePhone
		,HomePhone
		,Fax
		)
	SELECT A.IdAppUser
		,B.AgentPhoneOffice
		,B.AgentPhoneHome
		,B.AgentFax
	FROM vw_AppUser_AppUserContexts A
	INNER JOIN Cache_Agent_ContactInfo B ON A.IdAgent = B.IdAgent
		AND B.IdAccountGroup = A.IdAccountGroup
	LEFT JOIN Appuser_Addresses C ON A.IdAppUser = C.IdAppUser
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND C.IdAppUser IS NULL
		AND (
			ISNULL(B.AgentPhoneOffice, '') <> ''
			OR ISNULL(B.AgentPhoneHome, '') <> ''
			OR ISNULL(B.AgentFax, '') <> ''
			)
		AND A.IdAgent = ISNULL(@IdAgent, A.IdAgent)

	UPDATE A
	SET A.IdLanguage = ISNULL(A.IdLanguage, C.IdLanguage)
		,A.Title = ISNULL(A.Title, C.Title)
		,A.PreviewImage = ISNULL(A.PreviewImage, C.PreviewImage)
		,A.VideoUrl = ISNULL(A.VideoUrl, C.VideoUrl)
	FROM AppUser_ProfileVideo A
	INNER JOIN vw_AppUser_AppUserContexts B ON A.IdAppUser = B.IdAppUser
	INNER JOIN [dbo].[vw_Agent_Videos] C ON B.IdAgent = C.IdAgent
		AND B.IdAccountGroup = C.IdAccountGroup
		AND A.IdAppUserProfileVideo = C.VideoId
	WHERE B.IdAccountGroup = @IdAccountGroup
		AND B.IdAgent = ISNULL(@IdAgent, B.IdAgent)

	INSERT INTO AppUser_ProfileVideo (
		IdAppuser
		,IdLanguage
		,Title
		,PreviewImage
		,VideoUrl
		)
	SELECT A.IdAppUser
		,B.IdLanguage
		,B.Title
		,B.PreviewImage
		,B.VideoUrl
	FROM vw_AppUser_AppUserContexts A
	INNER JOIN [dbo].[vw_Agent_Videos] B ON A.IdAgent = B.IdAgent
		AND B.IdAccountGroup = A.IdAccountGroup
	LEFT JOIN AppUser_ProfileVideo C ON A.IdAppUser = C.IdAppUser
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND C.IdAppUser IS NULL
		AND ISNULL(B.VideoId, '') <> ''
		AND A.DefaultContext = 1
		AND A.IdAgent = ISNULL(@IdAgent, A.IdAgent)
		
	INSERT INTO AppUser_ProfileInfo (
		IdAppuser
		,ProfileImageUrl
		)
	SELECT A.IdAppUser
		,B.AgentPhoto
	FROM vw_AppUser_AppUserContexts A
	INNER JOIN Cache_Agent B ON A.IdAgent = B.IdAgent
		AND B.IdAccountGroup = A.IdAccountGroup
	LEFT JOIN AppUser_ProfileInfo C ON A.IdAppUser = C.IdAppUser
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND C.IdAppUser IS NULL
		AND ISNULL(B.AgentPhoto, '') <> ''
		AND A.DefaultContext = 1
		AND A.IdAgent = ISNULL(@IdAgent, A.IdAgent)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_Affinity_Agent_Data_Sync
	TO [crm]