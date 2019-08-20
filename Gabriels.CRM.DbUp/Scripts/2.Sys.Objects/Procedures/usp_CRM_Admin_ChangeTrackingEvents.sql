SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_Admin_ChangeTrackingEvents') IS NOT NULL
	DROP PROCEDURE usp_CRM_Admin_ChangeTrackingEvents
GO

CREATE PROCEDURE [dbo].[usp_CRM_Admin_ChangeTrackingEvents] @IdAppUser INT
	,@TableName VARCHAR(500)
	,@IdTag INT
	,@Data VARCHAR(MAX)
	,@Action VARCHAR(50)
AS
BEGIN
	INSERT INTO Admin_ChangeTrackingEvents (
		IdAppUser
		,TableName
		,Id
		,Data
		,Action
		)
	VALUES (
		@IdAppUser
		,@TableName
		,@IdTag
		,@Data
		,@Action
		)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_Admin_ChangeTrackingEvents
	TO [crm]