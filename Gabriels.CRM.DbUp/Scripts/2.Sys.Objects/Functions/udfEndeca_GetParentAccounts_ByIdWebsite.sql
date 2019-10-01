SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udfEndeca_GetParentAccounts_ByIdWebsite') IS NOT NULL
    DROP FUNCTION udfEndeca_GetParentAccounts_ByIdWebsite
GO

CREATE  FUNCTION [dbo].[udfEndeca_GetParentAccounts_ByIdWebsite](@IdWebsite INT,@IdAccount INT)
RETURNS @tbl_Children TABLE (IdWebsite INT,IdAccountGroup INT,IdAccount INT, IdParentAccount INT, [Level] INT)
AS
   BEGIN
       ;WITH ParentAccounts
       AS
       (
           SELECT IdWebSite,IdAccountGroup, IdAccount,  IdParentAccount, 0 SequenceNo
           FROM dbo.Admin_Internal_AccountWebsiteLink
           WHERE IdWebSite = @IdWebsite
           AND IdAccount = @IdAccount
           UNION ALL
           SELECT a.IdWebSite, a.IdAccountGroup, a.IdAccount, a.IdParentAccount, (b.SequenceNo + 1) SequenceNo
           FROM dbo.Admin_Internal_AccountWebsiteLink a INNER JOIN ParentAccounts b
           ON a.IdAccount = b.IdParentAccount
           AND b.IdWebsite = a.IdWebSite
       )
       INSERT INTO @tbl_Children(IdWebsite, IdAccountGroup, IdAccount,  IdParentAccount, [Level])
       SELECT IdWebSite,IdAccountGroup, IdAccount, IdParentAccount, SequenceNo
        FROM ParentAccounts
   RETURN
END
GO

GRANT EXEC
	ON [dbo].udfEndeca_GetParentAccounts_ByIdWebsite
	TO [crm]
