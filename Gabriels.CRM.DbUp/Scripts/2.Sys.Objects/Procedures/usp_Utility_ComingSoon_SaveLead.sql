SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ComingSoon_SaveLead') IS NOT NULL
	DROP PROCEDURE usp_Utility_ComingSoon_SaveLead
GO

CREATE PROCEDURE [dbo].[usp_Utility_ComingSoon_SaveLead] @IdPocketListing INT
	,@Name NVARCHAR(100) = NULL
	,@Email VARCHAR(20) = NULL
	,@Phone NVARCHAR(100) = NULL
	,@Message NVARCHAR(MAX) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdRecord NVARCHAR(50)
		,@IdAgent VARCHAR(30)
		,@Channel VARCHAR(50) = ''
		,@PropertyLink VARCHAR(4000) = ''
		,@Idlead INT
		,@IdContact INT
		,@Title VARCHAR(200)
		,@Address VARCHAR(200)
		,@IdContactType INT
		,@IdAppuser INT

	SELECT @IdWebsite = b.IdWebsite
		,@IdAccount = a.IdAccount
		,@IdAccountGroup = a.IdAccountGroup
		,@IdRecord = Convert(VARCHAR, b.IdWebsite) + '-l-' + Convert(VARCHAR, a.IdAccount) + '-' + Convert(VARCHAR, @IdPocketListing)
		,@IdAgent = a.IdAgent
		,@Channel = a.Channel
		,@PropertyLink = c.WebsiteUrl
		,@Title = a.Title
		,@Address = a.Address
	FROM Listing_PocketListing a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdPocketListing = @IdPocketListing
	INNER JOIN Listing_PropertyWebsite_ComingSoon c ON a.IdPocketListing = c.IdPocketListing

	SELECT @Name = Left(@Email, charindex('@', @Email) - 1)

	SET @IdAppuser = (SELECT IdAppuser FROM AppUser_Contexts WHERE IdAgent = @IdAgent)

	IF ISNULL(@Email, '') <> ''
	BEGIN
		SELECT @IdLead = IdLead
		FROM dbo.Lead a --WITH(NOLOCK)
		INNER JOIN dbo.Contact ct --WITH(NOLOCK)
			ON a.IdContact = ct.IdContact
		LEFT JOIN ContactEmails cee ON ct.IdContact = cee.Idcontact
			AND cee.[Primary] = 1
		WHERE (
				ct.IdAccount = @IdAccount
				OR @IdAccount = 0
				) -- Add master login deduplication check
			AND ct.IdAccountGroup = @IdAccountGroup
			AND ISNULL(cee.Email, '') = @Email
			AND ISNULL(ct.FirstName, '') = @Name
			AND ISNULL(ct.LastName, '') = ''
			AND ISNULL(ct.IdAgent, '') = @IdAgent
			AND ct.Active = 1
			AND ct.IdContactStatus <> - 10
		ORDER BY a.IdLead DESC
	END

	IF @IdLead IS NULL
	BEGIN
		INSERT INTO dbo.Contact (
			IdAgent
			,IdAccount
			,IdAccountGroup
			,FirstName
			,DateCreated
			,Active
			,IdContactStatus
			)
		VALUES (
			@IdAgent
			,@IdAccount
			,@IdAccountGroup
			,ISNULL(@Name, '')
			,GetDate()
			,1
			,10
			)

		SET @IdContact = SCOPE_IDENTITY()

		INSERT INTO ContactPhones (
			Idcontact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT @IdContact
			,0
			,@Phone
			,0
			,1

		INSERT INTO ContactEmails (
			Idcontact
			,Email
			,Verified
			,[primary]
			)
		SELECT @IdContact
			,@Email
			,0
			,1

		IF @Channel = 'Rentals'
		BEGIN
			SELECT @IdContactType = IdContactType
			FROM dbo.Contact_ContactTypes
			WHERE NAME = 'Renter'

			IF NOT EXISTS (
					SELECT 1
					FROM dbo.ContactTypes WITH (NOLOCK)
					WHERE IdContact = @IdContact
						AND IdContactType = @IdContactType
					)
				INSERT INTO ContactTypes (
					Idcontact
					,IdContactType
					)
				SELECT @IdContact
					,@IdContactType
		END
		ELSE
		BEGIN
			SELECT @IdContactType = IdContactType
			FROM dbo.Contact_ContactTypes
			WHERE NAME = 'Residential Buyer'

			IF NOT EXISTS (
					SELECT 1
					FROM dbo.ContactTypes WITH (NOLOCK)
					WHERE IdContact = @IdContact
						AND IdContactType = @IdContactType
					)
				INSERT INTO ContactTypes (
					Idcontact
					,IdContactType
					)
				SELECT @IdContact
					,@IdContactType
		END

		--------------------------------------------
		-- Add Lead
		--------------------------------------------
		INSERT INTO dbo.Lead (
			IdWebsite
			,IdContact			
			,IdLeadType
			)
		VALUES (
			@IdWebsite
			,@IdContact
			,10			
			)

		SET @IdLead = SCOPE_IDENTITY()

		INSERT INTO Contact_ExternalSync (
			Idcontact
			,ExternalSyncId
			,SyncProviderType
			)
		SELECT @IdContact
			,''
			,1
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM [Configuration_UnsubscribedNotifications]
			WHERE IdAppuser = @IdAppUser
				AND IdNotificationType = 20
			)
	BEGIN
		INSERT INTO dbo.Queue_EmailNotification (
			IdNotificationType
			,IdLead
			,Comments
			,ProcessStatus
			,IdAppuser
			)
		SELECT IdNotificationType = 20
			,IdLead = @IdLead
			,Comments = 'Pocket Listing lead aggregation.'
			,ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,@IdAppuser
	END

	EXEC usp_CRM_CreateComingSoonAutoResponderEvent @IdPocketListing = @IdPocketListing
		,@IdLead = @IdLead
		,@IdContact = @IdContact
		,@Name = @Name

	EXEC dbo.usp_Utility_AppendRecordLookup @IdRecord = @IdRecord
		,@Title = @Title
		,@Channel = @Channel
		,@PropertyLink = @PropertyLink
		,@Address = @Address

	INSERT INTO LeadRecordAssociation (
		IdLead
		,IdRecord
		,RecordType
		,[Message]
		,ReferrerUrl
		,RequestDateTime
		,DateCreated
		)
	VALUES (
		@IdLead
		,@IdRecord
		,1
		,@Message
		,@PropertyLink
		,Getdate()
		,Getdate()
		)

	INSERT INTO ContactChangeLogs (
		IdContact
		,[Action]
		,[Source]
		)
	SELECT @idContact
		,'insert'
		,'Pocket Listing::usp_Utility_ComingSoon_SaveLead'

	SELECT @IdLead AS Result
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ComingSoon_SaveLead
	TO [crm]