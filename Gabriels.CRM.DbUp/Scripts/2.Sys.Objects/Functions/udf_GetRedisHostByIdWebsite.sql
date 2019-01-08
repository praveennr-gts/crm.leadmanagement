SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_GetRedisHostByIdWebsite') IS NOT NULL
    DROP FUNCTION udf_GetRedisHostByIdWebsite
GO
-- =============================================
-- Author:		Robert Gheorghitoiu
-- Create date: 01.08.2019
-- Description:	The function is used for getting the redis host by idWebsite
-- =============================================
--SELECT dbo.udf_GetRedisHostByIdWebsite(1)
CREATE FUNCTION udf_GetRedisHostByIdWebsite 
(
	@IdWebsite int
)
RETURNS INT
AS
BEGIN
	IF(NOT EXISTS(SELECT 1 FROM Configuration_Redis WHERE IdWebsite = @IdWebsite))
		SET @IdWebsite = 0;
	
	RETURN (SELECT Host FROM Configuration_Redis
			WHERE IdWebsite = @IdWebsite)
END
GO

