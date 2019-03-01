SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_GetRedisPrefixByIdWebsite') IS NOT NULL
    DROP FUNCTION udf_GetRedisPrefixByIdWebsite
GO
-- =============================================
-- Author:		Robert Gheorghitoiu
-- Create date: 01.08.2019
-- Description:	The function is used for getting the redis prefix by idWebsite
-- =============================================
--SELECT dbo.udf_GetRedisPrefixByIdWebsite(1)
CREATE FUNCTION udf_GetRedisPrefixByIdWebsite 
(
	@IdWebsite int
)
RETURNS INT
AS
BEGIN
	IF(NOT EXISTS(SELECT 1 FROM Configuration_Redis WHERE IdWebsite = @IdWebsite))
		SET @IdWebsite = 0;
	
	RETURN @IdWebsite
END
GO

