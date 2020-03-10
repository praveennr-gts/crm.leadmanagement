SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udfEndeca_GetParentAccounts') IS NOT NULL
    DROP FUNCTION udfEndeca_GetParentAccounts
GO

CREATE FUNCTION [dbo].[udfEndeca_GetParentAccounts](@IdAccountGroup INT,@IdAccount INT)
RETURNS @tbl_Children TABLE (IdAccountGroup INT,IdAccount INT, IdAccountType INT, IdParentAccount INT, [Level] INT)

AS

    BEGIN

        ;WITH ParentAccounts
        AS 
        (
            SELECT IdAccountGroup, IdAccount, IdAccountType, IdParentAccount, 0 SequenceNo
            FROM dbo.vw_Admin_Accounts
            WHERE IdAccountGroup = @IdAccountGroup
            AND IdAccount = @IdAccount
            
            UNION ALL
            
            SELECT a.IdAccountGroup, a.IdAccount, a.IdAccountType, a.IdParentAccount, (b.SequenceNo + 1) SequenceNo
            FROM dbo.vw_Admin_Accounts a INNER JOIN ParentAccounts b
            ON a.IdAccount = b.IdParentAccount
            AND b.IdAccountGroup = a.IdAccountGroup
        )

        INSERT INTO @tbl_Children(IdAccountGroup, IdAccount, IdAccountType, IdParentAccount, [Level]) 
        
        SELECT IdAccountGroup, IdAccount, IdAccountType, IdParentAccount, SequenceNo
		FROM ParentAccounts

    RETURN

END



GO


