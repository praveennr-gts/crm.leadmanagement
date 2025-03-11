/****** Object:  StoredProcedure [dbo].[usp_CRM_BrokerWebsiteNavigation_GetDefaultNavigation]   Script Date: 01-Mar-25 12:13:14 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteNavigation_GetDefaultNavigation] @IdAppUser INT
AS
BEGIN
	SELECT CurrentPages
	FROM AgentWebsite_PageManager
	WHERE IdAppUser = 0 
END
GO


