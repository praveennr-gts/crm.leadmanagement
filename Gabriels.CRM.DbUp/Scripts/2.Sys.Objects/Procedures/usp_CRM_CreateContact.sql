SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateContact') IS NOT NULL
    DROP PROCEDURE usp_CRM_CreateContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateContact] -- @IdContactGroup=0,@IdAgent='495-me2984371',@IdAccount=495,@IdAccountGroup=493,@Name='settu sundaram praveen tr',@Email='settusundarampraveen1@gabriels.net',
--@Phone='123456',@AllowOverwrite='Y'
	@IdContactGroup INT,
	@IdAgent VARCHAR(50),
	@IdAccount INT,
	@IdAccountGroup INT,
	@Name NVARCHAR(100),
	@Email NVARCHAR(150),
	@Phone VARCHAR(100),
	@IdLeadStatus INT = 10,
	@IdLeadType INT = 10,
	@LeadFlag VARCHAR(MAX) = '',
	@ExtraInfo varchar(MAX) = '[]',
	@Tag VARCHAR(MAX) = '',
	@IdParentContact INT = 0,
	@ShowResult CHAR(1) = 'Y',
	@AutoConvertToLead CHAR(1) = 'N',
	@Notes VARCHAR(MAX) = NULL,
	@ExternalSyncId VARCHAR(500) = NULL,
	@DateModified DATETIME = NULL,
	@AllowOverwrite CHAR(1) = 'N',
	@ContactFlag VARCHAR(200) = NULL,
	@ContactType VARCHAR(100)=NULl,
	@Consultant VARCHAR(200)=NULL,
	@Budget Decimal(14,2)=0
AS
BEGIN	

	DECLARE @IdContact INT
	DECLARE @ErrorMessage VARCHAR(4000)
	DECLARE @IdLead INT,@IdWebsite INT,
	@UnSubscribed bit=0,
	@MinId INT=0,
	@MaxId INT=0,
	@TagValue VARCHAR(100)


	CREATE TABLE #Tag(IdNo INT,TagName VARCHAR(100))

	INSERT INTO #Tag (IdNo, TagName)
	SELECT
		IdNo		= a.Id,
		TagName		= a.Value
	FROM dbo.Split(@Tag,',') a
	--WHERE ISNULL(a.Value,'') <> ''

	SELECT @MinId=MIN(IdNo),@MaxId=MAX(IdNo) FROM #Tag

	---------------------------------------------------
	-- Check Contact Exists
	---------------------------------------------------
	
	SELECT @IdContact = IdContact
	FROM dbo.Contact 
	WHERE ISNULL(Email,'') = ISNULL(@Email,'')
		AND (ISNULL(Name,'') = ISNULL(@Name,'') OR (@AllowOverwrite='Y' AND ISNULL(@Email,'')<>''))
		AND IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup
		AND ISNULL(IdAgent,'') = ISNULL(@IdAgent,'')
		AND Active = 'Y'			

	SELECT @IdWebsite=IdWebsite FROM Cache_ParentAccounts  
	WHERE IdAccountGroup=@IdAccountGroup
	AND IdAccount=dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount)

	IF @IdWebsite=258 AND 
	EXISTS(SELECT 1 FROM Configuration_UnsubscribedEmails WITH(NOLOCK) 
	WHERE IdWebsite=@IdWebsite
	AND Email=@Email)
	SET @UnSubscribed=1
	

	---------------------------------------------------
	-- Contact Exists
	---------------------------------------------------

	IF @AllowOverwrite='Y' AND ISNULL(@IdContact,'')<>'' AND ISNULL(@Email,'')<>''
	BEGIN

	UPDATE dbo.Contact SET Name=ISNULL(@Name,Name),
							Phone=ISNULL(@Phone,Phone),
							ExtraInfo=ISNULL(@ExtraInfo,ExtraInfo)
							--Tag=ISNULL(@Tag,Tag)
	WHERE IdContact=@IdContact


	WHILE @MinId<=@MaxID
