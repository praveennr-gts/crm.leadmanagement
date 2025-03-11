/****** Object:  StoredProcedure [dbo].[usp_CRM_BrokerWebsiteNavigation_GetDefaultNavigation]   Script Date: 01-Mar-25 12:13:14 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteNavigation_SaveNavigation] 
	@IdAppUser INT
	,@CurrentPages NVARCHAR(MAX)
AS
BEGIN
	UPDATE AgentWebsite_PageManager
	SET CurrentPages = @CurrentPages,
	AreServiceAreaNodesValid = 1
	WHERE IdAppUser = @IdAppUser 

	IF @@ROWCOUNT < 1
		INSERT INTO AgentWebsite_PageManager (
			IdAppUser
			,CurrentPages
			,AreServiceAreaNodesValid
			)
		
	SELECT @IdAppUser
			,@CurrentPages
			,1
		INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)

	SELECT @IdAppUser,GETDATE(),0
END
GO
