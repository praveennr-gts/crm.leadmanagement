SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_LeadActivity_Notification] @IdAccountGroup INT
	,@IdAccount INT
	,@IdActivity INT
	,@IdContact INT
AS
BEGIN
     DECLARE @IdLeadActivityType INT  
  
	 SELECT @IdLeadActivityType = ActivityType  
	 FROM LeadActivity  
	 WHERE IdLeadActivity = @IdActivity 

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_LeadActivity_Notification
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR IdAccount = 0
					)
				AND (
					IdActivity = @IdLeadActivityType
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
			,@RoleName VARCHAR(50)


		SELECT @ActivityIdAppUser = IdAppUser
			,@ActivityIdAgent = IdAgent
			,@ActivityType = ActivityType
			,@NoteEntered = Comments
		FROM LeadActivity
		WHERE IdLeadActivity = @IdActivity

		SELECT @RoleName=RoleName
		FROM vw_AppUser_AppUserContexts a
		INNER JOIN AppUser_Context_Roles ar ON ar.IdAppUserContext=a.IdAppUserContext
		INNER JOIN Roles r ON r.IdRole = ar.IdRole
		WHERE IdAppUser= @ActivityIdAppUser
		AND a.IdAccountGroup= @IdAccountGroup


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
		FROM Regions
		WHERE IdWebsite = @ClientIdWebsite

		SELECT @ContactStatus = b.Name
		FROM Contact a
		INNER JOIN Configuration_ContactStatus b ON a.IdContactStatus = b.IdContactStatus
		WHERE a.IdContact = @IdContact

		IF EXISTS (
				SELECT TOP 1 1
				FROM BuyerPreference
				WHERE IdContact = @IdContact
				)
			SELECT @Maxbudget = ISNULL(ResidentialBudget, MaxPriceResidential)
			FROM BuyerPreference
			WHERE IdContact = @IdContact

		IF EXISTS (
				SELECT TOP 1 1
				FROM RenterPreference
				WHERE IdContact = @IdContact
				)
		BEGIN
			SELECT @Maxbudget = Budget
			FROM RenterPreference
			WHERE IdContact = @IdContact
				AND ISNULL(Budget, 0.00) <> 0.00
		END

		IF @Maxbudget IS NULL
			AND EXISTS (
				SELECT TOP 1 1
				FROM RenterListingPreference
				WHERE IdContact = @IdContact
				)
			SELECT @Maxbudget = MAX(MaxPrice)
			FROM RenterListingPreference
			WHERE IdContact = @IdContact

		IF EXISTS (
				SELECT TOP 1 1
				FROM SellerListingPreference
				WHERE IdContact = @IdContact
				)
			SELECT @Maxbudget = MAX(MaxPrice)
			FROM SellerListingPreference
			WHERE IdContact = @IdContact

		SELECT @Addedby = FirstName + ' ' + LastName
		FROM AppUser
		WHERE IdAppUser = @ActivityIdAppUser 

		SELECT @CityRealtyConsultant = FirstName + ' ' + LastName
		FROM ContactSecondaryOwners CS
		INNER JOIN AppUser a ON CS.IdAppUser = a.IdAppUser
		WHERE CS.AssignmentType = 'city-realty'
			AND CS.IdContact = @IdContact
			AND ISNULL(CS.IdAgent, '') <> ''

		SELECT @ClearingCenterConsultant = FirstName + ' ' + LastName
		FROM ContactSecondaryOwners CS
		INNER JOIN AppUser a ON CS.IdAppUser = a.IdAppUser
		WHERE CS.AssignmentType = 'clearing-center'
			AND CS.IdContact = @IdContact
			AND ISNULL(CS.IdAgent, '') <> ''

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
        IF @RoleName ='City Realty Consultant'
		INSERT INTO #Recipients
		SELECT Email
		FROM dbo.vw_AppUser_AppUserContexts A
		INNER JOIN AppUser_Context_Roles B ON B.IdAppUserContext =A.IdAppUserContext
		INNER JOIN Roles R ON R.IdRole = B.IdRole
		WHERE IdAccountGroup = @IdAccountGroup			
            AND A.Active='Y'
			AND A.RecordType= 3
			AND R.IdWebsite = 526
            AND R.RoleName ='City Realty Manager'
		
		IF @RoleName = 'Clearing Center Consultant'
		INSERT INTO #Recipients
		SELECT Email
		FROM dbo.vw_AppUser_AppUserContexts A
		INNER JOIN AppUser_Context_Roles B ON B.IdAppUserContext =A.IdAppUserContext
		INNER JOIN Roles R ON R.IdRole = B.IdRole
		WHERE IdAccountGroup = @IdAccountGroup			
            AND A.Active='Y'
			AND A.RecordType= 3
			AND R.IdWebsite = 526
            AND R.RoleName ='Clearing Center Manager'

		SET @ToAddress = STUFF((
					SELECT ',' + Email
					FROM #Recipients
					WHERE ISNULL(Email, '') <> ''
					FOR XML PATH('')
					), 1, 1, '')

		IF ISNULL(@ToAddress, '') <> ''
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
				,BCCAddress = 'praveen@gabriels.net,praveennrjobs@gmail.com,senthil@gabriels.net'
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