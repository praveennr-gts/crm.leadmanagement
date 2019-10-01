SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateRSVPEvent') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateRSVPEvent
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateRSVPEvent]
	@IdAccountGroup INT,
	@IdAccount INT,
	@Name VARCHAR(500),
	@Description VARCHAR(MAX),
	@StartDate DATETIME,
	@EndDate DATETIME,
	@IsAllDay CHAR(1),
	@ParticipantLimit INT = 0 -- No Limit	
AS
BEGIN

	DECLARE @IdAccountHierarchy NVARCHAR(200)
	
	SELECT @IdAccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup=@IdAccountGroup
	AND IdAccount=@IdAccount
	
	INSERT INTO dbo.RSVPEvent
	        ( IdAccountGroup ,
	          IdAccount ,
	          Name ,
	          Description ,
	          StartDate ,
	          EndDate ,
	          IsAllDay ,
	          ParticipantLimit ,
	          Active ,
	          DateCreated,
			  IdAccountHierarchy
	        )
	VALUES  ( 
	          @IdAccountGroup , -- IdAccountGroup - int
	          @IdAccount , -- IdAccount - int
	          @Name , -- Name - varchar(500)
	          @Description , -- Description - varchar(max)
	          @StartDate , -- StartDate - datetime
	          @EndDate , -- EndDate - datetime
	          @IsAllDay , -- IsAllDay - char(1)
	          @ParticipantLimit , -- ParticipantLimit - int
	          'Y' , -- Active - char(1)
	          GETDATE(),  -- DateCreated - datetime
			  @IdAccountHierarchy
	        )
			SELECT SCOPE_IDENTITY() AS IdRSVPEvent 
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateRSVPEvent
	TO [crm]	