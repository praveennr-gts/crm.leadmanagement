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
