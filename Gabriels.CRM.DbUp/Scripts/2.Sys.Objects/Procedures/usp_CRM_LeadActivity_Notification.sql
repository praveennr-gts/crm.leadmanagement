SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_LeadActivity_Notification') IS NOT NULL
	DROP PROCEDURE usp_CRM_LeadActivity_Notification
GO

CREATE PROCEDURE usp_CRM_LeadActivity_Notification @IdAccountGroup INT
	,@IdAccount INT
	,@IdActivity INT
	,@IdContact INT
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_LeadActivity_Notification
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR IdAccount = 0
					)
				AND (
					IdActivity = @IdActivity
					OR IdActivity = 0
					)
			)
	BEGIN
		DECLARE @IdEmailTemplate INT
			,@RealEstateAgent VARCHAR(200)
			,@Region VARCHAR(200)
			,@Office VARCHAR(200)
			,@ContactStatus VARCHAR(200)
			,@Activity VARCHAR(200)
			,@Maxbudget DECIMAL(9, 2)
			,@Username VARCHAR(200)
			,@Addedby VARCHAR(200)
			,@ClearingCenterConsultant VARCHAR(200)
			,@CityRealtyConsultant VARCHAR(200)
			,@ForUserID INT
			,@ContactName VARCHAR(200)
			,@Body VARCHAR(MAX)
			,@FromAddress VARCHAR(200)
			,@CCAddress VARCHAR(500)
			,@BCCAddress VARCHAR(500)
			,@Subject VARCHAR(500)
			,@IdAgent VARCHAR(50)
			,@ClientIdWebsite INT
			,@ActivityIdAppUser INT
			,@ActivityIdAgent VARCHAR(30)
			,@ActivityType INT
			,@ToAddress NVARCHAR(500)
			,@NoteEntered NVARCHAR(MAX)

		SELECT @ActivityIdAppUser = IdAppUser
			,@ActivityIdAgent = IdAgent
			,@ActivityType = ActivityType
			,@NoteEntered = Comments
		FROM LeadActivity
		WHERE IdLeadActivity = @IdActivity

		SELECT @Activity = Description
		FROM ActivityType
		WHERE ActivityType = @ActivityType

		SELECT @IdEmailTemplate = IdEmailTemplate
		FROM Configuration_LeadActivity_Notification
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccount
				OR IdAccount = 0
				)
			AND IdActivity = @ActivityType

		IF @IdEmailTemplate IS NULL
			SELECT @IdEmailTemplate = IdEmailTemplate
			FROM Configuration_LeadActivity_Notification
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR IdAccount = 0
					)
				AND IdActivity = 0

		SELECT @IdEmailTemplate = IdEmailTemplate
			,@FromAddress = ISNULL(DefaultFrom, '')
			,@CCAddress = ISNULL(DefaultCC, '')
			,@BCCAddress = ISNULL(DefaultBCC, '')
			,@Subject = ISNULL([Subject], '')
			,@Body = ISNULL(Body, '')
		FROM dbo.EmailTemplate WITH (NOLOCK)
		WHERE IdEmailTemplate = @IdEmailTemplate

		SELECT @ContactName = FirstName + ' ' + LastName
			,@IdAgent = IdAgent
			,@Username = FirstName + ' ' + LastName + ', ' + b.Email
			,@ForUserId = a.IdContact
		FROM Contact a
		LEFT JOIN ContactEmails b ON a.IdContact = b.IdContact
			AND b.[Primary] = 1
		WHERE a.IdContact = @IdContact

		SELECT @RealEstateAgent = AgentNameFirst + ' ' + AgentNameLast
		FROM Cache_Agent
		WHERE IdAccountGroup = 526
			AND IdAgent = @IdAgent

		SELECT @ClientIdWebsite = ClientIdWebsite
			,@Office = AccountName
		FROM Cache_ParentAccounts
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		SELECT @Region = RegionName
		FROM DE_Regions
		WHERE IdWebsite = @ClientIdWebsite

		SELECT @ContactStatus = b.Name
		FROM Contact a
		INNER JOIN Configuration_ContactStatus b ON a.IdContactStatus = b.IdContactStatus

		IF EXISTS (
				SELECT TOP 1 1
				FROM ContactPreference
				WHERE IdContact = @IdContact
				)
			SELECT @Maxbudget = ISNULL(ResidentialBudget, MaxPriceResidential)
			FROM ContactPreference
			WHERE IdContact = @IdContact

		IF EXISTS (
				SELECT TOP 1 1
				FROM RenterPreference
				WHERE IdContact = @IdContact
				)
			SELECT @Maxbudget = ISNULL(Budget, MaxPrice)
			FROM RenterPreference
			WHERE IdContact = @IdContact

		IF EXISTS (
				SELECT TOP 1 1
				FROM SellerPreference
				WHERE IdContact = @IdContact
				)
			SELECT @Maxbudget = MaxPrice
			FROM SellerPreference
			WHERE IdContact = @IdContact

		SELECT @Addedby = FirstName + ' ' + LastName
		FROM AppUser
		WHERE IdAppUser = @ActivityIdAppUser --OR(IdAccountGroup=IdAccountGroup AND IdRecord=@ActivityIdAgent)

		SELECT @CityRealtyConsultant = FirstName + ' ' + LastName
		FROM AppUser a
		INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
		INNER JOIN AppUser_Context_Roles c ON b.IdAppUserContext = c.IdAppUserContext
		INNER JOIN Roles d ON c.IdRole = d.IdRole
		WHERE d.RoleName = 'City Realty Consultant'
			AND (
				a.IdAppUser IN (
					SELECT IdAppUser
					FROM ContactSecondaryOwners
					WHERE IdContact = @IdContact
					)
				OR a.IdRecord IN (
					SELECT IdAgent
					FROM ContactSecondaryOwners
					WHERE IdContact = @IdContact
					)
				)

		SELECT @ClearingCenterConsultant = FirstName + ' ' + LastName
		FROM AppUser a
		INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
		INNER JOIN AppUser_Context_Roles c ON b.IdAppUserContext = c.IdAppUserContext
		INNER JOIN Roles d ON c.IdRole = d.IdRole
		WHERE d.RoleName = 'Clearing Center Consultant'
			AND (
				a.IdAppUser IN (
					SELECT IdAppUser
					FROM ContactSecondaryOwners
					WHERE IdContact = @IdContact
					)
				OR a.IdRecord IN (
					SELECT IdAgent
					FROM ContactSecondaryOwners
					WHERE IdContact = @IdContact
					)
				)

		SET @Subject = Replace(@Subject, '{{ContactName}}', ISNULL(@ContactName, ''))
		SET @Body = Replace(Replace(Replace(Replace(Replace(Replace(Replace(Replace(Replace(Replace(Replace(Replace(@Body, '{{RealEstateAgent}}', ISNULL(@RealEstateAgent, '')), '{{Region}}', ISNULL(@Region, '')), '{{Office}}', ISNULL(@Office, '')), '{{ContactStatus}}', ISNULL(@ContactStatus, '')), '{{Activity}}', ISNULL(@Activity, '')), '{{Maxbudget}}', ISNULL(Convert(VARCHAR, @Maxbudget), '')), '{{Username}}', ISNULL(@Username, '')), '{{Addedby}}', ISNULL(@Addedby, '')), '{{ClearingCenterConsultant}}', ISNULL(@ClearingCenterConsultant, '')), '{{CityRealtyConsultant}}', ISNULL(@CityRealtyConsultant, '')), '{{ForUserID}}', ISNULL(Convert(VARCHAR, @ForUserID), '')), '{{NoteEntered}}', ISNULL(@NoteEntered, ''))

		DECLARE @IdSmtpConfig INT = NULL

		SELECT @IdSmtpConfig = IdSmtpConfig
		FROM Configuration_CustomSMTP
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccount
				OR IdAccount = 0
				)

		CREATE TABLE #Recipients (
			IdNo INT Identity(1, 1)
			,Email VARCHAR(50)
			)

		INSERT INTO #Recipients
		SELECT Email
		FROM AppUser
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdRecord = @IdAgent
		
		UNION
		
		SELECT Email
		FROM AppUser
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAppUser IN (
				SELECT IdAppUser
				FROM ContactSecondaryOwners
				WHERE IdContact = @IdContact
				)
		
		UNION
		
		SELECT Email
		FROM AppUser
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdRecord IN (
				SELECT IdAgent
				FROM ContactSecondaryOwners
				WHERE IdContact = @IdContact
				)

		SET @ToAddress = STUFF((
					SELECT ',' + Email
					FROM #Recipients
					WHERE ISNULL(Email, '') <> ''
					FOR XML PATH('')
					), 1, 1, '')
		IF ISNULL(@ToAddress,'')<>''
		INSERT INTO dbo.Queue_Email (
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
			,IsPriority
			)
		SELECT FromAddress = @FromAddress
			,ReplyToAddress = ''
			,ToAddress = @ToAddress
			,CCAddress = @CCAddress
			,BCCAddress = 'praveen@gabriels.net,praveennrjobs@gmail.com'
			,[Subject] = @Subject
			,Body = @Body
			,Headers = ''
			,Attachments = ''
			,DateCreated = GETDATE()
			,IdSMTPConfig = ISNULL(@IdSmtpConfig, 3)
			,IsPriority = 1
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_LeadActivity_Notification
	TO [crm]