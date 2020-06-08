SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_Saved_Searches_Listings_Notification') IS NOT NULL
	DROP PROCEDURE usp_CRM_Saved_Searches_Listings_Notification
GO

CREATE PROCEDURE [dbo].[usp_CRM_Saved_Searches_Listings_Notification]
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Body VARCHAR(MAX)
		,@FromAddress VARCHAR(4000) = 'Elliman studio <crm@elliman.com>'
		,@ToAddress VARCHAR(4000)
		,@CCAddress VARCHAR(4000) = 'praveen@gabriels.net,ragul@gabriels.net,vinoth@gabriels.net,ramkumar@gabriels.net'
		,@Subject VARCHAR(200)
		,@IdSMTP INT = 100

	CREATE TABLE #Queue_Email (
		ToAddress VARCHAR(4000)
		,Subject VARCHAR(200)
		,Body VARCHAR(MAX)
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
		)
	SELECT ISNULL(AU.ContactEmail, AU.Email)
		,ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '') + ' Has Saved a New Listing'
		,
		'<table align="center" border="0" cellpadding="0" cellspacing="0" style="background-color: #ebebeb;" width="100%">
   <tbody>
      <tr>
         <td style="padding: 32px;" valign="top" width="600">
            <table align="center" border="0" cellpadding="0" cellspacing="0" height="100%" style="background-color: #FFFFFF;border-radius: 8px 8px 8px 8px;" width="600">
               <tbody>
                  <tr>
                     <td valign="top">
                        <table align="center" border="0" cellpadding="0" cellspacing="0" width="500">
                           <tbody>
                              <tr>
                                 <td align="center" style="padding: 16px;" valign="top"><a href="#" target="_blank"><img align="center" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/dark/elliman.png" width="350" /> </a></td>
                              </tr>
                              <tr>
                                 <td align="center" valign="top">
                                    <table border="0" cellpadding="0" cellspacing="0" width="500">
                                       <tbody>
                                          <tr>
                                             <td style="border-bottom: 1px solid #4A7EBB;" valign="top"></td>
                                          </tr>
                                       </tbody>
                                    </table>
                                 </td>
                              </tr>
                           </tbody>
                        </table>
                     </td>
                  </tr>
                  <tr>
                     <td style="padding: 16px 100px;" valign="top">
                        <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                           <tbody>
                              <tr>
                                 <td style="font-family: Arial, Helvetica, sans-serif;font-size: 16px;line-height: 22px;text-align: left;padding-bottom: 35px;color:#000000;" valign="top"><a href="http://' 
		+ CU.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, C.IdContact) + '">' + ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '') + '</a> has saved the following new listing(s) <a href="http://' + WU.WebsiteUrl + '/id/' + S.CallString + '"> http://' + WU.WebsiteUrl + '/id/' + S.CallString + '</a>.</td>
                              </tr>
                           </tbody>
                        </table>
                     </td>
                  </tr>
               </tbody>
            </table>
         </td>
      </tr>
   </tbody>
</table>'
	FROM Saved_Searches_Listings S
	INNER JOIN Configuration_SavedSearchesListings_Notifications CN ON S.IdWebsite = CN.IdWebsite
		AND CN.IsEnabled = 1
	INNER JOIN Lead L WITH (NOLOCK) ON S.IdUser = L.IdUser
	INNER JOIN Contact C WITH (NOLOCK) ON L.IdContact = C.IdContact
	INNER JOIN Appuser AU WITH (NOLOCK) ON C.Idagent = AU.IdRecord
		AND C.IdAccountGroup = AU.IdAccountGroup
	LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation CU WITH (NOLOCK) ON CU.IdAccountGroup = C.IdAccountGroup
		AND (
			CU.IdAccount = C.IdAccount
			OR CU.IdAccount = 0
			)
	LEFT JOIN [ext].[vw_CMS_WebsiteURLsPerId] WU ON S.IdWebsite = WU.IdWebsite
		AND WU.IsDefault = 1
	WHERE ISNULL(C.IdAgent, '') <> ''
		AND C.Active = 1
		AND AU.Active = 'Y'
		AND S.EntryType = 'Listing'

	INSERT INTO #Queue_Email (
		ToAddress
		,Subject
		,Body
		)
	SELECT ISNULL(AU.ContactEmail, AU.Email)
		,ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '') + ' Has Saved a New Search'
		,
		'<table align="center" border="0" cellpadding="0" cellspacing="0" style="background-color: #ebebeb;" width="100%">
   <tbody>
      <tr>
         <td style="padding: 32px;" valign="top" width="600">
            <table align="center" border="0" cellpadding="0" cellspacing="0" height="100%" style="background-color: #FFFFFF;border-radius: 8px 8px 8px 8px;" width="600">
               <tbody>
                  <tr>
                     <td valign="top">
                        <table align="center" border="0" cellpadding="0" cellspacing="0" width="500">
                           <tbody>
                              <tr>
                                 <td align="center" style="padding: 16px;" valign="top"><a href="#" target="_blank"><img align="center" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/dark/elliman.png" width="350" /> </a></td>
                              </tr>
                              <tr>
                                 <td align="center" valign="top">
                                    <table border="0" cellpadding="0" cellspacing="0" width="500">
                                       <tbody>
                                          <tr>
                                             <td style="border-bottom: 1px solid #4A7EBB;" valign="top"></td>
                                          </tr>
                                       </tbody>
                                    </table>
                                 </td>
                              </tr>
                           </tbody>
                        </table>
                     </td>
                  </tr>
                  <tr>
                     <td style="padding: 16px 100px;" valign="top">
                        <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                           <tbody>
                              <tr>
                                 <td style="font-family: Arial, Helvetica, sans-serif;font-size: 16px;line-height: 22px;text-align: left;padding-bottom: 35px;color:#000000;" valign="top"><a href="http://' 
		+ CU.WebsiteUrl + '/ContactDetail/' + CONVERT(VARCHAR, C.IdContact) + '">' + ISNULL(C.FirstName, '') + ' ' + ISNULL(C.LastName, '') + '</a> has saved a new search.</td>
                              </tr>
                           </tbody>
                        </table>
                     </td>
                  </tr>
               </tbody>
            </table>
         </td>
      </tr>
   </tbody>
</table>'
	FROM Saved_Searches_Listings S
	INNER JOIN Configuration_SavedSearchesListings_Notifications CN ON S.IdWebsite = CN.IdWebsite
		AND CN.IsEnabled = 1
	INNER JOIN Lead L WITH (NOLOCK) ON S.IdUser = L.IdUser
	INNER JOIN Contact C WITH (NOLOCK) ON L.IdContact = C.IdContact
	INNER JOIN Appuser AU WITH (NOLOCK) ON C.Idagent = AU.IdRecord
		AND C.IdAccountGroup = AU.IdAccountGroup
	LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation CU WITH (NOLOCK) ON CU.IdAccountGroup = C.IdAccountGroup
		AND (
			CU.IdAccount = C.IdAccount
			OR CU.IdAccount = 0
			)
	LEFT JOIN [ext].[vw_CMS_WebsiteURLsPerId] WU ON S.IdWebsite = WU.IdWebsite
		AND WU.IsDefault = 1
	WHERE ISNULL(C.IdAgent, '') <> ''
		AND C.Active = 1
		AND AU.Active = 'Y'
		AND S.EntryType = 'Search'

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
		SELECT @FromAddress
			,''
			,ToAddress
			,''
			,@CCAddress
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