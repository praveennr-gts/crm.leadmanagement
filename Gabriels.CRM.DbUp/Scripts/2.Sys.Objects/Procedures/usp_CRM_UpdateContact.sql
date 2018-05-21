SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateContact') IS NOT NULL
    DROP PROCEDURE usp_CRM_UpdateContact
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateContact]
	@IdContact INT,
	@SubscribedToEmails BIT = NULL,
	@IdContactGroup INT = NULL,
	@Name NVARCHAR(100) = NULL,
	@ExtraInfo VARCHAR(MAX) = NULL,
	@Tag VARCHAR(MAX) = NULL,
	@Active Bit = 1,
	@ExternalSyncId VARCHAR(500) = NULL,
	@IdAgent VARCHAR(500) = NULL,
	@AuthenticationToken VARCHAR(500) = NULL,
	@ContactType VARCHAR(100)=NULL,
	@Consultant VARCHAR(200)=NULL,
	@Budget Decimal(14,2)=NULL,
	@Title Varchar(32)=NULL,
	@Birthday Date= NULL,
	@Anniversary Date=NULL,
	@IdCompany INT=NULL,
	@IdPurchaseType INT=NULL,
	@PurchaseDate Date=NULL,
	@DateModified DateTime= NULL,
	@Phone Varchar(128)=NULL,
	@Email Varchar(128)=NULL,
	@Notes Varchar(Max)=NULL,
	@Website Varchar(255)=NULL,
	@OfficeLocation Varchar(255)=NULL


AS
BEGIN

Set NoCount On;

	DECLARE	@IdUser VARCHAR(500),
			@IdAccount INT,
			@IdAccountGroup INT,
			@MinId INT,
			@MaxId INT,
			@TagValue VARCHAR(100),
			@Idlead INT,
			@ExistingExtraInfo VARCHAR(MAX),
			@ExistingBirthDate Date,
			@NewBirthDate Date,
			@EventName Varchar(1000)
		
		SELECT @Idlead=IdLead 
	FROM Lead
	WHERE IdContact=@IdContact

	SELECT @ExistingExtraInfo=Extrainfo
	FROM Contact
	WHERE IdContact=@IdContact

	---Update CalendarEvent set IdEventStatus=-10 where idlead=@Idlead And (Title like '%Birthday%' OR Title like '%Anniversary%' OR Title like '%purchase type%')

	---select @ExistingBirthDate=Convert(date,dbo.udf_CRM_GetExtraInfoKeyValue_Birthday(@ExistingExtraInfo,'birthday'))

	----select @NewBirthDate=Convert(date,dbo.udf_CRM_GetExtraInfoKeyValue_Birthday(@ExtraInfo,'birthday'))


	SELECT
	@IdAccount = IdAccount,
	@IdAccountGroup = IdAccountGroup,
	@IdUser	= CASE WHEN RecordType = 2 THEN IdRecord ELSE NULL END
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)


		DECLARE @BirthDate Date,@CurrentYear INT,@CurrentMonth INT,@CurrentDay INT,@StartDate DateTime,@EndDate DateTime,@IdAppUser INT

	select @BirthDate=@Birthday

IF @Birthday IS NOT NULL
BEGIN

Update CalendarEvent set IdEventStatus=-10 where idlead=@Idlead And Title like '%Birthday%'

DECLARE @Birthday1 INT,@BirthMonth INT

SELECT @CurrentYear=DATEPART(year,getdate()),@CurrentMonth=DATEPART(month,getdate()),@CurrentDay=DATEPART(day,getdate())

SELECT @Birthday1=DATEPART(day,@Birthday),@BirthMonth=DATEPART(month,@Birthday)

IF @CurrentMonth<=@BirthMonth
BEGIN

IF @CurrentDay<=@Birthday1
BEGIN

SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday1)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday1)+' 09:30:00')

END
ELSE
BEGIN

SET @CurrentYear=@CurrentYear+1
SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday1)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday1)+' 09:30:00')

END
END

ELSE
BEGIN

SET @CurrentYear=@CurrentYear+1
SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday1)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@BirthMonth)+'-'+convert(varchar,@Birthday1)+' 09:30:00')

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


SET @EventName=@Name+' Birthday'


EXEC usp_CRM_CreateCalendarEvent
								@IdAccountGroup = @IdAccountGroup,
								@IdAccount = @IdAccount,
								@IdAgent = @IdAgent,
								@IdAppUser=@IdAppUser, 
								@IdEventType = 10,
								@Title = @EventName,
								@Description = @EventName,
								@IsAllDay = 'N',
								@StartDate = @StartDate,
								@EndDate = @EndDate,
								@IsPrivate = 'Y',
								@IdLead = @IdLead,
								@Return=0

