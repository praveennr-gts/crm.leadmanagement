SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetDealStatusesTypes') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetDealStatusesTypes
GO

CREATE PROCEDURE usp_Configuration_GetDealStatusesTypes @IdWebsite INT = NULL
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_DealStatuses 
			WHERE IdWebsite = @IdWebsite
			)
		SELECT S.*,
				T.IdDealType Types_IdDealType,
				T.Name Types_Name,
				T.Description Types_Description
		FROM Configuration_DealStatuses S INNER JOIN Configuration_DealTypesStatuses TS ON S.IdDealStatus = TS.IdDealStatus
		INNER JOIN Configuration_DealTypes T ON T.IdDealType = TS.IdDealType
		WHERE S.IdWebsite = @IdWebsite
	ELSE
		SELECT S.*,
				T.IdDealType Types_IdDealType,
				T.Name Types_Name,
				T.Description Types_Description
		FROM Configuration_DealStatuses S INNER JOIN Configuration_DealTypesStatuses TS ON S.IdDealStatus = TS.IdDealStatus
		INNER JOIN Configuration_DealTypes T ON T.IdDealType = TS.IdDealType
		WHERE S.IdWebsite = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetDealStatusesTypes
	TO [crm]