SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetDealTypesStatuses] @IdWebsite INT = NULL
	,@IsAdminUser BIT = 0
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_DealTypes
			WHERE IdWebsite = @IdWebsite
			)
		SELECT T.*
			,S.IdDealStatus Statuses_IdDealStatus
			,S.Name Statuses_Name
			,S.Description Statuses_Description
		FROM Configuration_DealTypes T
		INNER JOIN Configuration_DealTypesStatuses TS ON T.IdDealType = TS.IdDealType
		INNER JOIN Configuration_DealStatuses S ON S.IdDealStatus = TS.IdDealStatus
		WHERE S.IdWebsite = @IdWebsite
			AND T.IdWebsite = @IdWebsite
			AND TS.IdWebsite = @IdWebsite
			AND (
				(
					1 = CASE 
						WHEN (@IsAdminUser = 1)
							THEN 1
						END
					)
				OR (
					@IsAdminUser = 0
					AND T.IsAdmin = 0
					)
				)
	ELSE
		SELECT T.*
			,S.IdDealStatus Statuses_IdDealStatus
			,S.Name Statuses_Name
			,S.Description Statuses_Description
		FROM Configuration_DealTypes T
		INNER JOIN Configuration_DealTypesStatuses TS ON T.IdDealType = TS.IdDealType
		INNER JOIN Configuration_DealStatuses S ON S.IdDealStatus = TS.IdDealStatus
		WHERE S.IdWebsite = 0
			AND T.IdWebsite = 0
			AND TS.IdWebsite = 0
END
GO

GRANT EXECUTE
	ON [dbo].[usp_Configuration_GetDealTypesStatuses]
	TO [crm]