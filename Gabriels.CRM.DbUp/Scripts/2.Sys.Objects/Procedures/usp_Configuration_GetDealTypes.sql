SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetDealTypes') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetDealTypes
GO

CREATE PROCEDURE usp_Configuration_GetDealTypes @IdWebsite INT = NULL
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_DealTypes WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SELECT *
		FROM Configuration_DealTypes WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT *
		FROM Configuration_DealTypes WITH (NOLOCK)
		WHERE IdWebsite = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetDealTypes
	TO [crm]