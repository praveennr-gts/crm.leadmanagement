SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_EnterListings_CheckIfMLSIdIsAvailable] @IdAppUserContext INT
	,@IdMLS NVARCHAR(100)
AS
BEGIN
	DECLARE @IdAccountGroup INT

	SELECT @IdAccountGroup = IdAccountGroup
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM EnterListings_ManuallyEntered
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdMLS = @IdMLS
			)
	BEGIN
		SELECT 1 AS Result
	END
	ELSE
	BEGIN
		SELECT 0 AS Result
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_EnterListings_CheckIfMLSIdIsAvailable]
	TO [crm]