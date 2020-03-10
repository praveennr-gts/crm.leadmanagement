SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_RemoveContactFamilyMember') IS NOT NULL
	DROP PROCEDURE usp_RemoveContactFamilyMember
GO

CREATE procedure [dbo].[usp_RemoveContactFamilyMember]
@IdContactFamilyMember INT

As
Begin

Set NoCount On;

Begin Try

Declare @Birthday date,@IdContact INT,@MemberName Varchar(32),@IdLead INT

Select @Birthday=Birthday,@MemberName=ISNULL(FirstName,'')+' '+ISNULL(LastName,''),@IdContact=IdContact
FROM ContactFamilyMembers Where IdContactFamilyMember=@IdContactFamilyMember

Delete from ContactFamilyMembers Where IdContactFamilyMember=@IdContactFamilyMember

IF ISNULL(@Birthday,'') <> ''
Begin

Declare @ContactName Varchar(32),@DeleteEventName Varchar(200)

Select @ContactName=ISNULL(Firstname,'')+' '+ISNULL(LastName,'') from Contact Where IdContact=@IdContact

Select @IdLead=Idlead from lead where IdContact=@IdContact

SET @DeleteEventName=@ContactName+'-'+@MemberName+' '+'Family Member Birthday'

Delete from CalendarEvent where Idlead=@IdLead and title=@DeleteEventName

end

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
	ON [dbo].usp_RemoveContactFamilyMember
	TO [crm]
