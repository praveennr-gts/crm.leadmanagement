SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateRSVPEvent] @IdAppUserContext INT
	,@Name VARCHAR(500)
	,@Description VARCHAR(MAX)
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IsAllDay CHAR(1)
	,@ParticipantLimit INT = 0 -- No Limit	
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @AccountHierarchy = AccountHierarchy
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	INSERT INTO dbo.RSVPEvent (
		IdAccountGroup
		,IdAccount
		,Name
		,Description
		,StartDate
		,EndDate
		,IsAllDay
		,ParticipantLimit
		,Active
		,DateCreated
		,AccountHierarchy
		)
	VALUES (
		@IdAccountGroup
		,-- IdAccountGroup - int
		@IdAccount
		,-- IdAccount - int
		@Name
		,-- Name - varchar(500)
		@Description
		,-- Description - varchar(max)
		@StartDate
		,-- StartDate - datetime
		@EndDate
		,-- EndDate - datetime
		@IsAllDay
		,-- IsAllDay - char(1)
		@ParticipantLimit
		,-- ParticipantLimit - int
		'Y'
		,-- Active - char(1)
		GETDATE()
		,-- DateCreated - datetime
		@AccountHierarchy
		)

	SELECT SCOPE_IDENTITY() AS IdRSVPEvent
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateRSVPEvent
	TO [crm]