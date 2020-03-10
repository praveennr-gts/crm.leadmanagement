
IF OBJECT_ID('usp_CRM_GetDEConsultants') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDEConsultants
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDEConsultants] @IdAppUserContext INT
AS
BEGIN

	DECLARE @MaxNoOfAgents INT = (SELECT COUNT(*) FROM Appuser WHERE Active = 'Y')

	IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1)
	BEGIN
		EXEC usp_CRM_GetDECityRealtyAgents @IdAppUserContext, NULL, @MaxNoOfAgents
	END
	ELSE IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1)
	BEGIN
		EXEC usp_CRM_GetDEClearingCenterAgents @IdAppUserContext, NULL, @MaxNoOfAgents
	END
    
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDEConsultants
	TO [crm]