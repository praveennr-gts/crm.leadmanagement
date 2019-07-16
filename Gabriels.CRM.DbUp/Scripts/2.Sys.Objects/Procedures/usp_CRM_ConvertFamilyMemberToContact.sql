SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ConvertFamilyMemberToContact') IS NOT NULL
	DROP PROCEDURE usp_CRM_ConvertFamilyMemberToContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_ConvertFamilyMemberToContact] @IdContactFamilyMember INT
	,@Name VARCHAR(100)
	,@Email VARCHAR(100)
	,@ContactTypes ContactTypeTVP READONLY
AS
BEGIN
	DECLARE @Maincontact INT
		,@IdAgent VARCHAR(30)
		,@Idcontact INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdContactRelationshipType INT
		,@Birthday DATE
		,@Notes VARCHAR(max)
		,@FirstName VARCHAR(100)
		,@LastName VARCHAR(100)

	SELECT @Maincontact = Idcontact
		,@IdContactRelationshipType = IdContactRelationshipType
		,@Birthday = Birthday
		,@Notes = Notes
	FROM ContactFamilyMembers
	WHERE IdContactFamilyMember = @IdContactFamilyMember

	SET @FirstName = left(@Name, len(@Name)-CHARINDEX(' ', REVERSE(@Name))) 
	SET @LastName = substring(@Name, len(@Name)-CHARINDEX(' ', REVERSE(@Name))+1, len(@Name))

	SELECT @IdAgent = IsNULL(Idagent, '')
		,@IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
	FROM Contact
	WHERE IdContact = @Maincontact

	SELECT @IdContact = a.IdContact
	FROM dbo.Contact a
	INNER JOIN ContactEmails b ON a.idcontact = b.idcontact
		AND b.[Primary] = 1
	WHERE ISNULL(b.Email, '') = ISNULL(@Email, '')
		AND (ISNULL(FirstName, '') = ISNULL(@FirstName, ''))
		AND (ISNULL(LastName, '') = ISNULL(@LastName, ''))
		AND IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup
		AND ISNULL(IdAgent, '') = ISNULL(@IdAgent, '')
		AND Active = 1

	IF @IdContact IS NULL
	BEGIN
		INSERT INTO dbo.Contact (
			IdParentContact
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,FirstName
			,LastName
			,DateCreated
			,Active
			,DateModified
			,SubscribedToEmails
			)
		VALUES (
			0
			,ISNULL(@IdAgent, '')
			,@IdAccount
			,@IdAccountGroup
			,ISNULL(@FirstName, '')
			,ISNULL(@LastName, '')
			,GETDATE()
			,-- DateCreated - datetime
			1
			,-- Active - char(1)
			GETDATE()
			,1
			)

		SET @IdContact = SCOPE_IDENTITY()

		SELECT a.IdTag
		INTO #MainContactTags
		FROM ContactTag a
		INNER JOIN Configuration_Tags b ON a.IdTag = b.IdTag
		WHERE a.IdContact = @Maincontact
			AND (
				b.IsCompany = 1
				OR b.IsCompanySendOnly = 1
				)

		INSERT INTO dbo.ContactTag (
			IdContact
			,IdTag
			,Active
			)
		SELECT @IdContact
			,IdTag
			,1
		FROM #MainContactTags

		INSERT INTO ContactEmails (
			IdContact
			,Email
			,Verified
			,[Primary]
			)
		SELECT @IdContact
			,@Email
			,0
			,1

		INSERT INTO ContactTypes (
			IdContact
			,IdContactType
			)
		SELECT @IdContact
			,IdContactType
		FROM @ContactTypes

		UPDATE ContactFamilyMembers
		SET IdContactConverted = @IdContact
		WHERE IdContactFamilyMember = @IdContactFamilyMember
	END
	ELSE
	BEGIN
		UPDATE ContactFamilyMembers
		SET IdContactConverted = @IdContact
		WHERE IdContactFamilyMember = @IdContactFamilyMember
	END

	SELECT @IdContact AS IdContactConverted
		,@IdContactFamilyMember AS IdContactFamilyMember
		,@Name AS NAME
		,@IdContactRelationshipType AS IdContactRelationshipType
		,STUFF((
				SELECT '^' + Convert(VARCHAR, IdContactType)
				FROM @ContactTypes
				FOR XML PATH('')
				), 1, 1, '') AS ContactTypes
		,@Birthday AS Birthday
		,@Notes AS Notes
END


GO

GRANT EXEC
	ON [dbo].usp_CRM_ConvertFamilyMemberToContact
	TO [crm]

