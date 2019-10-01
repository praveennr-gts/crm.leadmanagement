SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AcknowledgeRSVPEvent') IS NOT NULL
	DROP PROCEDURE usp_CRM_AcknowledgeRSVPEvent
GO

CREATE PROCEDURE [dbo].[usp_CRM_AcknowledgeRSVPEvent] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(50)
	,@IdAppUser INT
	,@IdRSVPEvent INT
AS
BEGIN
	DECLARE @IdAccountHierarchy NVARCHAR(200)

	SELECT @IdAccountHierarchy = [dbo].[udf_CRM_GetAccountHierarchy](@IdAccountGroup, @IdAccount)

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM dbo.CalendarEvent
			WHERE IdAppUser = @IdAppUser
				AND IdEventStatus >= 0
				AND IdRSVPEvent = @IdRSVPEvent
			)
		INSERT INTO dbo.CalendarEvent (
			IdAppUser
			,Title
			,Description
			,IsPrivate
			,IsAllDay
			,StartDate
			,EndDate
			,DateCreated
			,IdRSVPEvent
			,DateModified
			,IdAccountHierarchy
			)
		SELECT @IdAppUser,-- IdAgent - varchar(200)
			Name
			,-- Title - varchar(500)
			Description
			,-- Description - varchar(max)
			'Y'
			,-- IsPrivate - char(1)
			IsAllDay
			,-- IsAllDay - char(1)
			StartDate
			,-- StartDate - datetime
			EndDate
			,-- EndDate - datetime
			GETDATE()
			,-- DateCreated - datetime
			@IdRSVPEvent
			,GETDATE()
			,-- DateModified - datetime
			@IdAccountHierarchy
		FROM dbo.RSVPEvent
		WHERE IdRSVPEvent = @IdRSVPEvent
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AcknowledgeRSVPEvent
	TO [crm]