BEGIN

SELECT @TagValue=TagName FROM #Tag WHERE IdNo=@MinId
 
IF EXISTS(SELECT 1 FROM dbo.ContactTag WHERE IdContact=@IdContact and Tag=@TagValue and active=0)
UPDATE ContactTag Set Active=1 WHERE IdContact=@IdContact and Tag=@TagValue and active=0
ELSE
IF NOT EXISTS(SELECT 1 FROM dbo.ContactTag WHERE IdContact=@IdContact and Tag=@TagValue)
INSERT INTO ContactTag VALUES(@IdContact,@TagValue,1)

SET @MinId=@MinId+1

END

Update ContactTag Set Active=0 
WHERE IdContact =@IdContact
AND Tag Not In(SELECT TagName FROM #Tag) AND ISNULL(Tag,'')<>''



	SET @ErrorMessage='Contact Updated'

	END

	ELSE 
	BEGIN
	
	IF @IdContact IS NULL  AND @AllowOverwrite='N'
		BEGIN

			---------------------------------------------------
			-- Check Duplicate Lead Exists
			---------------------------------------------------
	
			IF @AutoConvertToLead = 'Y'
				BEGIN
					IF EXISTS (SELECT *
							   FROM dbo.Contact a
									INNER JOIN dbo.Lead b
										ON a.IdContact = b.IdContact
							   WHERE ISNULL(a.Email,'') = ISNULL(@Email,'')
									AND ISNULL(a.Name,'') = ISNULL(@Name,'')
									AND a.IdAccount = @IdAccount
									AND a.IdAccountGroup = @IdAccountGroup
									AND a.IdAgent= CASE WHEN @IdWebsite IN(479,470,279) THEN @IdAgent ELSE a.IdAgent END
									AND b.IdLeadStatus > 0
									AND a.Active = 'Y')
					BEGIN
						SET @IdContact = -1
						SET @ErrorMessage = 'Duplicated Lead : ' + @Name + ' / ' + @Email
					END 
				END


			---------------------------------------------------
			-- No Duplicate Lead Exists
			---------------------------------------------------
			
			IF @IdContact IS NULL AND @UnSubscribed=0
				BEGIN
				
					---------------------------------------------------
					-- Create Contact
					---------------------------------------------------

					IF @IdParentContact IS NOT NULL
						BEGIN
							SELECT @IdAgent = ISNULL(@IdAgent, IdAgent)
							FROM dbo.Contact
							WHERE IdContact = @IdParentContact
						END

					
					INSERT INTO dbo.Contact
					(
						IdContactGroup, IdParentContact, IdAgent, IdAccount, IdAccountGroup, Name, Email, Phone,
						ExtraInfo, DateCreated, Active, ExternalSyncId, DateModified, ContactFlag,
						ContactType,Consultant,Budget
					)
					VALUES
					(
						@IdContactGroup,
						@IdParentContact,
						ISNULL(@IdAgent,''),
						@IdAccount,
						@IdAccountGroup,
						ISNULL(@Name,''),
						ISNULL(@Email,''),
						ISNULL(@Phone,''),
						@ExtraInfo , -- ExtraInfo - varchar(max)
						--@Tag,
						GETDATE(), -- DateCreated - datetime
						'Y',  -- Active - char(1)
						@ExternalSyncId,
						ISNULL(@DateModified, GETDATE()),
						ISNULL(@ContactFlag,''),
						ISNULL(@ContactType,''),
						ISNULL(@Consultant,''),
						@Budget

					)


					SET @IdContact = SCOPE_IDENTITY()


					WHILE @MinId<=@MaxID
BEGIN

SELECT @TagValue=TagName FROM #Tag WHERE IdNo=@MinId
 
----UPDATE dbo.Contact SET TAG=CASE WHEN ISNULL(TAG,'')='' THEN @TagValue ELSE TAG+','+@TagValue END
----WHERE IdAccountGroup=@IdAccountGroup AND IdAccount=@IdAccount AND IdAgent=ISNULL(@IdAgent,IdAgent)
----AND (',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, IdContact) + ',%')
----AND ISNULL(TAG,'') NOT LIKE '%'+@TagValue+'%'
IF EXISTS(SELECT 1 FROM dbo.ContactTag WHERE IdContact=@IdContact and Tag=@TagValue and active=0)
UPDATE ContactTag Set Active=1 WHERE IdContact=@IdContact and Tag=@TagValue and active=0
ELSE
IF NOT EXISTS(SELECT 1 FROM dbo.ContactTag WHERE IdContact=@IdContact and Tag=@TagValue)
INSERT INTO ContactTag VALUES(@IdContact,@TagValue,1)

SET @MinId=@MinId+1

END


					SET @ErrorMessage=''
					
					IF @IdAccountGroup = 514
						IF @AutoConvertToLead = 'N'
						BEGIN
							SET @IdLeadStatus = 10010 --Special Lead Status for BHHSNJ Contact
							SET @AutoConvertToLead = 'Y'
						END						

					---------------------------------------------------
					-- Create Lead
					---------------------------------------------------	
					
					IF @AutoConvertToLead = 'Y'
						BEGIN			
							INSERT INTO dbo.Lead
							(
								IdWebsite, IdContact, IdUser, IdLeadStatus, IdLeadType, LeadFlag
							)
							VALUES
							(
								0,							-- IdWebsite - int
								@IdContact,					-- IdContact - int
								0,							-- IdUser - int
								ISNULL(@IdLeadStatus, 10),	-- IdLeadStatus - int
								ISNULL(@IdLeadType, 40),	-- IdLeadType - int
								ISNULL(@LeadFlag, '')		-- LeadFlag - varchar(max)
							)			


							SET @IdLead = SCOPE_IDENTITY()


							DECLARE @BirthDate Date

	select @BirthDate=Convert(date,dbo.udf_CRM_GetExtraInfoKeyValue_Birthday(@ExtraInfo,'birthday'))

IF @BirthDate IS NOT NULL
BEGIN

DECLARE @CurrentYear INT,@CurrentMonth INT,@CurrentDay INT,@Birthday INT,@BirthMonth INT,@StartDate DateTime,@EndDate DateTime,@IdAppUser INT

SELECT @CurrentYear=DATEPART(year,getdate()),@CurrentMonth=DATEPART(month,getdate()),@CurrentDay=DATEPART(day,getdate())

SELECT @Birthday=DATEPART(day,@BirthDate),@BirthMonth=DATEPART(month,@BirthDate)

IF @CurrentMonth<=@BirthMonth
BEGIN

IF @CurrentDay<=@Birthday
BEGIN

SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday)+' 09:30:00')

