SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetDealTypesStatuses') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetDealTypesStatuses
GO

CREATE PROCEDURE usp_Configuration_GetDealTypesStatuses @IdWebsite INT = NULL
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_DealTypes 
			WHERE IdWebsite = @IdWebsite
			)
		SELECT T.*,
				S.IdDealStatus Statuses_IdDealStatus,
				S.Name Statuses_Name,
				S.Description Statuses_Description

		FROM  Configuration_DealTypes T INNER JOIN Configuration_DealTypesStatuses TS ON T.IdDealType = TS.IdDealType
		INNER JOIN Configuration_DealStatuses S ON S.IdDealStatus = TS.IdDealStatus
		WHERE S.IdWebsite = @IdWebsite AND T.IdWebsite = @IdWebsite AND TS.IdWebsite = @IdWebsite
	ELSE
		SELECT T.*,
				S.IdDealStatus Statuses_IdDealStatus,
				S.Name Statuses_Name,
				S.Description Statuses_Description

		FROM  Configuration_DealTypes T INNER JOIN Configuration_DealTypesStatuses TS ON T.IdDealType = TS.IdDealType
		INNER JOIN Configuration_DealStatuses S ON S.IdDealStatus = TS.IdDealStatus
		WHERE S.IdWebsite = 0 AND T.IdWebsite = 0 AND TS.IdWebsite = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetDealTypesStatuses
	TO [crm]