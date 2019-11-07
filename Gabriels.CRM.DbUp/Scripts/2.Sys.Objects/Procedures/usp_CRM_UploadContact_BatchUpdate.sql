SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UploadContact_BatchUpdate') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact_BatchUpdate
GO

CREATE PROCEDURE [dbo].[usp_CRM_UploadContact_BatchUpdate] @IdAppUser INT
	,@ContactBatchUpdateTVP ContactBatchUpdateTVP READONLY
AS
BEGIN
	SET NOCOUNT ON;	

	BEGIN TRY
	
	BEGIN TRANSACTION UploadContactBatch;

	DECLARE @IdAccount INT
	,@IdAccountgroup INT
	,@IdAgent VARCHAR(50) = NULL


	CREATE TABLE #Contacts (
	[IdContact] INT NULL,
	[FirstName] [nvarchar](100) NULL,
	[LastName] [nvarchar](100) NULL,
	[Tag] [varchar](max) NULL,	
	[ContactEmails] [varchar](max) NULL,	
	[PrimaryPhone] [varchar](40) NULL,
	[MobilePhone] [varchar](40) NULL,
	[WorkPhone] [varchar](40) NULL,	
	[Consultant] [varchar](200) NULL,	
	[CommercialBudget] [decimal](14, 2) NULL,
	[ResidentialBudget] [decimal](14, 2) NULL,
	[RenterBudget] [decimal](14, 2) NULL,
	[SubscribedToEmails] [bit] NULL
)


	INSERT INTO #Contacts 
	SELECT T.* FROM @ContactBatchUpdateTVP T INNER JOIN Contact C WITH(NOLOCK) 
	ON C.IdContact = T.IdContact AND C.IdAgent = ISNULL(@IdAgent, IdAgent)	


	SELECT @IdAccount = dbo.[udf_CRM_GetPrimaryAccount](A.IdAccountgroup, A.IdAccount)
		,@IdAccountgroup = A.IdAccountgroup
		,@IdAgent = CA.IdAgent
	FROM AppUser A WITH (NOLOCK) LEFT JOIN Cache_Agent CA WITH(NOLOCK) ON A.IdRecord = CA.IdAgent AND A.IdAccountGroup = CA.IdAccountGroup
	WHERE IdAppUser = @IdAppUser
	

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
		FROM Contact C WITH(NOLOCK) INNER JOIN #Contacts T
		ON C.IdContact = T.IdContact

		UPDATE C SET 
		 FirstName = ISNULL(T.FirstName,C.FirstName)
			,LastName = ISNULL(T.LastName,C.LastName)
			,Consultant = T.Consultant
			,SubscribedToEmails = ISNULL(T.SubscribedToEmails, C.SubscribedToEmails)
		FROM Contact C INNER JOIN #Contacts T
		ON C.IdContact = T.IdContact
		

		INSERT INTO [Archive_ContactTag_Upload] (
			IdNo
			,IdContact
			,Tag
			,Active
			,IdTag
			)
		SELECT IdNo
			,CT.IdContact
			,CT.Tag
			,CT.Active
			,CT.IdTag
		FROM ContactTag CT WITH(NOLOCK) INNER JOIN #Contacts T
		ON CT.IdContact = T.IdContact

		UPDATE CT  
		SET CT.Active = 0 FROM ContactTag CT INNER JOIN 
		 #Contacts T
		ON CT.IdContact = T.IdContact AND ISNULL(T.Tag,'') <>' '

		CREATE TABLE #Tag (
			IdTag INT
			,IdContact INT
			,TagName VARCHAR(100)
			)

		INSERT INTO #Tag (IdContact,TagName)
		SELECT DISTINCT IdContact,a.[Value]
		FROM #Contacts CROSS APPLY dbo.Split(Tag, '^') a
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
					OR (IsCompanySendOnly = 1 AND dbo.udf_IsUserAuthorized(@IdAppUser, 'associate-company-send-only-tag') = 1)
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
		FROM #Tag WHERE ISNULL(IdTag,'') <> ''

		INSERT INTO Archive_ContactEmails_Upload (
			IdContactEmail
			,IdContact
			,Email
			,Verified
			,[Primary]
			)
		SELECT IdContactEmail
			,CE.IdContact
			,CE.Email
			,CE.Verified
			,CE.[Primary]
		FROM ContactEmails CE WITH(NOLOCK) INNER JOIN #Contacts T ON
		 CE.IdContact = T.IdContact

		DELETE CE 
		FROM ContactEmails CE
		INNER JOIN #Contacts T ON CE.IdContact = T.IdContact  		
		WHERE ISNULL(T.ContactEmails,'') <> ''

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
		FROM #Contacts T CROSS APPLY dbo.fn_split(T.ContactEmails,',') S
		LEFT JOIN ContactEmails CE WITH(NOLOCK) ON T.IdContact = CE.IdContact AND CE.Email = S.[Value]
		WHERE CE.Email IS NULL AND ISNULL(T.ContactEmails,'') <> ''

		;WITH CTE AS(SELECT CE.IdContact,MIN(CE.IdContactEmail) IdContactEmail
		FROM ContactEmails CE INNER JOIN #Contacts T ON  CE.IdContact = T.IdContact GROUP BY CE.IdContact HAVING MAX(CAST([Primary] AS INT)) = 0)

		UPDATE CE SET CE.[Primary] = 1 FROM ContactEmails CE INNER JOIN CTE C ON CE.IdContact =  C.IdContact 
		AND CE.IdContactEmail = C.IdContactEmail
		

		INSERT INTO [Archive_ContactPhones_Upload] (
			IdContactPhone
			,IdContact
			,IdPhoneType
			,Phone
			,Verified
			,[Primary]
			)
		SELECT IdContactPhone
			,CP.IdContact
			,CP.IdPhoneType
			,CP.Phone
			,CP.Verified
			,CP.[Primary]
		FROM ContactPhones CP WITH(NOLOCK)
		INNER JOIN #Contacts C ON CP.IdContact = C.IdContact
		

		DELETE CP
		FROM ContactPhones CP	
		INNER JOIN #Contacts C ON CP.IdContact = C.IdContact 		
		WHERE (ISNULL(C.PrimaryPhone,'') <> '' OR ISNULL(C.WorkPhone,'') <> '' OR ISNULL(C.MobilePhone,'') <> '' )
		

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
					)
				SELECT CP.IdContact
					,CP.ResidentialBudget
					,CP.CommercialBudget
				FROM ContactPreference CP WITH(NOLOCK)
				INNER JOIN #Contacts C ON CP.IdContact = C.IdContact
				WHERE (ISNULL(C.ResidentialBudget ,0)<>0 OR ISNULL(C.CommercialBudget ,0)<>0)

		INSERT INTO Archive_RenterPreference_Upload (
					IdContact
					,Budget
					
					)
				SELECT RP.IdContact
					,RP.Budget					
				FROM RenterPreference RP WITH(NOLOCK)
				INNER JOIN #Contacts C ON RP.IdContact = C.IdContact
				WHERE ISNULL(RP.Budget ,0)<>0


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
		SET RP.Budget = C.RenterBudget
		FROM RenterPreference RP WITH (NOLOCK)
		INNER JOIN #Contacts C ON RP.IdContact = C.IdContact
		WHERE ISNULL(C.RenterBudget, 0) > 0

		INSERT INTO RenterPreference (
			IdContact
			,Budget
			,Address1
			,Country
			,City
			,Zip
			,Bedrooms
			,Bathrooms
			)
		SELECT C.IdContact
			,C.RenterBudget
			,'' ---Address1
			,'' ---Country
			,'' ---City
			,'' ---Zip
			,0 ---Bedrooms
			,0 ---Bathrooms
		FROM #Contacts C
		INNER JOIN Contact_ContactTypes CCT WITH (NOLOCK) ON CCT.[NAME] = 'Renter'
		INNER JOIN ContactTypes CT WITH (NOLOCK) ON C.IdContact = CT.IdContact
			AND CCT.IdContactType = CT.IdContactType
		LEFT JOIN RenterPreference RP WITH (NOLOCK) ON C.IdContact = RP.IdContact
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

		SELECT COUNT(*) UpdatedContacts,'' Error FROM #Contacts


		COMMIT TRANSACTION UploadContactBatch
		
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION UploadContactBatch

		DECLARE @Message VARCHAR(MAX)

		SET @Message = ERROR_MESSAGE()

		RAISERROR (
				@Message
				,16
				,1
				);

		SELECT 0 UpdatedContacts
			,@Message Error
		FROM #Contacts
	END CATCH
	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UploadContact_BatchUpdate
	TO [crm]
