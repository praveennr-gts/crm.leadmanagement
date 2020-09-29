SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AOD_GetTaskType') IS NOT NULL
	DROP PROCEDURE usp_AOD_GetTaskType
GO

CREATE PROCEDURE [dbo].[usp_AOD_GetTaskType] @IdAppUserContext VARCHAR(500)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdWebSite INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebSite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT IdTaskType
		,TT.Name AS 'Name'
		,TC.Name AS 'Category'
		,Cost
		,Type
		,ISNULL(TT.AddressRequirement, '') AS 'AddressRequirement'
	FROM dbo.AOD_TaskType TT
	INNER JOIN dbo.AOD_TaskCategories TC ON TT.IdTaskCategory = TC.IdTaskCategory
	WHERE IdWebsite = @IdWebSite
END
GO

GRANT EXEC
	ON [dbo].[usp_AOD_GetTaskType]
	TO [crm]