SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UploadContact] @IdAgent VARCHAR(50)
	,@IdAccount INT
	,@IdAccountGroup INT
	,@IdAppUserContext INT = NULL
	,@UploadContactTVP UploadContactTVP ReadOnly
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		DECLARE @IdWebsite INT
			,@ErrorMessage VARCHAR(4000)
			,@AssignmentType VARCHAR(100) = NULL
			,@SecondaryOwnerTVP SecondaryOwnerTVP
			,@IdAgentAccount INT
			,@IdAgentAppUser INT
			,@DateAdded DATETIME = GETDATE()
			,@FeatureConfiguration VARCHAR(MAX)
			,@ConvertToLead BIT = 0
			,@IdAppUser INT
			,@IdLeadType INT
			,@IdWebsite_ContactType INT = 0
			,@LeadFlag VARCHAR(200) = NULL
		DECLARE @Contacts_Changed TABLE (
			IdContact INT
			,IdAccountGroup INT
			,IdAccount INT
			,IdAgent VARCHAR(50)
			,FirstName NVARCHAR(100)
			,LastName NVARCHAR(100)
			,Email VARCHAR(300)
			)
		DECLARE @ContactSecondaryOwners TABLE (
			IdContact INT
			,IdAccountGroup INT
			,IdAccount INT
			,IdAgent VARCHAR(50)
			,IdAppUser INT
			,AssignmentType NVARCHAR(200)
			)
		DECLARE @Lead TABLE (IdLead INT)

		SELECT @IdAppUser = IdAppUser
		FROM AppUser_Contexts
		WHERE IdAppUserContext = @IdAppUserContext

		IF EXISTS (
				SELECT 1
				FROM AppUser_Features
				WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(Features, 'allowBrokerAccessAgentContacts') = 'false'
					AND IdAppuser = @IdAppUser
				)
			OR EXISTS (
				SELECT 1
				FROM Configuration_Feature
				WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'allowBrokerAccessAgentContacts') = 'false'
					AND IdAccountGroup = @IdAccountgroup
					AND (
						IdAccount = @IdAccount
						OR IdAccount = 0
						)
				)
		BEGIN
			SET @LeadFlag = 'Company Lead'
		END

		SELECT @IdWebsite = IdWebsite
		FROM Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

		SELECT @IdLeadtype = IdLeadType
		FROM Configuration_LeadTypes
		WHERE [key] = 'contact-upload'

		SET @IdLeadtype = (
				SELECT IdLeadType
				FROM Configuration_LeadTypes
				WHERE [key] = 'contact-upload'
				)

		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.Configuration_Website_ContactTypes
				WHERE IdWebsite = @IdWebsite
				)
			SET @IdWebsite_ContactType = @IdWebsite

		SELECT @IdAgentAccount = IdAccount
			,@IdAgentAppUser = IdAppUser
		FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
		WHERE IdAgent = @IdAgent
			AND IdAccountGroup = @IdAccountGroup
			AND Active = 'Y'

		IF (@IdAgentAccount IS NULL)
			SELECT @IdAgentAccount = IdAccount
			FROM Cache_Agent WITH (NOLOCK)
			WHERE IdAgent = @IdAgent
				AND IdWebsite = @IdWebsite

		SELECT @FeatureConfiguration = ISNULL(Configuration, '')
		FROM dbo.Configuration_Feature WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccount
				OR IdAccount = 0
				)

		IF [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@FeatureConfiguration, 'enableLeadFunctionality') = 'False'
			SET @ConvertToLead = 1

		CREATE TABLE #Contacts (
			FirstName NVARCHAR(100)
			,LastName NVARCHAR(100)
			,ContactEmails VARCHAR(MAX)
			,ExtraInfo VARCHAR(MAX)
			,Tag VARCHAR(MAX)
			,IdParentContact INT
			,Consultant VARCHAR(200)
			,Title VARCHAR(32)
			,AutoConvertToLead BIT
			,PrimaryPhone VARCHAR(40)
			,MobilePhone VARCHAR(40)
			,WorkPhone VARCHAR(40)
			,IdContactType VARCHAR(30)
			,UnMatchedContactTypes NVARCHAR(MAX)
			,Company VARCHAR(128)
			,Address1 VARCHAR(150)
			,Address2 VARCHAR(150)
			,City VARCHAR(50)
			,STATE VARCHAR(50)
			,Zip VARCHAR(20)
			,Country VARCHAR(30)
			,Notes VARCHAR(MAX)
			,SubscribedToEmails BIT
			,CommercialBudget DECIMAL(14, 2)
			,ResidentialBudget DECIMAL(14, 2)
			,RenterBudget DECIMAL(14, 2)
			,IdContactStatus INT
			,AgentEmail NVARCHAR(150)
			,IdAgent VARCHAR(50)
			,IdAccount INT
			,IdContact INT
			,ActionType VARCHAR(50)
			,IdAppUser INT
			,PrimaryEmail VARCHAR(300)
			,AccountHierarchy VARCHAR(400)
			)

		IF EXISTS (
				SELECT TOP 1 1
				FROM Configuration_ContactSecondaryOwners
				WHERE IdWebsite = @IdWebsite
				)
		BEGIN
			SELECT @AssignmentType = CASE 
					WHEN dbo.udf_IsUserAuthorized(@IdAppUserContext, 'has-clearing-center-consultant-behavior') = 1
						THEN 'clearing-center'
					WHEN dbo.udf_IsUserAuthorized(@IdAppUserContext, 'has-city-realty-consultant-behavior') = 1
						THEN 'city-realty'
					END

			IF (@AssignmentType IS NOT NULL)
			BEGIN
				INSERT INTO @SecondaryOwnerTVP (
					IdAppUser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,AssignmentType
					,DateAssigned
					)
				SELECT @IdAppUser
					,@IdAccountGroup
					,@IdAccount
					,@IdAgent
					,@AssignmentType
					,GetDate()

				SET @IdAgent = NULL
			END
		END

		INSERT INTO #Contacts (
			FirstName
			,LastName
			,ContactEmails
			,ExtraInfo
			,Tag
			,IdParentContact
			,Consultant
			,Title
			,AutoConvertToLead
			,PrimaryPhone
			,MobilePhone
			,WorkPhone
			,IdContactType
			,UnMatchedContactTypes
			,Company
			,Address1
			,Address2
			,City
			,STATE
			,Zip
			,Country
			,Notes
			,SubscribedToEmails
			,CommercialBudget
			,ResidentialBudget
			,RenterBudget
			,IdContactStatus
			,AgentEmail
			,IdAgent
			,IdAccount
			,IdAppUser
			)
		SELECT UC.FirstName
			,UC.LastName
			,UC.ContactEmails
			,UC.ExtraInfo
			,UC.Tag
			,UC.IdParentContact
			,UC.Consultant
			,UC.Title
			,UC.AutoConvertToLead
			,UC.PrimaryPhone
			,UC.MobilePhone
			,UC.WorkPhone
			,UC.IdContactType
			,UC.UnMatchedContactTypes
			,UC.Company
			,UC.Address1
			,UC.Address2
			,UC.City
			,UC.STATE
			,UC.Zip
			,UC.Country
			,UC.Notes
			,UC.SubscribedToEmails
			,UC.CommercialBudget
			,UC.ResidentialBudget
			,UC.RenterBudget
			,CASE 
				WHEN (UC.IdContactStatus IS NULL)
					THEN 10
				ELSE UC.IdContactStatus
				END
			,UC.AgentEmail
			,COALESCE(CA.IdAgent, @IdAgent, '')
			,CASE 
				WHEN CW.IdWebsite IS NOT NULL
					THEN CW.IdAccountPrimary
				ELSE CASE 
						WHEN CA.IdAgent IS NOT NULL
							THEN CA.IdAccount
						ELSE CASE 
								WHEN @IdAgent IS NOT NULL
									THEN @IdAgentAccount
								ELSE @IdAccount
								END
						END
				END
			,COALESCE(A.IdAppUser, @IdAgentAppUser, @IdAppUser)
		FROM @UploadContactTVP UC
		LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON ISNULL(UC.AgentEmail, '') <> ''
			AND UC.AgentEmail = CA.AgentEmail
			AND CA.IdWebsite = @IdWebsite
		LEFT JOIN [vw_AppUser_AppUserContexts] A WITH (NOLOCK) ON CA.AgentEmail = A.Email
			AND A.Active = 'Y'
			AND A.DefaultContext = 1
			AND CA.IdAccountGroup = A.IdAccountGroup
			AND CA.IdAgent = A.IdAgent
		LEFT JOIN Configuration_WebsitePrimaryAccount CW WITH (NOLOCK) ON CW.IdWebsite = @IdWebsite

		UPDATE #Contacts
		SET PrimaryEmail = CASE 
				WHEN ContactEmails LIKE '%,%'
					THEN LEFT(ContactEmails, CHARINDEX(',', ContactEmails) - 1)
				ELSE ContactEmails
				END;

		WITH CTE
		AS (
			SELECT FirstName
				,LastName
				,PrimaryEmail
				,IdAccount
				,IdAgent
				,ROW_NUMBER() OVER (
					PARTITION BY FirstName
					,LastName
					,PrimaryEmail
					,IdAccount
					,IdAgent ORDER BY FirstName
					) RN
			FROM #Contacts
			)
		DELETE
		FROM CTE
		WHERE RN > 1

		UPDATE C
		SET C.AccountHierarchy = CP.AccountHierarchy
		FROM #Contacts C
		INNER JOIN Cache_ParentAccounts CP ON C.IdAccount = CP.IdAccount
			AND CP.IdAccountGroup = @IdAccountGroup

		IF ISNULL(@IdAgent, '') <> ''
		BEGIN
				;

			WITH CTE
			AS (
				SELECT CC.FirstName
					,CC.LastName
					,cc.IdAccountgroup
					,cc.IdAccount
					,cc.IdAgent
					,cc.IdContact
					,ce.Email
				FROM Contact cc
				INNER JOIN ContactEmails CE ON cc.IdContact = ce.Idcontact
				WHERE CC.IdAccountGroup = @IdAccountGroup
					AND cc.IdAccount = @IdAgentAccount
					AND cc.IdAgent = @IdAgent
					AND cc.Active = 1
				)
				,CTE2
			AS (
				SELECT a.FirstName
					,a.LastName
					,a.IdAccountgroup
					,a.IdAccount
					,a.IdAgent
					,a.IdContact
					,b.PrimaryEmail
				FROM #Contacts b
				LEFT JOIN Contact a ON ISNULL(a.FirstName, '') = ISNULL(b.FirstName, '')
					AND ISNULL(a.LastName, '') = ISNULL(b.LastName, '')
					AND ISNULL(b.PrimaryEmail, '') = ISNULL(a.Email, '')
				WHERE a.IdAccountGroup = @IdAccountGroup
					AND a.IdAccount = @IdAgentAccount
					AND a.IdAgent = @IdAgent
					AND a.Active = 1
				)
			SELECT DISTINCT a.idcontact
				,a.PrimaryEmail
				,a.IdAgent
				,a.FirstName
				,a.LastName
			INTO #ContactExists_Update
			FROM CTE2 a
			LEFT JOIN CTE b ON LTRIM(RTRIM(ISNULL(a.FirstName, ''))) = LTRIM(RTRIM(ISNULL(b.FirstName, '')))
				AND LTRIM(RTRIM(ISNULL(a.LastName, ''))) = LTRIM(RTRIM(ISNULL(b.LastName, '')))
				AND LTRIM(RTRIM(ISNULL(a.PrimaryEmail, ''))) = LTRIM(RTRIM(ISNULL(b.Email, '')))
				AND a.IdAccountGroup = b.IdAccountGroup
				AND a.IdAccount = b.IdAccount

			UPDATE CT
			SET CT.IdContact = CEU.IdContact
				,CT.ActionType = 'UPDATE'
			FROM #Contacts CT
			INNER JOIN #ContactExists_Update CEU ON ISNULL(CT.ContactEmails, '') = ISNULL(CEU.PrimaryEmail, '')
				AND CT.Idagent = CEU.IdAgent
				AND ISNULL(CT.FirstName, '') = ISNULL(CEU.FirstName, '')
				AND ISNULL(CT.LastName, '') = ISNULL(CEU.LastName, '')
		END
		ELSE
		BEGIN
			UPDATE CT
			SET CT.IdContact = CC.IdContact
				,CT.ActionType = 'UPDATE'
			FROM #Contacts CT
			INNER JOIN Contact CC WITH (NOLOCK) ON ISNULL(CT.FirstName, '') = ISNULL(CC.FirstName, '')
				AND ISNULL(CT.LastName, '') = ISNULL(CC.LastName, '')
				AND CT.IdAccount = CC.IdAccount
				AND ISNULL(CT.IdAgent, '') = ISNULL(CC.IdAgent, '')
			LEFT JOIN ContactEmails CE ON CC.IdContact = CE.IdContact
				AND ISNULL(CT.PrimaryEmail, '') = ISNULL(CE.Email, '')
				AND CE.[Primary] = 1
			WHERE CC.IdAccountGroup = @IdAccountGroup
				AND (
					ISNULL(PrimaryEmail, '') = ''
					OR CE.IdContact IS NOT NULL
					)
				AND CC.Active = 1
		END

		INSERT INTO Contact (
			IdParentContact
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,FirstName
			,LastName
			,ExtraInfo
			,DateCreated
			,Active
			,DateModified
			,Consultant
			,SubscribedToEmails
			,Title
			,AdditionalInfo
			,IdContactStatus
			,AccountHierarchy
			,Email
			)
		OUTPUT INSERTED.IdContact
			,INSERTED.IdAccountGroup
			,INSERTED.IdAccount
			,INSERTED.IdAgent
			,INSERTED.FirstName
			,INSERTED.LastName
			,INSERTED.Email
		INTO @Contacts_Changed
		SELECT IdParentContact
			,IdAgent
			,IdAccount
			,@IdAccountGroup
			,ISNULL(FirstName, '')
			,ISNULL(LastName, '')
			,ExtraInfo
			,GETDATE()
			,1
			,GETDATE()
			,ISNULL(Consultant, '')
			,ISNULL(SubscribedToEmails, 1)
			,Title
			,Notes
			,IdContactStatus
			,AccountHierarchy
			,ISNULL(PrimaryEmail, '')
		FROM #Contacts
		WHERE IdContact IS NULL

		UPDATE CT
		SET CT.IdContact = CC.IdContact
			,CT.ActionType = 'INSERT'
		FROM #Contacts CT
		INNER JOIN @Contacts_Changed CC ON ISNULL(CT.PrimaryEmail, '') = ISNULL(CC.Email, '')
			AND ISNULL(CT.FirstName, '') = ISNULL(CC.FirstName, '')
			AND ISNULL(CT.LastName, '') = ISNULL(CC.LastName, '')
			AND CT.IdAccount = CC.IdAccount
			AND ISNULL(CT.IdAgent, '') = ISNULL(CC.IdAgent, '')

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
			,1
			,C.SubscribedToEmails
			,C.DateModified
			,C.Consultant
			,C.Title
			,C.IdCompany
			,C.AdditionalInfo
			,@DateAdded
		FROM Contact C WITH (NOLOCK)
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'UPDATE'

		UPDATE C
		SET C.IdParentContact = T.IdParentContact
			,C.IdAgent = ISNULL(T.IdAgent, C.IdAgent)
			,IdAccount = T.IdAccount
			,IdAccountGroup = @IdAccountGroup
			,FirstName = ISNULL(T.FirstName, '')
			,LastName = ISNULL(T.LastName, '')
			,ExtraInfo = T.ExtraInfo
			,DateModified = @DateAdded
			,Consultant = ISNULL(T.Consultant, '')
			,SubscribedToEmails = ISNULL(T.SubscribedToEmails, 1)
			,Title = T.Title
			,AdditionalInfo = T.Notes
			,IdContactStatus = T.IdContactStatus
		FROM Contact C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'UPDATE'
			AND C.IdAccountGroup = @IdAccountGroup

		INSERT INTO Contact_ExternalSync (
			Idcontact
			,ExternalSyncId
			,SyncProviderType
			)
		SELECT IdContact
			,''
			,1
		FROM #Contacts
		WHERE ActionType = 'INSERT'
		
		UNION ALL
		
		SELECT IdContact
			,''
			,2
		FROM #Contacts
		WHERE ActionType = 'INSERT'
		
		UNION ALL
		
		SELECT IdContact
			,''
			,3
		FROM #Contacts
		WHERE ActionType = 'INSERT'

		INSERT INTO [Archive_Contact_Note_Upload] (
			IdContactNote
			,IdContact
			,Note
			,DateCreated
			,IdUser
			,DateAdded
			)
		SELECT IdContactNote
			,CN.IdContact
			,CN.Note
			,CN.DateCreated
			,CN.IdUser
			,@DateAdded
		FROM Contact_Note CN WITH (NOLOCK)
		INNER JOIN #Contacts C ON C.IdContact = CN.IdContact
		WHERE C.ActionType = 'UPDATE'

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
		INNER JOIN #Contacts C ON C.IdContact = CT.IdContact
		WHERE C.ActionType = 'UPDATE'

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
		INNER JOIN #Contacts C ON C.IdContact = CP.IdContact
		WHERE C.ActionType = 'UPDATE'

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
		INNER JOIN #Contacts C ON C.IdContact = CE.IdContact
		WHERE C.ActionType = 'UPDATE'

		INSERT INTO Archive_ContactAddresses_Upload (
			IdContactAddress
			,IdContact
			,Address1
			,Address2
			,City
			,STATE
			,Zip
			,Country
			,DateAdded
			)
		SELECT IdContactAddress
			,CA.IdContact
			,CA.Address1
			,CA.Address2
			,CA.City
			,CA.STATE
			,CA.Zip
			,CA.Country
			,@DateAdded
		FROM ContactAddresses CA WITH (NOLOCK)
		INNER JOIN #Contacts C ON C.IdContact = CA.IdContact
		WHERE C.ActionType = 'UPDATE'

		INSERT INTO Archive_ContactTypes_Upload (
			IdContact
			,IdContactType
			,DateAdded
			)
		SELECT CT.IdContact
			,CT.IdContactType
			,@DateAdded
		FROM ContactTypes CT WITH (NOLOCK)
		INNER JOIN #Contacts C ON C.IdContact = CT.IdContact
		WHERE C.ActionType = 'UPDATE'

		INSERT INTO Archive_BuyerPreference_Upload (
			IdContact
			,ResidentialBudget
			,CommercialBudget
			,DateAdded
			)
		SELECT CP.IdContact
			,CP.ResidentialBudget
			,CP.CommercialBudget
			,@DateAdded
		FROM BuyerPreference CP WITH (NOLOCK)
		INNER JOIN #Contacts C ON C.IdContact = CP.IdContact
		WHERE C.ActionType = 'UPDATE'

		INSERT INTO Archive_RenterPreference_Upload (
			IdContact
			,Budget
			,DateAdded
			)
		SELECT RP.IdContact
			,RP.Budget
			,@DateAdded
		FROM RenterPreference RP WITH (NOLOCK)
		INNER JOIN #Contacts C ON C.IdContact = RP.IdContact
		WHERE C.ActionType = 'UPDATE'

		DELETE CT
		FROM ContactTag CT
		INNER JOIN #Contacts C ON C.IdContact = CT.IdContact
		WHERE ISNULL(C.Tag, '') <> ''

		DELETE CP
		FROM ContactPhones CP
		INNER JOIN #Contacts C ON C.IdContact = CP.IdContact
		WHERE (
				ISNULL(C.WorkPhone, '') <> ''
				OR ISNULL(C.MobilePhone, '') <> ''
				OR ISNULL(C.PrimaryPhone, '') <> ''
				)

		DELETE CE
		FROM ContactEmails CE
		INNER JOIN #Contacts C ON C.IdContact = CE.IdContact
		WHERE ISNULL(C.ContactEmails, '') <> ''

		DELETE CA
		FROM ContactAddresses CA
		INNER JOIN #Contacts C ON C.IdContact = CA.IdContact
		WHERE C.ActionType = 'UPDATE'
			AND (
				ISNULL(C.Address1, '') <> ''
				OR ISNULL(C.Address2, '') <> ''
				OR ISNULL(C.City, '') <> ''
				OR ISNULL(C.STATE, '') <> ''
				OR ISNULL(C.Zip, '') <> ''
				OR ISNULL(C.Country, '') <> ''
				)

		DELETE CT
		FROM ContactTypes CT
		INNER JOIN #Contacts C ON C.IdContact = CT.IdContact
		WHERE C.ActionType = 'UPDATE'

		INSERT INTO Contact_Note (
			IdContact
			,Note
			,IdUser
			)
		SELECT Idcontact
			,Notes
			,IdAppUser
		FROM #Contacts
		WHERE ISNULL(Notes, '') <> ''

		CREATE TABLE #Tag (
			IdContact INT
			,IdAppUser INT
			,IdAccount INT
			,IdTag INT
			,TagName VARCHAR(100)
			)

		INSERT INTO #Tag (
			IdContact
			,IdAppUser
			,IdAccount
			,TagName
			)
		SELECT DISTINCT C.IdContact
			,C.IdAppUser
			,IdAccount
			,a.[Value]
		FROM #Contacts C
		CROSS APPLY dbo.fn_split(C.Tag, '^') a
		WHERE ISNULL(C.Tag, '') <> ''
		
		UNION
		
		SELECT C.IdContact
			,C.IdAppUser
			,C.IdAccount
			,b.[Name]
		FROM #Contacts C
		INNER JOIN Configuration_LeadConversion a ON 1 = 1
		INNER JOIN Configuration_Tags b ON a.IdTag = b.IdTag
		LEFT JOIN ContactTag d ON b.IdTag = d.IdTag
			AND c.IdContact = d.IdContact
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
				OR a.IdAccount = 0
				)
			AND (
				(
					a.IsAgentTag = 1
					AND Isnull(@IdAgent, '') <> ''
					)
				OR a.IsAgentTag = 0
				)
			AND d.Tag IS NULL
			AND a.Title IS NULL;

		WITH CTE
		AS (
			SELECT C.IdTag
				,C.NAME
				,ROW_Number() OVER (
					PARTITION BY T.TagName ORDER BY CASE 
							WHEN T.IdAppUser = C.IdAppUser
								THEN 1
							ELSE 2
							END
					) Id
			FROM Configuration_Tags C WITH (NOLOCK)
			INNER JOIN #Tag T ON C.IdAccountGroup = @IdAccountGroup
				AND (
					C.IdAccount = T.IdAccount
					OR C.IdAccount = 0
					OR @IdAccount = 0
					)
				AND T.TagName = C.NAME
				AND (
					ISNULL(T.IdAppUser, '') = ISNULL(C.IdAppUser, '')
					OR IsCompany = 1
					OR IsPredefined = 1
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

		MERGE ContactSecondaryOwners CS
		USING (
			SELECT IdContact
				,S.IdAppUser
				,S.IdAccountGroup
				,S.IdAccount
				,S.IdAgent
				,S.AssignmentType
				,S.DateAssigned
			FROM @SecondaryOwnerTVP S
			INNER JOIN #Contacts C ON ISNULL(S.AssignmentType, '') <> ''
			) C
			ON C.IdContact = CS.IdContact
				AND C.AssignmentType = CS.AssignmentType
		WHEN NOT MATCHED
			THEN
				INSERT (
					IdContact
					,IdAppUser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,AssignmentType
					,DateAssigned
					)
				VALUES (
					C.IdContact
					,C.IdAppUser
					,C.IdAccountGroup
					,C.IdAccount
					,C.IdAgent
					,C.AssignmentType
					,C.DateAssigned
					)
		WHEN MATCHED
			THEN
				UPDATE
				SET CS.IdAppUser = C.IdAppUser
					,CS.IdAccount = C.IdAccount
					,CS.IdAgent = C.IdAgent
		OUTPUT DELETED.IdContact
			,DELETED.IdAppUser
			,DELETED.IdAccountGroup
			,DELETED.IdAccount
			,DELETED.IdAgent
			,DELETED.AssignmentType
		INTO @ContactSecondaryOwners;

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

		INSERT INTO ContactEmails (
			IdContact
			,Email
			,Verified
			,[Primary]
			)
		SELECT DISTINCT C.IdContact
			,F.[Value]
			,0
			,CASE 
				WHEN F.Id = 1
					THEN 1
				ELSE 0
				END
		FROM #Contacts C
		CROSS APPLY dbo.fn_split(ContactEmails, ',') F
		WHERE ISNULL(ContactEmails, '') <> ''

		INSERT INTO ContactCompanies (
			IdWebsite
			,[Name]
			)
		SELECT DISTINCT @IdWebsite
			,LTRIM(RTRIM(Company))
		FROM #Contacts C
		LEFT JOIN ContactCompanies CC ON C.Company = CC.[Name]
			AND CC.IdWebsite = @IdWebsite
		WHERE CC.[Name] IS NULL
			AND ISNULL(C.Company, '') <> ''

		UPDATE C
		SET C.IdCompany = CC.IdCompany
		FROM Contact C
		INNER JOIN #Contacts CT ON C.IdContact = CT.IdContact
		INNER JOIN ContactCompanies CC ON CT.Company = CC.[Name]
		WHERE ISNULL(CT.Company, '') <> ''
			AND CC.IdWebsite = @IdWebsite

		INSERT INTO ContactAddresses (
			Idcontact
			,Address1
			,Address2
			,City
			,STATE
			,Zip
			,Country
			)
		SELECT Idcontact
			,Address1
			,Address2
			,ISNULL(City, '')
			,STATE
			,Zip
			,ISNULL(Country, '')
		FROM #Contacts
		WHERE ISNULL(Address1, '') <> ''
			OR ISNULL(Address2, '') <> ''
			OR ISNULL(City, '') <> ''
			OR ISNULL(STATE, '') <> ''
			OR ISNULL(Zip, '') <> ''
			OR ISNULL(Country, '') <> ''

		INSERT INTO ContactTypes (
			IdContact
			,IdContactType
			)
		SELECT DISTINCT C.IdContact
			,CONVERT(INT, F.[Value])
		FROM #Contacts C
		CROSS APPLY dbo.Split(IdContactType, '^') F
		INNER JOIN Configuration_Website_ContactTypes CW WITH (NOLOCK) ON CW.IdContactType = F.[Value]
			AND CW.IdWebsite IN (
				@IdWebsite_ContactType
				,0
				)
			AND CW.[Enabled] = 1
		WHERE ISNUMERIC(F.[Value]) = 1

		---Insert the contacttype as Undefined for empty ContactType
		IF EXISTS (
				SELECT TOP 1 1
				FROM #Contacts
				WHERE ISNULL(IdContactType, '') = ''
					OR IdContactType IS NULL
				)
		BEGIN
			SELECT DISTINCT C.IdContact
				,CCT.IdContactType
			INTO #EmptyContactType
			FROM Contact_ContactTypes CCT WITH (NOLOCK)
			INNER JOIN #Contacts C ON CCT.[NAME] = 'undefined'
			LEFT JOIN ContactTypes CT WITH (NOLOCK) ON C.IdContact = CT.IdContact
			INNER JOIN Configuration_Website_ContactTypes CWC WITH (NOLOCK) ON CWC.IdWebsite IN (
					@IdWebsite_ContactType
					,0
					)
				AND CWC.[Enabled] = 1
				AND CCT.IdContactType = CWC.IdContactType
			WHERE ISNULL(C.IdContactType, '') = ''

			IF EXISTS (
					SELECT TOP 1 1
					FROM #EmptyContactType
					)
			BEGIN
				INSERT INTO ContactTypes (
					IdContact
					,IdContactType
					)
				SELECT DISTINCT a.IdContact
					,a.IdContactType
				FROM #EmptyContactType a
				LEFT JOIN contacttypes b ON a.idcontact = b.idcontact
				WHERE b.Idcontact IS NULL
			END
		END

		----- Undefined ContactType should assign to mismatched ContactType and create a new tag for the mismatch contacttype
		DECLARE @IdnotificationType INT
			,@MismatchedTags nvarchartvp
			,@CombinedTags VARCHAR(MAX)

		CREATE TABLE #MismatchedContactType (
			Id INT Identity(1, 1)
			,IdContact INT
			,ContactType NVARCHAR(MAX)
			,IdTag INT
			)

		CREATE TABLE #SplitContactType (
			Id INT Identity(1, 1)
			,IdContact INT
			,ContactType NVARCHAR(MAX)
			)

		CREATE TABLE #DistinctContactType (
			Id INT
			,ContactType NVARCHAR(MAX)
			)

		SET @IdnotificationType = (
				SELECT IdNotificationType
				FROM NotificationType
				WHERE [Description] = 'ContactType Tag Notification'
				)

		INSERT INTO #SplitContactType (
			IdContact
			,ContactType
			)
		SELECT DISTINCT C.IdContact
			,CONVERT(VARCHAR, F.[Value])
		FROM #Contacts C
		CROSS APPLY dbo.Split(UnMatchedContactTypes, '^') F
		WHERE ISNULL(C.UnMatchedContactTypes, '') <> ''

		IF EXISTS (
				SELECT TOP 1 1
				FROM #SplitContactType
				)
		BEGIN
			INSERT INTO @MismatchedTags ([Value])
			SELECT DISTINCT ContactType
			FROM #SplitContactType C
			WHERE ISNULL(ContactType, '') <> ''

			EXEC [usp_Utility_AddTagsIfMissing] @IdAppUser = @IdAppUser
				,@Tags = @MismatchedTags

			INSERT INTO #MismatchedContactType (
				IdContact
				,ContactType
				)
			SELECT DISTINCT C.IdContact
				,ContactType
			FROM #SplitContactType C

			UPDATE #MismatchedContactType
			SET IdTag = b.IdTag
			FROM #MismatchedContactType a
			INNER JOIN Configuration_Tags b ON LTRIM(RTRIM(a.ContactType)) = LTRIM(RTRIM(b.Name))
			WHERE b.IdAppUser = @IdAppuser

			INSERT INTO ContactTag (
				IdContact
				,Tag
				,Active
				,IdTag
				)
			SELECT DISTINCT a.IdContact
				,NULL
				,1
				,a.IdTag
			FROM #MismatchedContactType a
			LEFT JOIN ContactTag b ON a.IdContact = b.IdContact
				AND a.IdTag = b.IdTag
			WHERE ISNULL(a.IdTag, '') <> ''
				AND b.IdContact IS NULL

			INSERT INTO #DistinctContactType (
				Id
				,ContactType
				)
			SELECT DISTINCT 1
				,ContactType
			FROM #MismatchedContactType

			SELECT DISTINCT Id
				,STUFF((
						SELECT ', ' + CAST(ContactType AS VARCHAR(100)) [text()]
						FROM #DistinctContactType
						WHERE Id = t.Id
						FOR XML PATH('')
							,TYPE
						).value('.', 'NVARCHAR(MAX)'), 1, 2, ' ') Tag
			INTO #CombinedTags
			FROM #DistinctContactType t

			SET @CombinedTags = (
					SELECT Tag
					FROM #CombinedTags
					)

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdnotificationType
				,@Comments = 'ContactType Tag Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = @CombinedTags
		END
		ELSE
		BEGIN
			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdnotificationType
				,@Comments = 'ContactType Tag Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = NULL
		END

		-----------------------------------------------------------------------------------------------------------------------------------
		INSERT INTO dbo.[Lead] (
			IdWebsite
			,IdContact
			,IdUser
			,IdLeadType
			,LeadFlag
			)
		OUTPUT INSERTED.IdLead
		INTO @Lead
		SELECT 0
			,C.IdContact
			,0
			,@IdLeadType
			,@LeadFlag
		FROM #Contacts C
		LEFT JOIN [Lead] L WITH (NOLOCK) ON C.IdContact = L.IdContact
		WHERE (
				C.AutoConvertToLead = 1
				OR @ConvertToLead = 1
				)
			AND L.IdContact IS NULL

		INSERT INTO ContactTypes (
			IdContact
			,IdContactType
			)
		SELECT DISTINCT C.IdContact
			,CCT.IdContactType
		FROM Contact_ContactTypes CCT WITH (NOLOCK)
		INNER JOIN #Contacts C ON CCT.[NAME] = 'Residential Buyer'
		LEFT JOIN ContactTypes CT WITH (NOLOCK) ON C.IdContact = CT.IdContact
		INNER JOIN Configuration_Website_ContactTypes CWC WITH (NOLOCK) ON CWC.IdWebsite = @IdWebsite_ContactType
			AND CWC.[Enabled] = 1
			AND CCT.IdContactType = CWC.IdContactType
		WHERE CT.IdContact IS NULL
			AND (
				C.AutoConvertToLead = 1
				OR @ConvertToLead = 1
				)

		UPDATE CP
		SET CP.ResidentialBudget = ISNULL(C.ResidentialBudget, CP.ResidentialBudget)
			,CommercialBudget = ISNULL(C.CommercialBudget, CP.CommercialBudget)
		FROM BuyerPreference CP WITH (NOLOCK)
		INNER JOIN #Contacts C ON CP.IdContact = C.IdContact
		WHERE (
				ISNULL(C.ResidentialBudget, 0) > 0
				OR ISNULL(C.CommercialBudget, 0) > 0
				)

		INSERT INTO BuyerPreference (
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
		LEFT JOIN BuyerPreference CP WITH (NOLOCK) ON C.IdContact = CP.IdContact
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
			)
		SELECT C.IdContact
			,C.RenterBudget
		FROM #Contacts C
		INNER JOIN Contact_ContactTypes CCT WITH (NOLOCK) ON CCT.[NAME] = 'Renter'
		INNER JOIN ContactTypes CT WITH (NOLOCK) ON C.IdContact = CT.IdContact
			AND CCT.IdContactType = CT.IdContactType
		LEFT JOIN RenterPreference RP WITH (NOLOCK) ON C.IdContact = RP.IdContact
		WHERE ISNULL(C.RenterBudget, 0) > 0
			AND RP.IdContact IS NULL

		INSERT INTO ContactChangeLogs (
			IdContact
			,[Action]
			,[Source]
			)
		SELECT IdContact
			,CASE 
				WHEN ActionType = 'UPDATE'
					THEN 'update'
				ELSE 'insert'
				END
			,'aws::upload::usp_CRM_UploadContact'
		FROM #Contacts

		SELECT SUM(CASE 
					WHEN ActionType = 'INSERT'
						THEN 1
					ELSE 0
					END) AddedContacts
			,SUM(CASE 
					WHEN ActionType = 'UPDATE'
						THEN 1
					ELSE 0
					END) UpdatedContacts
			,'' Error
		FROM #Contacts
	END TRY

	BEGIN CATCH
		DELETE C
		FROM Contact_ExternalSync C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'

		DELETE C
		FROM Contact_Note C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE ISNULL(T.Notes, '') = ISNULL(C.Note, '')

		DELETE AC
		FROM Archive_Contact_Note_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM ContactTag C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'
			OR ISNULL(T.Tag, '') <> ''

		INSERT INTO ContactTag (
			IdContact
			,IdTag
			)
		SELECT C.IdContact
			,C.IdTag
		FROM Archive_ContactTag_Upload C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE C.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_ContactTag_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM ContactEmails C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'
			OR ISNULL(T.ContactEmails, '') <> ''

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
		WHERE C.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_ContactEmails_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM ContactPhones C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'
			OR (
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
		WHERE C.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_ContactPhones_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM ContactTypes C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'
			OR ISNULL(T.IdContactType, '') <> ''

		INSERT INTO ContactTypes (
			IdContact
			,IdContactType
			)
		SELECT C.IdContact
			,C.IdContactType
		FROM Archive_ContactTypes_Upload C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE C.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_ContactTypes_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM ContactAddresses C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'
			OR (
				ISNULL(T.Address1, '') <> ''
				OR ISNULL(T.Address2, '') <> ''
				OR ISNULL(T.City, '') <> ''
				OR ISNULL(T.STATE, '') <> ''
				OR ISNULL(T.Zip, '') <> ''
				OR ISNULL(T.Country, '') <> ''
				)

		INSERT INTO ContactAddresses (
			IdContact
			,Address1
			,Address2
			,City
			,STATE
			,Zip
			,Country
			)
		SELECT C.IdContact
			,C.Address1
			,C.Address2
			,C.City
			,C.STATE
			,C.Zip
			,C.Country
		FROM Archive_ContactAddresses_Upload C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE C.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_ContactAddresses_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM ContactSecondaryOwners C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'

		UPDATE CS
		SET CS.IdAccountGroup = T.IdAccountGroup
			,CS.IdAccount = T.IdAccount
			,CS.IdAgent = T.IdAgent
			,CS.IdAppUser = T.IdAppUser
			,CS.AssignmentType = T.AssignmentType
		FROM ContactSecondaryOwners CS
		INNER JOIN @ContactSecondaryOwners T ON CS.IdContact = T.IdContact

		DELETE L
		FROM [Lead] L
		INNER JOIN @Lead T ON L.IdLead = T.IdLead

		DELETE C
		FROM BuyerPreference C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'
			OR ISNULL(T.ResidentialBudget, 0) <> 0
			OR ISNULL(T.CommercialBudget, 0) <> 0

		UPDATE CP
		SET CP.ResidentialBudget = AC.ResidentialBudget
			,CP.CommercialBudget = CP.CommercialBudget
		FROM BuyerPreference CP
		INNER JOIN #Contacts T ON CP.IdContact = T.IdContact
		INNER JOIN Archive_BuyerPreference_Upload AC ON AC.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_BuyerPreference_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM RenterPreference C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'
			OR ISNULL(T.RenterBudget, 0.00) <> 0.00

		UPDATE CP
		SET CP.Budget = AC.Budget
		FROM RenterPreference CP
		INNER JOIN #Contacts T ON CP.IdContact = T.IdContact
		INNER JOIN Archive_RenterPreference_Upload AC ON AC.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE AC
		FROM Archive_RenterPreference_Upload AC
		INNER JOIN #Contacts T ON T.IdContact = T.IdContact
		WHERE AC.DateAdded = @DateAdded

		DELETE C
		FROM Contact C
		INNER JOIN #Contacts T ON C.IdContact = T.IdContact
		WHERE T.ActionType = 'INSERT'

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
			,C.DateModified = AC.DateCreated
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

		SELECT 0 AddedContacts
			,0 UpdatedContacts
			,@Message Error
	END CATCH
END
GO

GRANT EXEC
	ON [usp_CRM_UploadContact]
	TO CRM