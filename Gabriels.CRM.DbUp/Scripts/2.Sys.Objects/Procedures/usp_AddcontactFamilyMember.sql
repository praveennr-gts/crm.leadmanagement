SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AddContactFamilyMember') IS NOT NULL
	DROP PROCEDURE usp_AddContactFamilyMember
GO

CREATE Procedure [dbo].[usp_AddContactFamilyMember]
@IdContact Int,
@FirstName Varchar(32),
@LastName Varchar(32),
@IdContactRelationshipType Int,
@Birthday Date=NULL,
@Notes Varchar(Max)=NULL

As
Begin

Declare @IdContactFamilyMember Int

Set NoCount On;


Insert into ContactFamilyMembers(IdContact,FirstName,LastName,Name,IdContactRelationshipType,Birthday,Notes)
Select @IdContact,@FirstName,@LastName,@FirstName+' '+@LastName,@IdContactRelationshipType,@Birthday,@Notes

SET @IdContactFamilyMember=SCOPE_IDENTITY()

IF ISNULL(@Birthday,'')<>''
Begin

Declare @IdAgent Varchar(30),@IdAccountGroup INT,@IdAccount INT,@IdAppUser INT,
@ContactName Varchar(100),@CalendarTitle Varchar(500),@IdLead INT

Select @IdAgent=IdAgent,@IdAccountGroup=IdAccountGroup,@IdAccount=IdAccount,@ContactName=FirstName+' '+LastName
FROM Contact Where IdContact=@IdContact

Select @IdLead=IdLead From Lead where IdContact=@IdContact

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


---Select @IdContactFamilyMember as  IdContactFamilyMember

End

GO

GRANT EXEC
	ON [dbo].usp_AddContactFamilyMember
	TO [crm]