END


IF @Anniversary IS NOT NULL
BEGIN

Update CalendarEvent set IdEventStatus=-10 where idlead=@Idlead And Title like '%Anniversary%'

DECLARE @AnniversaryDay INT,@AnniversaryMonth INT

SELECT @CurrentYear=DATEPART(year,getdate()),@CurrentMonth=DATEPART(month,getdate()),@CurrentDay=DATEPART(day,getdate())

SELECT @AnniversaryDay=DATEPART(day,@Anniversary),@AnniversaryMonth=DATEPART(month,@Anniversary)

IF @CurrentMonth<=@AnniversaryMonth
BEGIN

IF @CurrentDay<=@AnniversaryDay
BEGIN

SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@AnniversaryMonth)+'-'+convert(varchar,@AnniversaryDay)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@AnniversaryMonth)+'-'+convert(varchar,@AnniversaryDay)+' 09:30:00')

END
ELSE
BEGIN

SET @CurrentYear=@CurrentYear+1
SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@AnniversaryMonth)+'-'+convert(varchar,@AnniversaryDay)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@AnniversaryMonth)+'-'+convert(varchar,@AnniversaryDay)+' 09:30:00')

END
END

ELSE
BEGIN

SET @CurrentYear=@CurrentYear+1
SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@AnniversaryMonth)+'-'+convert(varchar,@AnniversaryDay)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@AnniversaryMonth)+'-'+convert(varchar,@AnniversaryDay)+' 09:30:00')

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


SET @EventName=@Name+' Anniversary'


EXEC usp_CRM_CreateCalendarEvent
								@IdAccountGroup = @IdAccountGroup,
								@IdAccount = @IdAccount,
								@IdAgent = @IdAgent,
								@IdAppUser=@IdAppUser, 
								@IdEventType = 10,
								@Title = @EventName,
								@Description = @EventName,
								@IsAllDay = 'N',
								@StartDate = @StartDate,
								@EndDate = @EndDate,
								@IsPrivate = 'Y',
								@IdLead = @IdLead,
								@Return=0

END



IF @PurchaseDate IS NOT NULL
BEGIN


Update CalendarEvent set IdEventStatus=-10 where idlead=@Idlead And Title like '%purchase%'


DECLARE @PurchaseDay INT,@PurchaseMonth INT

SELECT @CurrentYear=DATEPART(year,getdate()),@CurrentMonth=DATEPART(month,getdate()),@CurrentDay=DATEPART(day,getdate())

SELECT @PurchaseDay=DATEPART(day,@PurchaseDate),@PurchaseMonth=DATEPART(month,@PurchaseDate)

IF @CurrentMonth<=@PurchaseMonth
BEGIN

IF @CurrentDay<=@PurchaseDay
BEGIN

SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@PurchaseMonth)+'-'+convert(varchar,@PurchaseDay)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@PurchaseMonth)+'-'+convert(varchar,@PurchaseDay)+' 09:30:00')

END
ELSE
BEGIN

SET @CurrentYear=@CurrentYear+1
SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@PurchaseMonth)+'-'+convert(varchar,@PurchaseDay)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@PurchaseMonth)+'-'+convert(varchar,@PurchaseDay)+' 09:30:00')

END
END

ELSE
BEGIN

SET @CurrentYear=@CurrentYear+1
SELECT @StartDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@PurchaseMonth)+'-'+convert(varchar,@PurchaseMonth)+' 09:00:00')
SELECT @EndDate=CONVERT(DATETIME,convert(varchar,@CurrentYear)+'-'+convert(varchar,@PurchaseMonth)+'-'+convert(varchar,@PurchaseMonth)+' 09:30:00')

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


SET @EventName=CASE WHEN @IdPurchaseType=1 THEN @Name+' Home Purchase Date for "Home" purchase type'
					WHEN @IdPurchaseType=2 THEN @Name+' Lease/Rent Date for "Lease/Rent" purchase type'
					ELSE @Name+ 'Purchase Date' END


EXEC usp_CRM_CreateCalendarEvent
								@IdAccountGroup = @IdAccountGroup,
								@IdAccount = @IdAccount,
								@IdAgent = @IdAgent,
								@IdAppUser=@IdAppUser, 
								@IdEventType = 10,
								@Title = @EventName,
								@Description = @EventName,
								@IsAllDay = 'N',
								@StartDate = @StartDate,
								@EndDate = @EndDate,
								@IsPrivate = 'Y',
								@IdLead = @IdLead,
								@Return=0

