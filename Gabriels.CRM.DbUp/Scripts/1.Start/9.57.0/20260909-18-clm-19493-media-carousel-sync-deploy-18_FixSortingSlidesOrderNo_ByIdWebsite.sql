-- =====================================================================
-- 18 - usp_CRM_Sorting_SlidesOrderNo_ByIdWebsite under the OrderNo model
--
-- Only ACTIVE slides carry an OrderNo: contiguous 1..N per carousel. Inactive
-- slides carry 0. Script 15 applied this rule to the agent and broker sorting
-- procedures; this applies it to the default-agent template's, which still
-- renumbered every row through a #Sorting temp table.
--
-- The DB team's procedure (16 Sep), with its preamble - IdWebsite resolved
-- from the broker's IdAppUser - kept verbatim. Only the renumbering changes:
-- the #Sorting temp table is replaced by the same two statements as script 15,
-- against AgentWebsiteMediaCarousel_Slides_ByIdWebsite by IdWebsite.
--
-- @RecordType is declared and read in the original and never used; kept as
-- is so the diff stays honest. The DB team may want to drop it.
--
-- No downtime. Safe to re-run.
-- =====================================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_Sorting_SlidesOrderNo_ByIdWebsite] 
	@IdAppUser INT
AS
BEGIN
	SET NOCOUNT ON

DECLARE @IdWebsite INT,@RecordType INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @RecordType=RecordType FROM AppUser_Contexts WHERE IdAppUser=@IdAppUser

	IF @IdWebsite IS NULL
	BEGIN
		-- Cannot resolve the brokerage: nothing to renumber.
		RETURN
	END

	-- Active rows: 1..N in their current order.
	;WITH Ranked AS
	(
		SELECT IdSlide,
			OrderNo,
			ROW_NUMBER() OVER (ORDER BY OrderNo, IdSlide) AS NewOrderNo
		FROM AgentWebsiteMediaCarousel_Slides_ByIdWebsite
		WHERE IdWebsite = @IdWebsite
			AND Active = 'Y'
	)
	UPDATE Ranked
	SET OrderNo = NewOrderNo
	WHERE OrderNo <> NewOrderNo

	-- Inactive rows: no position.
	UPDATE AgentWebsiteMediaCarousel_Slides_ByIdWebsite
	SET OrderNo = 0
	WHERE IdWebsite = @IdWebsite
		AND ISNULL(Active, 'N') <> 'Y'
		AND ISNULL(OrderNo, -1) <> 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_Sorting_SlidesOrderNo_ByIdWebsite
	TO [crm]
GO


-- Verify: the three sorting procedures all renumber active rows only (expect 3 rows, all 1)
SELECT o.name AS ProcedureName,
	CASE WHEN m.definition LIKE '%Active = ''Y''%' AND m.definition LIKE '%SET OrderNo = 0%' THEN 1 ELSE 0 END AS FollowsOrderNoModel
FROM sys.sql_modules m
INNER JOIN sys.objects o ON o.object_id = m.object_id
WHERE o.name IN ('usp_CRM_Sorting_SlidesOrderNo', 'usp_CRM_BrokerWebsiteSorting_SlidesOrderNo', 'usp_CRM_Sorting_SlidesOrderNo_ByIdWebsite')
ORDER BY o.name;
GO
