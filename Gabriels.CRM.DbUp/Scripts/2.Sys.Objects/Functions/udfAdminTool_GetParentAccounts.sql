SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER FUNCTION [dbo].[udfAdminTool_GetParentAccounts]
	(@IdAccountGroup INT, @IdAccount INT)
RETURNS @tbl_Children TABLE (IdAccountGroup INT, IdAccount INT, AccountName NVARCHAR(300), [Level] INT)
AS
BEGIN
   DECLARE @root hierarchyID;
   DECLARE @root_level int;

		SELECT 
			@root = idhierarchy,
			@root_level=idhierarchy.GetLevel()
		FROM [ext].[vw_AccountsHierarchy]
		WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount

	
		INSERT INTO @tbl_Children(IdAccountGroup, IdAccount, AccountName, [Level]) 
		SELECT 
			  AH.IdAccountGroup,
			  AH.IdAccount,
			  AH.AccountName,
			  idhierarchy.GetLevel() [Level]
		FROM [ext].[vw_AccountsHierarchy] AH
		WHERE @root.IsDescendantOf(AH.IdHierarchy) = 1	
		AND IdAccountGroup = @IdAccountGroup
		ORDER BY [Level]
		
		RETURN

END

GO
