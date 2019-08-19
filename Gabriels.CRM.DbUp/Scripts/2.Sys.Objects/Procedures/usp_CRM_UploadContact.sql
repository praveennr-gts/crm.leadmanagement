SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UploadContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_UploadContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_UploadContact] @IdAgent VARCHAR(50)
	,@IdAccount INT
	,@IdAccountGroup INT
	,@FirstName NVARCHAR(100)
	,@LastName NVARCHAR(100)	
	,@ContactEmails ContactEmailTVP readonly
	,@ExtraInfo VARCHAR(MAX) = '[]'
	,@Tag VARCHAR(MAX) = ''
	,@IdParentContact INT = NULL
	,@Consultant VARCHAR(200) = NULL
	,@Title VARCHAR(32) = NULL
	,@AutoConvertToLead BIT = 0
	,@Phone VARCHAR(150) = NULL
	,@IdContactType VARCHAR(30) = NULL
	,@Company VARCHAR(128) = NULL
	,@Address1 VARCHAR(150) = NULL
	,@Address2 VARCHAR(150) = NULL
	,@City VARCHAR(50) = NULL
	,@State VARCHAR(50) = NULL
	,@Zip VARCHAR(20) = NULL
	,@Country VARCHAR(30) = NULL
	,@Notes VARCHAR(max) = NULL
	,@SubscribedToEmails BIT = NULL
	,@CommercialBudget DECIMAL(14, 2) = NULL
	,@ResidentialBudget DECIMAL(14, 2) = NULL
	,@RenterBudget DECIMAL(14, 2) = NULL
	,@AgentEmail NVARCHAR(150) = NULL
	,@IdAppUser INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		BEGIN TRANSACTION

		DECLARE @IdContact INT
			,@IdCompany INT
			,@IdWebsite INT
			,@IdLead INT
			,@ErrorMessage VARCHAR(4000)
			,@Contact_IdAgent VARCHAR(50) = NULL
			,@AssignmentType VARCHAR(100) = NULL
			,@SecondaryOwnerTVP SecondaryOwnerTVP
			,@IdAppuser_Agent INT = NULL
			,@AgentName VARCHAR(200)

		SELECT @IdWebsite = IdWebsite
		FROM Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

		IF (@IdAccountGroup = 526)
		BEGIN
			SELECT @AssignmentType = CASE 
					WHEN dbo.udf_IsUserAuthorized(@IdAppUser, 'has-clearing-center-consultant-behavior') = 1
						AND dbo.udf_IsUserAuthorized(@IdAppUser, 'has-clearing-center-manager-behavior') = 0
						THEN 'clearing-center'
					WHEN dbo.udf_IsUserAuthorized(@IdAppUser, 'has-city-realty-consultant-behavior') = 1
						AND dbo.udf_IsUserAuthorized(@IdAppUser, 'has-city-realty-manager-behavior') = 0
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
					)
				SELECT @IdAppUser
					,@IdAccountGroup
					,@IdAccount
					,@IdAgent
					,@AssignmentType

				SET @IdAgent = NULL
			END
		END

		IF ISNULL(@AgentEmail, '') <> ''
		BEGIN
			SELECT @Contact_IdAgent = CA.IdAgent
			FROM Cache_Agent CA WITH (NOLOCK)
			INNER JOIN AppUser A WITH (NOLOCK) ON CA.AgentEmail = A.Email
				AND CA.IdAccountGroup = A.IdAccountGroup
				AND (
					CA.IdAgent = A.IdRecord
					OR CA.GTSAgentId = A.GTSAgentId
					)
			WHERE CA.AgentEmail = @AgentEmail
				AND CA.IdWebsite = @IdWebsite
				AND A.Active = 'Y'

			IF @Contact_IdAgent IS NULL
				SELECT @Contact_IdAgent = IdAgent
				FROM Cache_Agent WITH (NOLOCK)
				WHERE AgentEmail = @AgentEmail
					AND IdWebsite = @IdWebsite
					AND (
						dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
						OR @IdAccount = 0
						)
		END

		SELECT @IdAppuser_Agent = IdAppUser
			,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
			,@AgentName = FirstName+' '+LastName
		FROM AppUser WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
				OR @IdAccount = 0
				)
			AND IdRecord = ISNULL(@Contact_IdAgent, @IdAgent)

		IF NOT EXISTS (
				SELECT 1
				FROM dbo.Configuration_WebsitePrimaryAccount WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
				)
			SELECT @IdAccount = IdAccount
			FROM Appuser WITH (NOLOCK)
			WHERE IdRecord = ISNULL(@Contact_IdAgent, @IdAgent)
				AND IdAccountGroup = @IdAccountGroup

		DECLARE @EmailCheck VARCHAR(150)

		SELECT @EmailCheck = Email
		FROM @ContactEmails
		WHERE [Primary] = 1

		CREATE TABLE #Phone (
			IdPhone INT Identity(1, 1)
			,Phone VARCHAR(100)
			)

		INSERT INTO #Phone (Phone)
		SELECT Phone = a.Value
		FROM dbo.Split(@Phone, '^') a
		WHERE ISNULL(a.Value, '') <> ''

		CREATE TABLE #ContactType (
			IdContactType INT Identity(1, 1)
			,ContactType INT
			)

		INSERT INTO #ContactType (ContactType)
		SELECT Convert(INT, a.Value)
		FROM dbo.Split(@IdContactType, '^') a
		WHERE ISNULL(a.Value, '') <> ''

		SELECT @IdContact = a.IdContact
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN ContactEmails b WITH (NOLOCK) ON a.idcontact = b.IdContact
			AND b.[Primary] = 1
		WHERE ISNULL(b.Email, '') = ISNULL(@EmailCheck, '')
			AND ISNULL(FirstName, '') = ISNULL(@FirstName, '')
			AND ISNULL(LastName, '') = ISNULL(@LastName, '')
			AND IdAccount = @IdAccount
			AND IdAccountGroup = @IdAccountGroup
			AND ISNULL(IdAgent, '') = COALESCE(@Contact_IdAgent, @IdAgent, '')
			AND Active = 1

		DECLARE @action VARCHAR(10) = 'added'

		IF @IdContact IS NULL
		BEGIN
			INSERT INTO dbo.Contact (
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
				,IdCompany
				,AdditionalInfo
				)
			VALUES (
				@IdParentContact
				,COALESCE(@Contact_IdAgent, @IdAgent, '')
				,@IdAccount
				,@IdAccountGroup
				,ISNULL(@FirstName, '')
				,ISNULL(@LastName, '')
				,@ExtraInfo
				,-- ExtraInfo - varchar(max)
				GETDATE()
				,-- DateCreated - datetime
				1
				,-- Active - char(1)
				Getdate()
				,ISNULL(@Consultant, '')
				,ISNULL(@SubscribedToEmails, 1)
				,@Title
				,@IdCompany
				,@Notes
				)

			SET @IdContact = SCOPE_IDENTITY()

			INSERT INTO Contact_ExternalSync (
				Idcontact
				,ExternalSyncId
				,SyncProviderType
				)
			SELECT @IdContact
				,''
				,1
			UNION
			SELECT @IdContact
				,''
				,2
			UNION
			SELECT @IdContact
				,''
				,3

			IF ISNULL(@Notes, '') <> ''
				INSERT INTO Contact_Note (
					IdContact
					,Note
					,IdUser
					)
				SELECT @Idcontact
					,@Notes
					,ISNULL(@IdAppuser_Agent, @IdAppUser)

			CREATE TABLE #Tag (
				IdTag INT
				,TagName VARCHAR(100)
				)

			INSERT INTO #Tag (TagName)
			SELECT TagName = a.Value
			FROM dbo.Split(@Tag, '^') a
			WHERE ISNULL(a.value, '') <> '';;

			WITH CTE
			AS (
				SELECT C.IdTag
					,C.NAME
					,ROW_Number() OVER (
						PARTITION BY T.TagName ORDER BY CASE 
								WHEN @IdAppuser_Agent = IdAppUser
									THEN 1
								WHEN @IdAppuser = IdAppUser
									THEN 2
								ELSE 3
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
						OR ISNULL(IdAppUser, '') = ISNULL(@IdAppuser_Agent, '')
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
			SELECT @IdContact
				,IdTag
				,1
			FROM #Tag

			INSERT INTO ContactSecondaryOwners (
				IdContact
				,IdAppUser
				,IdAccountGroup
				,IdAccount
				,IdAgent
				,AssignmentType
				)
			SELECT @IdContact
				,IdAppUser
				,IdAccountGroup
				,IdAccount
				,IdAgent
				,AssignmentType
			FROM @SecondaryOwnerTVP

			INSERT INTO ContactPhones (
				IdContact
				,IdPhoneType
				,Phone
				,Verified
				,[Primary]
				)
			SELECT @IdContact
				,0
				,Phone
				,0
				,CASE 
					WHEN IdPhone = 1
						THEN 1
					ELSE 0
					END
			FROM #Phone

			INSERT INTO ContactEmails (
				IdContact
				,Email
				,Verified
				,[Primary]
				)
			SELECT @IdContact
				,Email
				,Verified
				,[Primary]
			FROM @ContactEmails

			IF ISNULL(@Company, '') <> ''
			BEGIN
				SELECT @IdCompany = IdCompany
				FROM ContactCompanies WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND NAME = @Company

				IF ISNULL(@IdCompany, '') = ''
				BEGIN
					INSERT INTO ContactCompanies (
						IdWebsite
						,NAME
						)
					SELECT @IdWebsite
						,@Company

					SET @IdCompany = SCOPE_IDENTITY()
				END

				UPDATE Contact With(rowlock)
				SET IdCompany = @IdCompany
				WHERE Idcontact = @Idcontact
			END

			IF ISNULL(@Address1, '') <> ''
				OR ISNULL(@Address2, '') <> ''
				OR ISNULL(@City, '') <> ''
				OR ISNULL(@State, '') <> ''
				OR ISNULL(@Zip, '') <> ''
				OR ISNULL(@Country, '') <> ''
				INSERT INTO ContactAddresses (
					Idcontact
					,Address1
					,Address2
					,City
					,STATE
					,Zip
					,Country
					)
				SELECT @Idcontact
					,@Address1
					,@Address2
					,@City
					,@State
					,@Zip
					,@Country

			INSERT INTO ContactTypes (
				IdContact
				,IdContactType
				)
			SELECT @IdContact
				,ContactType
			FROM #ContactType

			IF @AutoConvertToLead = 1
			BEGIN
				INSERT INTO dbo.Lead (
					IdWebsite
					,IdContact
					,IdUser
					,IdLeadStatus
					,IdLeadType
					)
				VALUES (
					0
					,-- IdWebsite - int
					@IdContact
					,-- IdContact - int
					0
					,-- IdUser - int
					10
					,-- IdLeadStatus - int
					40 -- LeadFlag - varchar(max)
					)

				SET @IdLead = SCOPE_IDENTITY()

				IF NOT EXISTS (
						SELECT 1
						FROM ContactTypes WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
					INSERT INTO ContactTypes (
						IdContact
						,IdContactType
						)
					SELECT @IdContact
						,IdContactType
					FROM Contact_ContactTypes WITH (NOLOCK)
					WHERE NAME = 'Residential Buyer'

				IF EXISTS (
						SELECT 1
						FROM Contact_ContactTypes WITH (NOLOCK)
						WHERE NAME IN (
								'Residential Buyer'
								,'Commercial Buyer'
								)
							AND IdContactType IN (
								SELECT ContactType
								FROM #ContactType
								)
							AND (
								ISNULL(@ResidentialBudget, 0) > 0
								OR ISNULL(@CommercialBudget, 0) > 0
								)
						)
					INSERT INTO ContactPreference (
						IdContact
						,ResidentialBudget
						,CommercialBudget
						)
					SELECT @IdContact
						,@ResidentialBudget
						,@CommercialBudget

				IF EXISTS (
						SELECT 1
						FROM Contact_ContactTypes WITH (NOLOCK)
						WHERE NAME IN ('Renter')
							AND IdContactType IN (
								SELECT ContactType
								FROM #ContactType
								)
							AND ISNULL(@RenterBudget, 0) > 0
						)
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
					SELECT @IdContact
						,@RenterBudget
						,'' ---Address1
						,'' ---Country
						,'' ---City
						,'' ---Zip
						,0 ---Bedrooms
						,0 ---Bathrooms
			END

			-------------------------------------------------------------------------------------------------------------------------
			-- Sync in ContactChangeLogs
			-------------------------------------------------------------------------------------------------------------------------
			INSERT INTO ContactChangeLogs (
				IdContact
				,[Action]
				,[Source]
				)
			SELECT @IdContact
				,'insert'
				,'aws::upload::usp_CRM_UploadContact'
		END
		ELSE
		BEGIN
			SET @action = 'updated'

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
			SELECT IdContact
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
			FROM Contact WITH (NOLOCK)
			WHERE IdContact = @IdContact

			INSERT INTO [Archive_Contact_Note_Upload] (
				IdContactNote
				,IdContact
				,Note
				,DateCreated
				,IdUser
				)
			SELECT IdContactNote
				,IdContact
				,Note
				,DateCreated
				,IdUser
			FROM Contact_Note WITH (NOLOCK)
			WHERE IdContact = @IdContact

			INSERT INTO [Archive_ContactTag_Upload] (
				IdNo
				,IdContact
				,Tag
				,Active
				,IdTag
				)
			SELECT IdNo
				,IdContact
				,Tag
				,Active
				,IdTag
			FROM ContactTag WITH (NOLOCK)
			WHERE IdContact = @IdContact

			INSERT INTO [Archive_ContactPhones_Upload] (
				IdContactPhone
				,IdContact
				,IdPhoneType
				,Phone
				,Verified
				,[Primary]
				)
			SELECT IdContactPhone
				,IdContact
				,IdPhoneType
				,Phone
				,Verified
				,[Primary]
			FROM ContactPhones WITH (NOLOCK)
			WHERE IdContact = @IdContact

			INSERT INTO Archive_ContactEmails_Upload (
				IdContactEmail
				,IdContact
				,Email
				,Verified
				,[Primary]
				)
			SELECT IdContactEmail
				,IdContact
				,Email
				,Verified
				,[Primary]
			FROM ContactEmails WITH (NOLOCK)
			WHERE IdContact = @IdContact

			INSERT INTO Archive_ContactAddresses_Upload (
				IdContactAddress
				,IdContact
				,Address1
				,Address2
				,City
				,STATE
				,Zip
				,Country
				)
			SELECT IdContactAddress
				,IdContact
				,Address1
				,Address2
				,City
				,STATE
				,Zip
				,Country
			FROM ContactAddresses WITH (NOLOCK)
			WHERE IdContact = @IdContact

			INSERT INTO Archive_ContactTypes_Upload (
				IdContact
				,IdContactType
				)
			SELECT IdContact
				,IdContactType
			FROM ContactTypes WITH (NOLOCK)
			WHERE IdContact = @IdContact

			INSERT INTO Archive_ContactPreference_Upload (
				IdContact
				,ResidentialBudget
				,CommercialBudget
				)
			SELECT IdContact
				,ResidentialBudget
				,CommercialBudget
			FROM ContactPreference WITH (NOLOCK)
			WHERE IdContact = @IdContact

			INSERT INTO Archive_RenterPreference_Upload (
				IdContact
				,Budget
				)
			SELECT IdContact
				,Budget
			FROM RenterPreference WITH (NOLOCK)
			WHERE IdContact = @IdContact

			UPDATE Contact
			SET IdParentContact = @IdParentContact
				,IdAgent = COALESCE(@Contact_IdAgent, @IdAgent, IdAgent)
				,IdAccount = @IdAccount
				,IdAccountGroup = @IdAccountGroup
				,FirstName = ISNULL(@FirstName, '')
				,LastName = ISNULL(@LastName, '')
				,ExtraInfo = @ExtraInfo
				,DateModified = Getdate()
				,Consultant = ISNULL(@Consultant, '')
				,SubscribedToEmails = ISNULL(@SubscribedToEmails, 1)
				,Title = @Title
				,IdCompany = @IdCompany
				,AdditionalInfo = @Notes
			WHERE Idcontact = @IdContact

			CREATE TABLE #Tag_Updated (
				IdTag INT
				,TagName VARCHAR(100)
				)

			INSERT INTO #Tag_Updated (TagName)
			SELECT TagName = a.Value
			FROM dbo.Split(@Tag, '^') a
			WHERE ISNULL(a.value, '') <> '';

			IF EXISTS (
					SELECT TOP 1 1
					FROM #Tag_Updated
					)
			BEGIN
				DELETE
				FROM ContactTag
				WHERE Idcontact = @IdContact;

				WITH CTE_Update
				AS (
					SELECT C.IdTag
						,C.NAME
						,ROW_Number() OVER (
							PARTITION BY T.TagName ORDER BY CASE 
									WHEN @IdAppUser_Agent = IdAppUser
										THEN 1
									WHEN @IdAppUser = IdAppUser
										THEN 2
									ELSE 3
									END
							) Id
					FROM Configuration_Tags C WITH (NOLOCK)
					INNER JOIN #Tag_Updated T ON C.IdAccountGroup = @IdAccountGroup
						AND (
							C.IdAccount = @IdAccount
							OR C.IdAccount = 0
							OR @IdAccount = 0
							)
						AND T.TagName = C.NAME
						AND (
							ISNULL(IdAppUser, '') = ISNULL(@IdAppUser, '')
							OR ISNULL(IdAppUser, '') = ISNULL(@IdAppUser_Agent, '')
							OR IsCompany = 1
							OR IsPredefined = 1
							)
					)
				UPDATE T
				SET T.IdTag = M.IdTag
				FROM #Tag_Updated T
				INNER JOIN CTE_Update M ON TagName = M.NAME
					AND M.Id = 1

				INSERT INTO ContactTag (
					IdContact
					,IdTag
					,Active
					)
				SELECT @IdContact
					,IdTag
					,1
				FROM #Tag_Updated
				WHERE IdTag NOT IN (
						SELECT IdTag
						FROM ContactTag WITH (NOLOCK)
						WHERE IdContact = @IdContact
						)
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM @SecondaryOwnerTVP
					)
			BEGIN
				DELETE
				FROM ContactSecondaryOwners
				WHERE IdContact = @IdContact
					AND AssignmentType = @AssignmentType

				INSERT INTO ContactSecondaryOwners (
					IdContact
					,IdAppUser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,AssignmentType
					)
				SELECT @IdContact
					,IdAppUser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,AssignmentType
				FROM @SecondaryOwnerTVP
			END

			IF ISNULL(@Notes, '') <> ''
				INSERT INTO Contact_Note (
					IdContact
					,Note
					,IdUser
					)
				SELECT @Idcontact
					,@Notes
					,ISNULL(@IdAppUser_Agent, @IdAppUser)

			IF EXISTS (
					SELECT 1
					FROM #Phone
					)
			BEGIN
				DELETE
				FROM ContactPhones
				WHERE IdContact = @IdContact

				INSERT INTO ContactPhones (
					IdContact
					,IdPhoneType
					,Phone
					,Verified
					,[Primary]
					)
				SELECT @IdContact
					,0
					,Phone
					,0
					,CASE 
						WHEN IdPhone = 1
							THEN 1
						ELSE 0
						END
				FROM #Phone
			END

			IF EXISTS (
					SELECT 1
					FROM @ContactEmails
					)
			BEGIN
				DELETE
				FROM ContactEmails
				WHERE IdContact = @IdContact

				INSERT INTO ContactEmails (
					IdContact
					,Email
					,Verified
					,[Primary]
					)
				SELECT @IdContact
					,Email
					,Verified
					,[Primary]
				FROM @ContactEmails
			END

			IF ISNULL(@Company, '') <> ''
			BEGIN
				SELECT @IdCompany = IdCompany
				FROM ContactCompanies
				WHERE IdWebsite = @IdWebsite
					AND NAME = @Company

				IF ISNULL(@IdCompany, '') = ''
				BEGIN
					INSERT INTO ContactCompanies (
						IdWebsite
						,NAME
						)
					SELECT @IdWebsite
						,@Company

					SET @IdCompany = SCOPE_IDENTITY()
				END

				UPDATE Contact
				SET IdCompany = @IdCompany
				WHERE Idcontact = @Idcontact
			END

			IF ISNULL(@Address1, '') <> ''
				OR ISNULL(@Address2, '') <> ''
				OR ISNULL(@City, '') <> ''
				OR ISNULL(@State, '') <> ''
				OR ISNULL(@Zip, '') <> ''
				OR ISNULL(@Country, '') <> ''
			BEGIN
				DELETE
				FROM ContactAddresses
				WHERE IdContact = @Idcontact

				INSERT INTO ContactAddresses (
					Idcontact
					,Address1
					,Address2
					,City
					,STATE
					,Zip
					,Country
					)
				SELECT @Idcontact
					,@Address1
					,@Address2
					,@City
					,@State
					,@Zip
					,@Country
			END

			IF EXISTS (
					SELECT 1
					FROM #ContactType
					)
			BEGIN
				DELETE
				FROM ContactTypes
				WHERE Idcontact = @IdContact

				INSERT INTO ContactTypes (
					IdContact
					,IdContactType
					)
				SELECT @IdContact
					,ContactType
				FROM #ContactType
			END

			IF ISNULL(@ResidentialBudget, 0) > 0
				OR ISNULL(@CommercialBudget, 0) > 0
			BEGIN
				IF EXISTS (
						SELECT 1
						FROM ContactPreference
						WHERE IdContact = @IdContact
						)
					UPDATE ContactPreference
					SET ResidentialBudget = ISNULL(@ResidentialBudget, ResidentialBudget)
						,CommercialBudget = ISNULL(@CommercialBudget, CommercialBudget)
					WHERE Idcontact = @IdContact
				ELSE
					INSERT INTO ContactPreference (
						IdContact
						,ResidentialBudget
						,CommercialBudget
						)
					SELECT @IdContact
						,@ResidentialBudget
						,@CommercialBudget
			END

			IF ISNULL(@RenterBudget, 0) > 0
			BEGIN
				IF EXISTS (
						SELECT 1
						FROM RenterPreference
						WHERE IdContact = @IdContact
						)
					UPDATE RenterPreference
					SET Budget = @RenterBudget
					WHERE Idcontact = @IdContact
				ELSE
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
					SELECT @IdContact
						,@RenterBudget
						,'' ---Address1
						,'' ---Country
						,'' ---City
						,'' ---Zip
						,0 ---Bedrooms
						,0 ---Bathrooms
			END

			IF @AutoConvertToLead = 1
			BEGIN
				IF NOT EXISTS (
						SELECT 1
						FROM Lead
						WHERE IdContact = @IdContact
						)
				BEGIN
					INSERT INTO dbo.Lead (
						IdWebsite
						,IdContact
						,IdUser
						,IdLeadStatus
						,IdLeadType
						)
					VALUES (
						0
						,-- IdWebsite - int
						@IdContact
						,-- IdContact - int
						0
						,-- IdUser - int
						10
						,-- IdLeadStatus - int
						40 -- LeadFlag - varchar(max)
						)

					SET @IdLead = SCOPE_IDENTITY()

					IF NOT EXISTS (
							SELECT 1
							FROM ContactTypes WITH (NOLOCK)
							WHERE IdContact = @IdContact
							)
						INSERT INTO ContactTypes (
							IdContact
							,IdContactType
							)
						SELECT @IdContact
							,IdContactType
						FROM Contact_ContactTypes WITH (NOLOCK)
						WHERE NAME = 'Residential Buyer'
				END
			END

			INSERT INTO ContactChangeLogs (
				IdContact
				,[Action]
				,[Source]
				)
			SELECT @IdContact
				,'insert'
				,'aws::upload::usp_CRM_UploadContact'
		END

		---SET @ErrorMessage = 'Contact Updated : ' + @Name + ' / ' + @Email
		SELECT @IdContact AS IdContact
			,@action AS [Action]
			,STUFF((
					SELECT ',' + Con.[Key]
					FROM ContactTag CT WITH (NOLOCK)
					INNER JOIN Configuration_Tags con ON CT.IdTag = con.IdTag
					WHERE CT.IdContact = @IdContact
						AND ISNULL(CT.Active, 1) = 1
					FOR XML PATH('')
					), 1, 1, '') AS Tags
			,ISNULL(@Contact_IdAgent, @IdAgent) AS IdAgent
			,@AgentName AS AgentName

		COMMIT TRANSACTION
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);
	END CATCH
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_UploadContact
	TO [crm]