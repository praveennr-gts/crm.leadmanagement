SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateCrossMarketingEBlastDate') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateCrossMarketingEBlastDate
GO

CREATE PROCEDURE usp_CRM_UpdateCrossMarketingEBlastDate @IdAppUserContext INT
	,@IdListing VARCHAR(30)
	,@Date DATETIME = NULL
AS
BEGIN
	UPDATE CrossMarketing_Listings
	SET LastEBlastDate = ISNULL(@Date, Getdate())
	WHERE Idlisting = @IdListing
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateCrossMarketingEBlastDate
	TO [crm]
