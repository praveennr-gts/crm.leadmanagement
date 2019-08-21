SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_CreateShowingAgent') IS NOT NULL
	DROP PROCEDURE usp_Listing_CreateShowingAgent
GO

CREATE PROCEDURE [dbo].[usp_Listing_CreateShowingAgent] 
	@IdAccount INT,
	@IdAccountGroup INT,
	@Name NVARCHAR(100),
	@Email NVARCHAR(150),
	@Phone VARCHAR(100),
	@ExtraInfo varchar(MAX)
AS
BEGIN
	SET NOCOUNT ON;

	--------------------------------------
	-- Create Contact
	--------------------------------------
	
	DECLARE @IdContact INT
	,@FirstName VARCHAR(200)
	,@LastName VARCHAR(200)

	IF ISNULL(@Name,'')<>''
		Begin
		SET @FirstName = left(@Name, len(@Name)-CHARINDEX(' ', REVERSE(@Name))) 
		SET @LastName = substring(@Name, len(@Name)-CHARINDEX(' ', REVERSE(@Name))+1, len(@Name))
		End


	
	INSERT INTO dbo.Contact
	(
		IdParentContact, IdAgent, IdAccount, IdAccountGroup, FirstName, LastName, Email, Phone,
		ExtraInfo, DateCreated, Active
	)
	VALUES 
	(
		0,
		'',
		@IdAccount,
		@IdAccountGroup,
		ISNULL(@FirstName,''),
		ISNULL(@LastName,''),
		ISNULL(@Email,''),
		ISNULL(@Phone,''),
		@ExtraInfo,				-- ExtraInfo - varchar(max)
		GETDATE(),				-- DateCreated - datetime
		1						-- Active - char(1)
	)


	SET @IdContact = SCOPE_IDENTITY()

	Insert Into ContactTypes(Idcontact,IdContactType)
	Select @IdContact,21
	
	Create Table #Email(IdEmail Int Identity(1,1),Email Varchar(100))

	INSERT INTO #Email (Email)
	SELECT
		Email		= a.Value
	FROM dbo.Split(@Email,'^') a
	WHERE ISNULL(a.Value,'') <> ''


	Create Table #Phone(IdPhone Int Identity(1,1),Phone Varchar(100))

	INSERT INTO #Phone (Phone)
	SELECT
		Phone		= a.Value
	FROM dbo.Split(@Phone,'^') a
	WHERE ISNULL(a.Value,'') <> ''


					Insert into ContactPhones(IdContact,IdPhoneType,Phone,Verified,[Primary])
					Select @IdContact,0,Phone,0,Case When IdPhone=1 THEN 1 ELSE 0 END
					FROM #Phone


					

					Insert Into ContactEmails(IdContact,Email,Verified,[Primary])
					Select @IdContact,Email,0,Case When IdEmail=1 THEN 1 ELSE 0 END
					From #Email



	--------------------------------------
	-- Return IdContact
	--------------------------------------	
	
	SELECT @IdContact AS IdContact

	--INSERT INTO ContactTag
	--SELECT @IdContact,'',1


	--------------------------------------
	---- Update Signature
	----------------------------------------

	--DECLARE @SignatureNew VARCHAR(500) = NEWID()


	--EXEC usp_Utility_UpdateCacheSignature
	--		@IdAccountGroup = @IdAccountGroup,
	--		@IdAccount = @IdAccount,
	--		@IdAgent = '',
	--		@IdCacheType = 200,					--Contact Type
	--		@Signature = @SignatureNew
END

GO

GRANT EXEC
	ON [dbo].usp_Listing_CreateShowingAgent
	TO [crm]
