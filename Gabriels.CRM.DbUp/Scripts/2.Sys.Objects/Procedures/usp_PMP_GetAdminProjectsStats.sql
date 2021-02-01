SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_PMP_GetAdminProjectsStats] @IdAppUserContext INT = NULL
	,@IdStatusOption INT = NULL
AS
BEGIN
	EXEC usp_ProjectManager_GetAdminProjectsStats @IdAppUserContext = @IdAppUserContext
		,@IdStatusOption = @IdStatusOption
		,@IdTaskType = '3,4,5,6,7,8,9,10,11,12,13,14'
END
GO

GRANT EXEC
	ON [dbo].[usp_PMP_GetAdminProjectsStats]
	TO [crm]