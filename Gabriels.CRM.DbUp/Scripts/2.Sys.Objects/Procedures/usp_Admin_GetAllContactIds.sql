SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_GetAllContactIds') IS NOT NULL
	DROP PROCEDURE usp_Admin_GetAllContactIds
GO

CREATE  PROCEDURE [dbo].[usp_Admin_GetAllContactIds]
AS
BEGIN
	
	SELECT IdContact FROM Contact WHERE Active = 1
	
END

GO

GRANT EXEC 
		ON [dbo].usp_Admin_GetAllContactIds 
		TO [crm]