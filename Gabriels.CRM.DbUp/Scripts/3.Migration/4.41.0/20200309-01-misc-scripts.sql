--DROP usp_CRM_GetDEConsultantsAndManagers AS WE USE GetDECityRealtyConsultantsAndManagers INSTEAD
IF OBJECT_ID('usp_CRM_GetDEConsultantsAndManagers') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDEConsultantsAndManagers
GO