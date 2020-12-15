SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

<<<<<<< Gabriels.CRM.DbUp/Scripts/2.Sys.Objects/Procedures/usp_CRM_UploadContact_BatchUpdate.sql
CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UploadContact_BatchUpdate] @IdAppUserContext INT 
=======
IF OBJECT_ID('usp_CRM_UploadContact_BatchUpdate') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact_BatchUpdate
GO

CREATE PROCEDURE [dbo].[usp_CRM_UploadContact_BatchUpdate] @IdAppUserContext INT
>>>>>>> Gabriels.CRM.DbUp/Scripts/2.Sys.Objects/Procedures/usp_CRM_UploadContact_BatchUpdate.sql
	,@ContactBatchUpdateTVP ContactBatchUpdateTVP READONLY
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		DECLARE @IdAccount INT
			,@IdAccountgroup INT
			,@IdAgent VARCHAR(50) = NULL
			,@DateAdded DATETIME = GETDATE()
			,@IdAppUser INT

		CREATE TABLE #Contacts (
			[IdContact] INT NULL
			,[FirstName] [nvarchar](100) NULL
			,[LastName] [nvarchar](100) NULL
			,[Tag] [varchar](max) NULL
			,[ContactEmails] [varchar](max) NULL
			,[PrimaryPhone] [varchar](40) NULL
			,[MobilePhone] [varchar](40) NULL
			,[WorkPhone] [varchar](40) NULL
			,[Consultant] [varchar](200) NULL
			,[CommercialBudget] [decimal](14, 2) NULL
			,[ResidentialBudget] [decimal](14, 2) NULL
			,[RenterBudget] [decimal](14, 2) NULL
			,[SubscribedToEmails] [bit] NULL
			)

		SELECT @IdAccount = dbo.[udf_CRM_GetPrimaryAccount](A.IdAccountgroup, A.IdAccount)
			,@IdAccountgroup = A.IdAccountgroup
			,@IdAgent = CA.IdAgent
			,@IdAppUser = A.IdAppUser
		FROM vw_AppUser_AppUserContexts A WITH (NOLOCK)
		LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON A.IdAgent = CA.IdAgent
			AND A.IdAccountGroup = CA.IdAccountGroup
		WHERE A.IdAppUserContext = @IdAppUserContext

		INSERT INTO #Contacts
		SELECT T.*
		FROM @ContactBatchUpdateTVP T
		INNER JOIN Contact C WITH (NOLOCK) ON C.IdContact = T.IdContact
			AND C.IdAgent = ISNULL(@IdAgent, IdAgent)

		INSERT INTO [Archive_Contact_Upload] (
			IdContact
			,IdParentContact
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,FirstName
			,LastName
			,ExtraInfo
			,DateCreated
			,Active
			,SubscribedToEmails
			,DateModified
			,Consultant
			,Title
			,IdCompany
			,AdditionalInfo
			,DateAdded
			)
		SELECT C.IdContact
			,C.IdParentContact
			,C.IdAgent
			,C.IdAccount
			,C.IdAccountGroup
			,C.FirstName
			,C.LastName
			,C.ExtraInfo
			,C.DateCreated
			,C.Active
			,C.SubscribedToEmails
			,C.DateModified
			,C.Consultant
			,C.Title
			,C.IdCompany
			,C.AdditionalInfo
			,@DateAdded
		FROM Contact C WITH (NOLOCK)
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact

		UPDATE C
		SET FirstName = ISNULL(T.FirstName, C.FirstName)
			,LastName = ISNULL(T.LastName, C.LastName)
			,Consultant = T.Consultant
			,SubscribedToEmails = ISNULL(T.SubscribedToEmails, C.SubscribedToEmails)
			,DateModified = @DateAdded
		FROM Contact C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact

		INSERT INTO [Archive_ContactTag_Upload] (
			IdNo
			,IdContact
			,Tag
			,Active
			,IdTag
			,DateAdded
			)
		SELECT IdNo
			,CT.IdContact
			,CT.Tag
			,CT.Active
			,CT.IdTag
			,@DateAdded
		FROM ContactTag CT WITH (NOLOCK)
		INNER JOIN #Contacts T ON CT.IdContact = T.IdContact

		UPDATE CT
		SET CT.Active = 0
		FROM ContactTag CT
		INNER JOIN #Contacts T ON CT.IdContact = T.IdContact
			AND ISNULL(T.Tag, '') <> ' '

		CREATE TABLE #Tag (
			IdTag INT
			,IdContact INT
			,TagName VARCHAR(100)
			)

		INSERT INTO #Tag (
			IdContact
			,TagName
			)
		SELECT DISTINCT IdContact
			,a.[Value]
		FROM #Contacts
		CROSS APPLY dbo.Split(Tag, '^') a
		WHERE ISNULL(a.[Value], '') <> '';

		WITH CTE
		AS (
			SELECT C.IdTag
				,C.NAME
				,ROW_Number() OVER (
					PARTITION BY T.TagName ORDER BY CASE 
							WHEN @IdAppUser = IdAppUser
								THEN 1
							ELSE 2
							END
					) Id
			FROM Configuration_Tags C WITH (NOLOCK)
			INNER JOIN #Tag T ON C.IdAccountGroup = @IdAccountGroup
				AND (
					C.IdAccount = @IdAccount
					OR C.IdAccount = 0
					OR @IdAccount = 0
					)
				AND T.TagName = C.NAME
				AND (
					ISNULL(IdAppUser, '') = ISNULL(@IdAppUser, '')
					OR IsCompany = 1
					OR IsPredefined = 1
					OR (
						IsCompanySendOnly = 1
						AND dbo.udf_IsUserAuthorized(@IdAppUser, 'associate-company-send-only-tag') = 1
						)
					)
			)
		UPDATE T
		SET T.IdTag = M.IdTag
		FROM #Tag T
		INNER JOIN CTE M ON TagName = M.NAME
			AND M.Id = 1

		INSERT INTO ContactTag (
			IdContact
			,IdTag
			,Active
			)
		SELECT IdContact
			,IdTag
			,1
		FROM #Tag
		WHERE ISNULL(IdTag, '') <> ''

		INSERT INTO Archive_ContactEmails_Upload (
			IdContactEmail
			,IdContact
			,Email
			,Verified
			,[Primary]
			,DateAdded
			)
		SELECT IdContactEmail
			,CE.IdContact
			,CE.Email
			,CE.Verified
			,CE.[Primary]
			,@DateAdded
		FROM ContactEmails CE WITH (NOLOCK)
		INNER JOIN #Contacts T ON CE.IdContact = T.IdContact

		DELETE CE
		FROM ContactEmails CE
		INNER JOIN #Contacts T ON CE.IdContact = T.IdContact
		WHERE ISNULL(T.ContactEmails, '') <> ''

		INSERT INTO ContactEmails (
			IdContact
			,Email
			,Verified
			,[Primary]
			)
		SELECT DISTINCT T.IdContact
			,S.[Value]
			,0
			,0
		FROM #Contacts T
		CROSS APPLY dbo.fn_split(T.ContactEmails, ',') S
		LEFT JOIN ContactEmails CE WITH (NOLOCK) ON T.IdContact = CE.IdContact
			AND CE.Email = S.[Value]
		WHERE CE.Email IS NULL
			AND ISNULL(T.ContactEmails, '') <> '';

		WITH CTE
		AS (
			SELECT CE.IdContact
				,MIN(CE.IdContactEmail) IdContactEmail
			FROM ContactEmails CE
			INNER JOIN #Contacts T ON CE.IdContact = T.IdContact
			GROUP BY CE.IdContact
			HAVING MAX(CAST([Primary] AS INT)) = 0
			)
		UPDATE CE
		SET CE.[Primary] = 1
		FROM ContactEmails CE
		INNER JOIN CTE C ON CE.IdContact = C.IdContact
			AND CE.IdContactEmail = C.IdContactEmail

		INSERT INTO [Archive_ContactPhones_Upload] (
			IdContactPhone
			,IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			,DateAdded
			)
		SELECT IdContactPhone
			,CP.IdContact
			,CP.IdPhoneType
			,CP.Phone
			,CP.Verified
			,CP.[Primary]
			,@DateAdded
		FROM ContactPhones CP WITH (NOLOCK)
		INNER JOIN #Contacts C ON CP.IdContact = C.IdContact

		DELETE CP
		FROM ContactPhones CP
		INNER JOIN #Contacts C ON CP.IdContact = C.IdContact
		WHERE (
				ISNULL(C.PrimaryPhone, '') <> ''
				OR ISNULL(C.WorkPhone, '') <> ''
				OR ISNULL(C.MobilePhone, '') <> ''
				)

		UPDATE #Contacts
		SET MobilePhone = ''
		WHERE ISNULL(MobilePhone, '') <> ''
			AND PrimaryPhone = MobilePhone

		UPDATE #Contacts
		SET WorkPhone = ''
		WHERE ISNULL(WorkPhone, '') <> ''
			AND (
				PrimaryPhone = WorkPhone
				OR MobilePhone = WorkPhone
				)

		INSERT INTO ContactPhones (
			IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT IdContact
			,0
			,PrimaryPhone
			,0
			,1
		FROM #Contacts
		WHERE ISNULL(PrimaryPhone, '') <> ''

		INSERT INTO ContactPhones (
			IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT IdContact
			,0
			,MobilePhone
			,0
			,CASE 
				WHEN ISNULL(PrimaryPhone, '') = ''
					THEN 1
				ELSE 0
				END
		FROM #Contacts
		WHERE ISNULL(MobilePhone, '') <> ''

		INSERT INTO ContactPhones (
			IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT IdContact
			,2
			,WorkPhone
			,0
			,CASE 
				WHEN ISNULL(PrimaryPhone, '') = ''
					AND ISNULL(MobilePhone, '') = ''
					THEN 1
				ELSE 0
				END
		FROM #Contacts
		WHERE ISNULL(WorkPhone, '') <> ''

		INSERT INTO Archive_ContactPreference_Upload (
			IdContact
			,ResidentialBudget
			,CommercialBudget
			,DateAdded
			)
		SELECT CP.IdContact
			,CP.ResidentialBudget
			,CP.CommercialBudget
			,@DateAdded
		FROM ContactPreference CP WITH (NOLOCK)
		INNER JOIN #Contacts C ON CP.IdContact = C.IdContact
		WHERE (
				ISNULL(C.ResidentialBudget, 0) <> 0
				OR ISNULL(C.CommercialBudget, 0) <> 0
				)

		INSERT INTO Archive_RenterPreference_Upload (
			IdContact
			,Budget
			,DateAdded
			)
		SELECT RP.IdContact
			,RP.RenterBudget
			,@DateAdded
		FROM RenterBudget RP WITH (NOLOCK)
		INNER JOIN #Contacts C ON RP.IdContact = C.IdContact
		WHERE ISNULL(RP.Budget, 0) <> 0

		UPDATE CP
		SET CP.ResidentialBudget = ISNULL(C.ResidentialBudget, CP.ResidentialBudget)
			,CommercialBudget = ISNULL(C.CommercialBudget, CP.CommercialBudget)
		FROM ContactPreference CP WITH (NOLOCK)
		INNER JOIN #Contacts C ON CP.IdContact = C.IdContact
		WHERE (
				ISNULL(C.ResidentialBudget, 0) > 0
				OR ISNULL(C.CommercialBudget, 0) > 0
				)

		INSERT INTO ContactPreference (
			IdContact
			,ResidentialBudget
			,CommercialBudget
			)
		SELECT DISTINCT C.IdContact
			,C.ResidentialBudget
			,C.CommercialBudget
		FROM #Contacts C
		INNER JOIN Contact_ContactTypes CCT WITH (NOLOCK) ON CCT.[NAME] IN (
				'Residential Buyer'
				,'Commercial Buyer'
				)
		INNER JOIN ContactTypes CT WITH (NOLOCK) ON C.IdContact = CT.IdContact
			AND CCT.IdContactType = CT.IdContactType
		LEFT JOIN ContactPreference CP WITH (NOLOCK) ON C.IdContact = CP.IdContact
		WHERE (
				ISNULL(C.ResidentialBudget, 0) > 0
				OR ISNULL(C.CommercialBudget, 0) > 0
				)
			AND CP.IdContact IS NULL

		UPDATE RP
		SET RP.RenterBudget = C.RenterBudget
		FROM RenterBudget RP WITH (NOLOCK)
		INNER JOIN #Contacts C ON RP.IdContact = C.IdContact
		WHERE ISNULL(C.RenterBudget, 0) > 0

		INSERT INTO RenterBudget (
			IdContact
			,RenterBudget
			)
		SELECT C.IdContact
			,C.RenterBudget
		FROM #Contacts C
		INNER JOIN Contact_ContactTypes CCT WITH (NOLOCK) ON CCT.[NAME] = 'Renter'
		INNER JOIN ContactTypes CT WITH (NOLOCK) ON C.IdContact = CT.IdContact
			AND CCT.IdContactType = CT.IdContactType
		LEFT JOIN RenterBudget RP WITH (NOLOCK) ON C.IdContact = RP.IdContact
		WHERE ISNULL(C.RenterBudget, 0) > 0
			AND RP.IdContact IS NULL

		-------------------------------------------------------------------------------------------------------------------------
		-- Sync in ContactChangeLogs
		-------------------------------------------------------------------------------------------------------------------------
		INSERT INTO ContactChangeLogs (
			IdContact
			,[Action]
			,[Source]
			)
		SELECT IdContact
			,'update'
			,'aws::batchupdate::usp_CRM_UploadContact_BatchUpdate'
		FROM #Contacts

		SELECT COUNT(*) UpdatedContacts
			,'' Error
		FROM #Contacts
	END TRY

	BEGIN CATCH
		DELETE C
		FROM ContactTag C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE ISNULL(T.Tag, '') <> ''

		INSERT INTO ContactTag (
			IdContact
			,IdTag
			)
		SELECT C.IdContact
			,C.IdTag
		FROM Archive_ContactTag_Upload C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE DateAdded = @DateAdded

		DELETE AC
		FROM Archive_ContactTag_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM ContactEmails C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE ISNULL(T.ContactEmails, '') <> ''

		INSERT INTO ContactEmails (
			IdContact
			,Email
			,Verified
			,[Primary]
			)
		SELECT C.IdContact
			,C.Email
			,C.Verified
			,C.[Primary]
		FROM Archive_ContactEmails_Upload C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE DateAdded = @DateAdded

		DELETE AC
		FROM Archive_ContactEmails_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM ContactPhones C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE (
				ISNULL(T.WorkPhone, '') <> ''
				OR ISNULL(T.MobilePhone, '') <> ''
				OR ISNULL(T.PrimaryPhone, '') <> ''
				)

		INSERT INTO ContactPhones (
			IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT C.IdContact
			,C.IdPhoneType
			,C.Phone
			,C.Verified
			,C.[Primary]
		FROM Archive_ContactPhones_Upload C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE DateAdded = @DateAdded

		DELETE AC
		FROM Archive_ContactPhones_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		UPDATE CP
		SET CP.ResidentialBudget = AC.ResidentialBudget
			,CP.CommercialBudget = CP.CommercialBudget
		FROM ContactPreference CP
		INNER JOIN #Contacts T ON CP.IdContact = T.IdContact
		INNER JOIN Archive_ContactPreference_Upload AC ON AC.IdContact = T.IdContact
		WHERE (
				ISNULL(T.ResidentialBudget, 0) <> 0
				OR ISNULL(T.CommercialBudget, 0) <> 0
				)
			AND AC.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_ContactPreference_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		UPDATE CP
		SET CP.RenterBudget = AC.Budget
		FROM RenterBudget CP
		INNER JOIN #Contacts T ON CP.IdContact = T.IdContact
		INNER JOIN Archive_RenterPreference_Upload AC ON AC.IdContact = T.IdContact
		WHERE ISNULL(T.RenterBudget, 0) <> 0
			AND AC.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_RenterPreference_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		UPDATE C
		SET C.IdParentContact = AC.IdParentContact
			,C.IdAgent = AC.IdAgent
			,C.IdAccount = AC.IdAccount
			,C.IdAccountGroup = AC.IdAccountGroup
			,C.FirstName = AC.FirstName
			,C.LastName = AC.LastName
			,C.ExtraInfo = AC.ExtraInfo
			,C.DateCreated = AC.DateCreated
			,C.SubscribedToEmails = AC.SubscribedToEmails
			,C.DateModified = Getdate()
			,C.Consultant = AC.Consultant
			,C.Title = AC.Title
			,C.IdCompany = AC.IdCompany
			,C.AdditionalInfo = AC.AdditionalInfo
		FROM Contact C WITH (NOLOCK)
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		INNER JOIN Archive_Contact_Upload AC ON AC.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_Contact_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DECLARE @Message VARCHAR(MAX)

		SET @Message = ERROR_MESSAGE()

		RAISERROR (
				@Message
				,16
				,1
				);

		SELECT 0 UpdatedContacts
			,@Message Error
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UploadContact_BatchUpdate
	TO [crm]