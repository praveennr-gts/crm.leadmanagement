SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AOD_GetAssistantAvailabilityCalendar') IS NOT NULL
	DROP PROCEDURE usp_AOD_GetAssistantAvailabilityCalendar
GO

CREATE PROCEDURE [dbo].[usp_AOD_GetAssistantAvailabilityCalendar]
@IdAppUserContext INT

AS
BEGIN

DECLARE @IdAppUser INT

SELECT @IdAppUser=IdAppUser 
FROM dbo.AppUser_Contexts 
WHERE IdAppUserContext=@IdAppUserContext

SELECT	IdAvailability, 
	IdAppUser,
	Title,
	StartDate,
	EndDate,
	AvailabilityType
FROM AOD_AssistantAvailability
WHERE IdAppUser=@IdAppUser
AND Active=1

END

GO

GRANT EXEC
	ON [dbo].usp_AOD_GetAssistantAvailabilityCalendar
	TO [crm]

