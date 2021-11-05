SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Refresh_UpdateAccountHierarchy] AS

BEGIN
	DECLARE @MinId INT
		,@MaxId INT
		,@Maxi INT
		,@LimitValue INT = 500
		,@FinalCount INT
		,@IsComplete BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM Cache_ParentAccounts_IN_Accounts
			)
	BEGIN
		SET @MinId = 1
		SET @MaxId = @LimitValue
		SET @Maxi = (
				SELECT MAX(Id)
				FROM Cache_ParentAccounts_IN_Accounts
				)

		WHILE (@MinId <= @MaxId)
		BEGIN
			UPDATE cp
			SET cp.AccountHierarchy = h.Hierarchy
			FROM Cache_ParentAccounts_IN cp
			INNER JOIN (
				SELECT a.IdAccountGroup
					,a.IdAccount
					,CAST(a.IdAccountGroup AS NVARCHAR(200)) + N'/' + STRING_AGG(CAST(b.IdAccount AS NVARCHAR(200)), N'/') AS Hierarchy
				FROM Cache_ParentAccounts_IN_Accounts a
				CROSS APPLY dbo.[udfAdminTool_GetParentAccounts](a.IdAccountGroup, a.IdAccount) b
				WHERE a.Id BETWEEN @MinId
						AND @MaxId
				GROUP BY a.IdAccountGroup
					,a.IdAccount
				) h ON cp.IdAccountGroup = h.IdAccountGroup
				AND cp.IdAccount = h.IdAccount

			IF (@IsComplete = 1)
			BEGIN
				SET @MinId = 1
				SET @MaxId = 0
			END

			IF (@IsComplete = 0)
			BEGIN
			SET @FinalCount = @MaxId
			SET @MinId = @MinId + @LimitValue
			SET @MaxId = @MinId + (@LimitValue - 1)
			SET @MaxId = CASE 
					WHEN (@MaxId <= @Maxi)
						THEN @MaxId
					ELSE @Maxi
					END

			IF (@MaxId = @Maxi)
			BEGIN
				SET @MinId = @FinalCount
				SET @IsComplete = 1
			END
			END
		END
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_Refresh_UpdateAccountHierarchy]
	TO [crm]