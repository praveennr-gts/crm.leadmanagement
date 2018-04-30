SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AOD_GetAssistants') IS NOT NULL
    DROP PROCEDURE usp_AOD_GetAssistants
GO

CREATE PROCEDURE [dbo].[usp_AOD_GetAssistants]
@IdAppUser INT

AS
BEGIN

	SET NOCOUNT ON;
	
	SELECT	
		a.IdAppUser,
		a.FirstName+' '+a.LastName as Name
	FROM dbo.AppUser a
	WHERE a.IdAccountGroup=10 AND dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup,a.IdAccount)=948 AND a.Active='Y'

END


GO

GRANT EXEC ON [dbo].[usp_AOD_GetAssistants] TO [crm]