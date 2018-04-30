SET ANSI_NULLS ON
GO

IF OBJECT_ID('usp_AOD_GetAssistantAvailabilityCalendarAdminView') IS NOT NULL
    DROP PROCEDURE usp_AOD_GetAssistantAvailabilityCalendarAdminView
GO

CREATE PROCEDURE [dbo].[usp_AOD_GetAssistantAvailabilityCalendarAdminView]
@IdAppUser INT

AS
BEGIN

	SET NOCOUNT ON;

	SELECT	a.IdAvailability, 
			a.IdAppUser,
			b.FirstName+' '+b.LastName as Name,
			a.Title,
			a.StartDate,
			a.EndDate,
			a.AvailabilityType AvailabilityType
	FROM AOD_AssistantAvailability a INNER JOIN AppUser b ON a.IdAppUser=b.IdAppUser
	WHERE b.IdAccountGroup=10 AND dbo.udf_CRM_GetPrimaryAccount(b.IdAccountGroup,b.IdAccount)=948 AND a.Active=1

END


GO

GRANT EXEC ON [dbo].[usp_AOD_GetAssistantAvailabilityCalendarAdminView] TO [crm]