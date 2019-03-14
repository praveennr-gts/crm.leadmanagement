SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_GetCustomFilter') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetCustomFilter
GO

CREATE PROCEDURE [dbo].[usp_Listing_GetCustomFilter] @IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_Website_Listing_CustomFilters
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
			)
		SELECT a.IdFilter
			,NAME
			,Description
		FROM dbo.Listing_CustomFilter a
		INNER JOIN Configuration_Website_Listing_CustomFilters b ON a.IdFilter = b.Idfilter
		WHERE b.IdAccountGroup = @IdAccountGroup
			AND b.IdAccount = @IdAccount
	ELSE
		SELECT a.IdFilter
			,NAME
			,Description
		FROM dbo.Listing_CustomFilter a
		INNER JOIN Configuration_Website_Listing_CustomFilters b ON a.IdFilter = b.Idfilter
		WHERE b.IdAccountGroup = 0
			AND b.IdAccount = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_GetCustomFilter
	TO [crm]