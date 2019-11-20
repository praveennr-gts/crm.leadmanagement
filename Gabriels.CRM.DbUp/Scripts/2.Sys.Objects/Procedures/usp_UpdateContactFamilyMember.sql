SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_UpdateContactFamilyMember') IS NOT NULL
	DROP PROCEDURE usp_UpdateContactFamilyMember
GO

CREATE Procedure [dbo].[usp_UpdateContactFamilyMember]
@IdContactFamilyMember INT,
@FirstName Varchar(32),
@LastName Varchar(32),
@IdContactRelationshipType INT,
@Birthday Date=NULL,
@Notes Varchar(max)=NULL

As
Begin

Set NoCount on;

Begin Try

Declare @ExistingBirthday Date,@ExistingMemberName Varchar(32),@IdContact INT,@IdLead INT,@ContactName Varchar(32)

Select @ExistingBirthday=Birthday,@ExistingMemberName=ISNULL(FirstName,'')+' '+ISNULL(LastName,''),@IdContact=IdContact 
From ContactFamilyMembers Where IdContactFamilyMember=@IdContactFamilyMember

Update ContactFamilyMembers
Set FirstName=IsNull(@FirstName,FirstName),
LastName=IsNull(@LastName,LastName),
IdContactRelationshipType=@IdContactRelationshipType,
Birthday=@Birthday,
Notes=@Notes
Where IdContactFamilyMember=@IdContactFamilyMember

Select @ContactName=ISNULL(Firstname,'')+' '+ISNULL(LastName,'') from Contact Where IdContact=@IdContact

Select @IdLead=Idlead from lead where IdContact=@IdContact

IF ISNULL(@ExistingBirthday,'')<>''
Begin

Declare @DeleteEventName Varchar(200)

SET @DeleteEventName=@ContactName+'-'+@ExistingMemberName+' '+'Family Member Birthday'

Delete from CalendarEvent where Idlead=@IdLead and title=@DeleteEventName

end

IF ISNULL(@Birthday,'')<>''
Begin

Declare @IdAgent Varchar(30),@IdAccountGroup INT,@IdAccount INT,@IdAppUser INT,
@CalendarTitle Varchar(500)

Select @IdAgent=IdAgent,@IdAccountGroup=IdAccountGroup,@IdAccount=IdAccount,@ContactName=ISNULL(Firstname,'')+' '+ISNULL(LastName,'')
FROM Contact Where IdContact=@IdContact

Select @IdAppUser=IdAppuser
From AppUser Where IdAccountGroup=@IdAccountGroup 
AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)=@IdAccount
AND IdRecord=@IdAgent AND Active='Y'

If @IdAppUser>0
Begin

DECLARE @CurrentYear INT,@CurrentMonth INT,@CurrentDay INT,@Birthday1 INT,@BirthMonth INT,@StartDate DateTime,@EndDate DateTime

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


SET @CalendarTitle=@ContactName+'-'+@FirstName+' '+@LastName+' '+'Family Member Birthday'


EXEC usp_CRM_CreateCalendarEvent
								@IdAccountGroup = @IdAccountGroup,
								@IdAccount = @IdAccount,
								@IdAgent = @IdAgent,
								@IdAppUser=@IdAppUser, 
								@IdEventType = 10,
								@Title = @CalendarTitle,
								@Description = @CalendarTitle,
								@IsAllDay = 'N',
								@StartDate = @StartDate,
								@EndDate = @EndDate,
								@IsPrivate = 'Y',
								@IdLead = @IdLead,
								@Return=0

END

END

RETURN 1
    END TRY
    
    BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);
		SELECT @ErrorMessage = ERROR_MESSAGE();
		RAISERROR (@ErrorMessage, 16, 1);
		
		RETURN 0
    END CATCH

END

GO

GRANT EXEC
	ON [dbo].usp_UpdateContactFamilyMember
	TO [crm]