SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_FileTag') IS NOT NULL
	DROP PROCEDURE usp_Configuration_FileTag
GO

CREATE PROCEDURE [dbo].[usp_Configuration_FileTag] @IdAppUserContext INT
	,@IdFileType IntTVP readonly
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdAgent
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	CREATE TABLE #Temp (TAG VARCHAR(100))

	IF @IdAccountGroup = 10
		AND @IdAccount = 517
		INSERT INTO #Temp
		VALUES ('company')
			,('agent_headshot')
			,('agent_marketing')
			,('template_studio')
			,('charts')
	ELSE IF @IdAccountGroup = 10
		AND @IdAccount = 83246
		INSERT INTO #Temp
		VALUES ('company')
			,('agent_headshot')
			,('agent_marketing')
			,('template_studio')
			,('charts')
	ELSE IF @IdAccountGroup = 10
		AND @IdAccount = 601
		INSERT INTO #Temp
		VALUES ('headers')
			,('agent_photos')
			,('wikimedia_commons')
			,('template_studio')
			,('charts')
	ELSE
		INSERT INTO #Temp
		VALUES ('template_studio')
			,('charts')

	SELECT *
	FROM #Temp
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_FileTag
	TO [crm]