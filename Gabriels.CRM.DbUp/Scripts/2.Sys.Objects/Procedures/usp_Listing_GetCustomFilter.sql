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
			FROM Listing_CustomFilter
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
			)
		SELECT IdFilter
			,Name
			,Description
		FROM dbo.Listing_CustomFilter
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	ELSE
		SELECT IdFilter
			,Name
			,Description
		FROM dbo.Listing_CustomFilter
		WHERE IdAccountGroup = 0
			AND IdAccount = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_GetCustomFilter
	TO [crm]