END
ELSE
BEGIN

SET @CurrentYear=@CurrentYear+1
SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday)+' 09:30:00')

END
END

ELSE
BEGIN

SET @CurrentYear=@CurrentYear+1
SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday)+' 09:30:00')

END

SELECT @IdAppUser=IdAppUser
FROM AppUser
WHERE IdAccountGroup=@IdAccountGroup
AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)=@IdAccount
AND IdRecord=@IdAgent
AND Active='Y'

IF @IdAppUser IS NULL
SELECT @IdAppUser=IdAppUser
FROM AppUser
WHERE IdAccountGroup=@IdAccountGroup
AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)=@IdAccount
AND dbo.udf_IsUserAuthorized(IdAppUser, 'view-calendar') = 1
AND Active='Y'

EXEC usp_CRM_CreateCalendarEvent
								@IdAccountGroup = @IdAccountGroup,
								@IdAccount = @IdAccount,
								@IdAgent = @IdAgent,
								@IdAppUser=@IdAppUser, 
								@IdEventType = 10,
								@Title = 'Birthday',
								@Description = 'Birthday',
								@IsAllDay = 'N',
								@StartDate = @StartDate,
								@EndDate = @EndDate,
								@IsPrivate = 'Y',
								@IdLead = @IdLead,
								@Return=0

