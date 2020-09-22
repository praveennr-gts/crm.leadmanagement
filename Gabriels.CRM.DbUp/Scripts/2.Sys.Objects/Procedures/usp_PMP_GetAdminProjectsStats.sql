SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_PMP_GetAdminProjectsStats') IS NOT NULL
	DROP PROCEDURE usp_PMP_GetAdminProjectsStats
GO

CREATE PROCEDURE [dbo].[usp_PMP_GetAdminProjectsStats] -- 948,10,NULL,NULL,3  
	@IdAccount INT
	,@IdAccountGroup INT
	,@IdAgent VARCHAR(50) = NULL
	,@IdStatusOption INT = NULL
	,@IdAppUserContext INT = NULL
AS
BEGIN
	EXEC usp_ProjectManager_GetAdminProjectsStats @IdAccount
		,@IdAccountGroup
		,@IdAgent
		,@IdStatusOption
		,@IdAppUserContext
		,'3,4,5,6,7,8,9,10,11,12,13,14'
END
GO

GRANT EXEC
	ON [dbo].[usp_PMP_GetAdminProjectsStats]
	TO [crm]