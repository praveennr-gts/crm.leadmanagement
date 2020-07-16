SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_CRM_CheckValidMessage') IS NOT NULL
	DROP FUNCTION udf_CRM_CheckValidMessage
GO

CREATE FUNCTION [dbo].[udf_CRM_CheckValidMessage] (@searchString NVARCHAR(max))
RETURNS BIT
AS
BEGIN
	DECLARE @Temp TABLE (AscValue INT)

	INSERT INTO @Temp
	SELECT ASCII('?')
	
	UNION ALL
	
	SELECT ASCII('>')

	IF EXISTS (
			SELECT TOP 1 1
			FROM @Temp
			WHERE LEN(@searchString) - LEN(REPLACE(@searchString, CHAR(AscValue), '')) > 30
			)
	BEGIN
		RETURN 0
	END

	RETURN 1
END
GO

