SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_Saved_Searches_Listings_Notification]
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @BCCAddress VARCHAR(4000) = 'praveen@gabriels.net,ragul@gabriels.net,vinoth@gabriels.net,ramkumar@gabriels.net'
		,@IdSMTP INT = 159

	CREATE TABLE #Queue_Email (
		ToAddress VARCHAR(4000)
		,Subject VARCHAR(200)
		,Body VARCHAR(MAX)
		,FromAddress VARCHAR(4000)
		)

	INSERT INTO Archive_Saved_Searches_Listings (
		Id
		,IdClient
		,EntryType
		,Channel
		,IdUser
		,CallString
		,Title
		,IdWebsite
		)
	SELECT Id
		,IdClient
		,EntryType
		,Channel
		,IdUser
		,CallString
		,Title
		,IdWebsite
	FROM Saved_Searches_Listings

	TRUNCATE TABLE Saved_Searches_Listings

	INSERT INTO Saved_Searches_Listings (
		Id
		,IdClient
		,EntryType
		,Channel
		,IdUser
		,CallString
		,Title
		,IdWebsite
		)
	SELECT VW.Id
		,VW.IdClient
		,VW.EntryType
		,VW.Channel
		,VW.IdUser
		,VW.CallString
		,VW.Title
		,VW.IdWebsite
	FROM vw_Personalization_Saved_Searches_Listings VW
	LEFT JOIN Archive_Saved_Searches_Listings AR ON VW.Id = AR.Id
	WHERE AR.Id IS NULL

	INSERT INTO #Queue_Email (
		ToAddress
		,Subject
		,Body
		,FromAddress
		)
	SELECT ISNULL(NULLIF(AU.ContactEmail,''), AU.Email)
		,REPLACE(ET.Subject, '{{ContactName}}', ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, ''))
		,REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(ET.Body, '{{ContactName}}', ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '')), '{{ContactURL}}', 'http://' + CU.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, C.IdContact)), '{{ListingURL}}', 'http://' + CU.WebsiteUrl + '/ListingDetail/' + S.CallString), '{{Title}}', S.Title), '{{TemplateHeaderLogo}}', CF.TemplateHeaderLogo)
		,ET.DefaultFrom
	FROM Saved_Searches_Listings S
	INNER JOIN Configuration_SavedSearchesListings_Notifications CN ON S.IdWebsite = CN.IdWebsite
		AND CN.IsEnabled = 1
	INNER JOIN Lead L WITH (NOLOCK) ON S.IdUser = L.IdUser
	INNER JOIN Contact C WITH (NOLOCK) ON L.IdContact = C.IdContact
	INNER JOIN [vw_AppUser_AppUserContexts] AU WITH (NOLOCK) ON C.Idagent = AU.IdAgent
		AND C.IdAccountGroup = AU.IdAccountGroup
	LEFT JOIN Configuration_SavedSearchesListings_Notifications_DeactivateUser CNA ON AU.IdAppuser = CNA.IdAppuser AND AU.IdAgent = CNA.IdAgent
	LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation CU WITH (NOLOCK) ON CU.IdAccountGroup = C.IdAccountGroup
		AND (
			CU.IdAccount = C.IdAccount
			OR CU.IdAccount = 0
			)
	LEFT JOIN EmailTemplate ET WITH (NOLOCK) ON ET.Name = 'Saved New Listing Notification'
	AND ET.Active = 'Y'
	AND 
		(
			ET.IdAccountGroup = C.IdAccountGroup
			AND (
				ET.IdAccount = C.IdAccount
				OR ET.IdAccount = 0
				)
			)
	LEFT JOIN Configuration_Feature CF ON CF.IdAccountGroup = C.IdAccountGroup
		AND (
			CF.IdAccount = C.IdAccount
			OR CF.IdAccount = 0
			)
	WHERE ISNULL(C.IdAgent, '') <> ''
		AND C.Active = 1
		AND AU.Active = 'Y'
		AND S.EntryType = 'Listing'
		AND CNA.IdAgent IS NULL

	INSERT INTO #Queue_Email (
		ToAddress
		,Subject
		,Body
		,FromAddress
		)
	SELECT ISNULL(NULLIF(AU.ContactEmail,''), AU.Email)
		,REPLACE(ET.Subject, '{{ContactName}}', ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, ''))
		,REPLACE(REPLACE(REPLACE(ET.Body, '{{ContactName}}', ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '')), '{{ContactURL}}', 'http://' + CU.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, C.IdContact)), '{{TemplateHeaderLogo}}', CF.TemplateHeaderLogo)
		,ET.DefaultFrom
	FROM Saved_Searches_Listings S
	INNER JOIN Configuration_SavedSearchesListings_Notifications CN ON S.IdWebsite = CN.IdWebsite
		AND CN.IsEnabled = 1
	INNER JOIN Lead L WITH (NOLOCK) ON S.IdUser = L.IdUser
	INNER JOIN Contact C WITH (NOLOCK) ON L.IdContact = C.IdContact
	INNER JOIN [vw_AppUser_AppUserContexts] AU WITH (NOLOCK) ON C.Idagent = AU.IdAgent
		AND C.IdAccountGroup = AU.IdAccountGroup AND AU.DefaultContext = 1
	LEFT JOIN Configuration_SavedSearchesListings_Notifications_DeactivateUser CNA ON AU.IdAppuser = CNA.IdAppuser AND AU.IdAgent = CNA.IdAgent
	LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation CU WITH (NOLOCK) ON CU.IdAccountGroup = C.IdAccountGroup
		AND (
			CU.IdAccount = C.IdAccount
			OR CU.IdAccount = 0
			)
	LEFT JOIN EmailTemplate ET WITH (NOLOCK) ON ET.Name = 'Saved New Listing Search Notification'
	AND ET.Active = 'Y'
		AND 
		(
			ET.IdAccountGroup = C.IdAccountGroup
			AND (
				ET.IdAccount = C.IdAccount
				OR ET.IdAccount = 0
				)
			)
	LEFT JOIN Configuration_Feature CF ON CF.IdAccountGroup = C.IdAccountGroup
		AND (
			CF.IdAccount = C.IdAccount
			OR CF.IdAccount = 0
			)
	WHERE ISNULL(C.IdAgent, '') <> ''
		AND C.Active = 1
		AND AU.Active = 'Y'
		AND S.EntryType = 'Search'
		AND CNA.IdAgent IS NULL

	IF EXISTS (
			SELECT TOP 1 1
			FROM #Queue_Email
			)
	BEGIN
		INSERT INTO Queue_Email (
			FromAddress
			,ReplyToAddress
			,ToAddress
			,CCAddress
			,BCCAddress
			,[Subject]
			,Body
			,Headers
			,Attachments
			,DateCreated
			,IdSMTPConfig
			)
		SELECT FromAddress
			,''
			,ToAddress
			,''
			,@BCCAddress
			,Subject
			,Body
			,''
			,''
			,GETDATE()
			,@IdSMTP
		FROM #Queue_Email
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_Saved_Searches_Listings_Notification
	TO [crm]