SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetRSVPEventById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRSVPEventById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetRSVPEventById] @IdRSVPEvent INT
	,@AuthenticationToken VARCHAR(500) = NULL
AS
BEGIN
	-------------------------------------------------------------------------------------------------------------------------
	-- Temp Variables
	-------------------------------------------------------------------------------------------------------------------------
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@IdAccountHierarchy NVARCHAR(200)

	-------------------------------------------------------------------------------------------------------------------------
	-- User Details & Validations
	-------------------------------------------------------------------------------------------------------------------------
	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	IF @IdAgent IS NULL -- only admin has permission to access single instance
		SELECT IdRSVPEvent
			,Name
			,Description
			,StartDate
			,EndDate
			,IsAllDay
			,ParticipantLimit
			,DateCreated
		FROM dbo.RSVPEvent
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccount
				OR @IdAccount = 0
				OR IdAccountHierarchy LIKE @IdAccountHierarchy + '%'
				)
			AND IdRSVPEvent = @IdRSVPEvent
			AND Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRSVPEventById
	TO [crm]