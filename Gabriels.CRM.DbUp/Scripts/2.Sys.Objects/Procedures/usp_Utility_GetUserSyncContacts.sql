SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetUserSyncContacts') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetUserSyncContacts
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetUserSyncContacts] @AuthenticationToken VARCHAR(200) = NULL
	,@LastSyncTimeStamp DATETIME = NULL
AS
BEGIN
	SELECT a.IdAgent
		,a.IdAccount
		,a.IdAccountGroup
		,a.IdContact
		,ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '') AS Name
		,ce.Email
		,cp.Phone
		,a.Active
		,CONVERT(VARCHAR, a.DateCreated, 20) AS DateCreated
		,ISNULL(ces.ExternalSyncId, '') AS ExternalSyncId
		,ISNULL(a.DateModified, '') AS DateModified
	FROM dbo.Contact a WITH (NOLOCK)
	LEFT JOIN ContactEmails ce WITH (NOLOCK) ON a.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp WITH (NOLOCK) ON a.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	LEFT JOIN Contact_ExternalSync ces WITH (NOLOCK) ON a.IdContact = ces.IdContact
		AND ces.SyncProviderType = 2
	INNER JOIN dbo.vw_AppUser_AppUserContexts au WITH (NOLOCK) ON a.IdAccountGroup = au.IdAccountGroup
		AND (
			(
				au.IdAgent = a.IdAgent
				AND au.RecordType = 2
				)
			OR (
				au.RecordType = 3
				AND ISNULL(a.IdAgent, '') = ''
				)
			)
		AND a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](au.IdAccountGroup, au.IdAccount)
		AND au.DefaultContext = 1
	INNER JOIN dbo.AppUser_GoogleSync ag WITH (NOLOCK) ON au.IdAppUser = ag.IdAppUser
	WHERE ag.GoogleSyncEnabled = 1
	    AND a.Active = 1
		AND ag.GoogleSyncIdContactFolder <> ''
		AND au.AuthenticationToken = ISNULL(@AuthenticationToken, au.AuthenticationToken)
		AND ag.EnableContactSync = 1
		AND (
			ISNULL(a.DateModified, '') > @LastSyncTimeStamp
			OR @LastSyncTimeStamp IS NULL
			)
ENDSET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetUserSyncContacts') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetUserSyncContacts
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetUserSyncContacts] @AuthenticationToken VARCHAR(200) = NULL
	,@LastSyncTimeStamp DATETIME = NULL
AS
BEGIN
	SELECT a.IdAgent
		,a.IdAccount
		,a.IdAccountGroup
		,a.IdContact
		,ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '') AS Name
		,ce.Email
		,cp.Phone
		,a.Active
		,CONVERT(VARCHAR, a.DateCreated, 20) AS DateCreated
		,ISNULL(ces.ExternalSyncId, '') AS ExternalSyncId
		,ISNULL(a.DateModified, '') AS DateModified
	FROM dbo.Contact a WITH (NOLOCK)
	LEFT JOIN ContactEmails ce WITH (NOLOCK) ON a.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp WITH (NOLOCK) ON a.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	LEFT JOIN Contact_ExternalSync ces WITH (NOLOCK) ON a.IdContact = ces.IdContact
		AND ces.SyncProviderType = 2
	INNER JOIN dbo.vw_AppUser_AppUserContexts au WITH (NOLOCK) ON a.IdAccountGroup = au.IdAccountGroup
		AND (
			(
				au.IdAgent = a.IdAgent
				AND au.RecordType = 2
				)
			OR (
				au.RecordType = 3
				AND ISNULL(a.IdAgent, '') = ''
				)
			)
		AND a.IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](au.IdAccountGroup, au.IdAccount)
		AND au.DefaultContext = 1
	INNER JOIN dbo.AppUser_GoogleSync ag WITH (NOLOCK) ON au.IdAppUser = ag.IdAppUser
	WHERE ag.GoogleSyncEnabled = 1
	    AND a.Active = 1
		AND ag.GoogleSyncIdContactFolder <> ''
		AND au.AuthenticationToken = ISNULL(@AuthenticationToken, au.AuthenticationToken)
		AND ag.EnableContactSync = 1
		AND (
			ISNULL(a.DateModified, '') > @LastSyncTimeStamp
			OR @LastSyncTimeStamp IS NULL
			)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetUserSyncContacts
	TO [crm]
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetUserSyncContacts
	TO [crm]