END



							EXEC usp_CRM_AppendLeadActivity
								@IdLead = @IdLead,
								@IdLeadContact = @IdContact,
								@ActivityType = 1000,
								@IdAgent = '',
								@IdRecord = '',
								@Comments = 'AUTO CONTACT CONVERT'
							
							IF ISNULL(@Notes, '') <> ''
								EXEC usp_CRM_AppendLeadActivity
									@IdLead = @IdLead,
									@IdLeadContact = @IdContact,
									@ActivityType = 30,
									@IdAgent = '',
									@IdRecord = '',
									@Comments = @Notes
						END						


					---------------------------------------------------
					---- Update Signatures
					-----------------------------------------------------	

					----Update two related signatures (Contact + Agent, Contact + No Agent)
					--DECLARE @IdAccountGroupList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccountGroup)	+ '^' + CONVERT(VARCHAR,@IdAccountGroup),
					--		@IdAccountList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccount) + '^' + CONVERT(VARCHAR,@IdAccount),
					--		@IdAgentList VARCHAR(MAX) = ISNULL(@IdAgent,'') + '^',
					--		@IdCacheTypeList VARCHAR(MAX) = '200^200',
					--		@SignatureList VARCHAR(MAX) = CONVERT(VARCHAR(100),NEWID()) + '^' + CONVERT(VARCHAR(100),NEWID())
					
					
					----Update two related signatures (Lead + Agent, Lead + No Agent)
					--IF @AutoConvertToLead = 'Y'
					--	BEGIN
					--		SET @IdAccountGroupList = @IdAccountGroupList + '^' + CONVERT(VARCHAR,@IdAccountGroup) + '^' + CONVERT(VARCHAR,@IdAccountGroup)
					--		SET @IdAccountList = @IdAccountList + '^' + CONVERT(VARCHAR,@IdAccount) + '^' + CONVERT(VARCHAR,@IdAccount)
					--		SET @IdAgentList = @IdAgentList + '^' + ISNULL(@IdAgent,'') + '^'
					--		SET @IdCacheTypeList = @IdCacheTypeList + '^100^100'
					--		SET @SignatureList = @SignatureList + '^' + CONVERT(VARCHAR(100),NEWID()) + '^' + CONVERT(VARCHAR(100),NEWID())
					--	END
						
					
					--EXEC usp_Utility_UpdateCacheSignatureList
					--		@IdAccountGroupList = @IdAccountGroupList,
					--		@IdAccountList = @IdAccountList,
					--		@IdAgentList = @IdAgentList,
					--		@IdCacheTypeList = @IdCacheTypeList,
					--		@SignatureList = @SignatureList							

				END 
		END


	---------------------------------------------------
	-- Contact Already Exists
	---------------------------------------------------
	
	ELSE
		BEGIN
		IF @AllowOverwrite='Y'
		SET @ErrorMessage = 'No Matching Contact for update : ' + @Name + ' / ' + @Email
		ELSE IF @UnSubscribed=1
		SET @ErrorMessage = 'The Contact email is already unsubscribed : ' +@Email
		ELSE
			SET @ErrorMessage = 'Duplicated Contact : ' + @Name + ' / ' + @Email		
		END

	END

	---------------------------------------------------
	-- Return Results
	---------------------------------------------------
		
	IF @ShowResult = 'Y'
		BEGIN
			SELECT ISNULL(@IdContact, -1) AS IdContact, ISNULL(@IdLead, -1) AS IdLead, @ErrorMessage AS ErrorMessage
		END

	
	RETURN @IdContact


END

GO

GRANT EXEC ON [dbo].[usp_CRM_CreateContact] TO [crm]