END



	

	

	SELECT IdAgent INTO #Cache_AgentTeamIdAgents
	FROM dbo.TeamAgentAssociation
	WHERE IdTeam IN (
		SELECT a.IdTeam FROM dbo.TeamAgentAssociation a
		INNER JOIN dbo.Team b ON a.IdTeam = b.IdTeam
		WHERE a.IdAgent = ISNULL(@IdUser,'') AND a.IsTeamLeader = 'Y' 
		AND b.IdAccountGroup = @IdAccountGroup 
	)	


	CREATE TABLE #Tag(IdNo INT,TagName VARCHAR(100))

INSERT INTO #Tag (IdNo, TagName)
	SELECT
		IdNo		= a.Id,
		TagName		= a.Value
	FROM dbo.Split(@Tag,',') a
	WHERE ISNULL(a.Value,'') <> ''


	SELECT @MinId=MIN(IdNo),@MaxId=MAX(IdNo) FROM #Tag

	--------------------------------------
	-- Update Contact
	--------------------------------------

	UPDATE dbo.Contact
	SET IdContactGroup = ISNULL(@IdContactGroup, IdContactGroup),
		Name = COALESCE(@Name, Name, ''),	
		SubscribedToEmails = ISNULL(@SubscribedToEmails, SubscribedToEmails),
		ExtraInfo = ISNULL(@ExtraInfo, ExtraInfo),
		Active = ISNULL(@Active, Active),
		DateModified =  @DateModified,
		ExternalSyncId = ISNULL(@ExternalSyncId, ExternalSyncId),
		IdAgent = ISNULL(@IdAgent, IdAgent),
		Consultant	= ISNULL(@Consultant,Consultant),
		Budget		= ISNULL(@Budget,Budget),
		Title		= ISNULL(@Title,Title),
		Birthday	= ISNULL(@Birthday,Birthday),
		Anniversary = ISNULL(@Anniversary,Anniversary),
		IdCompany	= ISNULL(@IdCompany,IdCompany),
		IdPurchaseType = ISNULL(@IdPurchaseType,IdPurchaseType),
		PurchaseDate = ISNULL(@PurchaseDate ,PurchaseDate),
		Notes=ISNULL(@Notes,Notes),
		Website=ISNULL(@Website,Website),
		OfficeLocation=ISNULL(@OfficeLocation,OfficeLocation)
	WHERE IdContact = @IdContact
		AND (IdAgent=ISNULL(@IdUser,IdAgent) OR IdAgent IN (Select IdAgent from #Cache_AgentTeamIdAgents))
		AND (IdAccount = @IdAccount OR @IdAccount = 0)
		AND IdAccountGroup = @IdAccountGroup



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


IF @Tag IS NOT NULL
Update ContactTag Set Active=0 
WHERE IdContact =@IdContact
AND Tag Not In(SELECT TagName FROM #Tag) AND ISNULL(Tag,'')<>''


	Create Table #Email(IdEmail Int Identity(1,1),Email Varchar(100))

	INSERT INTO #Email (Email)
	SELECT
		Email		= a.Value
	FROM dbo.Split(@Email,'^') a
	WHERE ISNULL(a.Value,'') <> ''



	Insert Into ContactEmails(IdContact,Email,Verified,[Primary])
	Select @Idcontact,Email,0,0
	From #Email 
	Where Email not in(
						Select Email from ContactEmails Where IdContact=@IdContact)


	Create Table #Phone(IdPhone Int Identity(1,1),Phone Varchar(100))

	INSERT INTO #Phone (Phone)
	SELECT
		Phone		= a.Value
	FROM dbo.Split(@Phone,'^') a
	WHERE ISNULL(a.Value,'') <> ''


	

	Insert Into ContactPhones(Idcontact,IdPhoneType,Phone,Verified,[Primary])
	Select @IdContact,0,Phone,0,0
	From #Phone
	Where Phone not in(
						Select Phone from ContactPhones Where IdContact=@IdContact)

	IF ISNULL(@ContactType,'')<>''
	Begin

	Delete from ContactTypes WHERE idContact=@IdContact
	
	Insert Into  ContactTypes
	SELECT
		@IdContact,ContactType		= Convert(int,a.Value)
	FROM dbo.Split(@ContactType,'^') a
	WHERE ISNULL(a.Value,'') <> ''

	END


END

GO

GRANT EXEC ON [dbo].[usp_CRM_UpdateContact] TO [crm]