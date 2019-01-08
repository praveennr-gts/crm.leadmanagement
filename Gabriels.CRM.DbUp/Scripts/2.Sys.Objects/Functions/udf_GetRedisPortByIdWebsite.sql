SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_GetRedisPortByIdWebsite') IS NOT NULL
    DROP FUNCTION udf_GetRedisPortByIdWebsite
GO
-- =============================================
-- Author:		Robert Gheorghitoiu
-- Create date: 01.08.2019
-- Description:	The function is used for getting the redis port by idWebsite
-- =============================================
--SELECT dbo.udf_GetRedisPortByIdWebsite(1)
CREATE FUNCTION udf_GetRedisPortByIdWebsite 
(
	@IdWebsite int
)
RETURNS INT
AS
BEGIN
	IF(NOT EXISTS(SELECT 1 FROM Configuration_Redis WHERE IdWebsite = @IdWebsite))
		SET @IdWebsite = 0;
	
	RETURN (SELECT [Port] FROM Configuration_Redis
			WHERE IdWebsite = @IdWebsite)
END
GO

