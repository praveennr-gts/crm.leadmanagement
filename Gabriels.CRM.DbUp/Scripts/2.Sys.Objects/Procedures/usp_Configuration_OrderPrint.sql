SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_OrderPrint') IS NOT NULL
	DROP PROCEDURE usp_Configuration_OrderPrint
GO

CREATE PROCEDURE [dbo].[usp_Configuration_OrderPrint] @IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT 1
			FROM Configuration_OrderPrint WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT Environment
			,AuthNetLoginId
			,AuthNetTransKey
		FROM Configuration_OrderPrint WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		SELECT Environment
			,AuthNetLoginId
			,AuthNetTransKey
		FROM Configuration_OrderPrint WITH (NOLOCK)
		WHERE IdWebsite = 0
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_Configuration_OrderPrint]
	TO [crm]