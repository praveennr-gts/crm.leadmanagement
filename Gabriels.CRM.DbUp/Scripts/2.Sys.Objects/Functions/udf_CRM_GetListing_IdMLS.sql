SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('udf_CRM_GetListing_IdMLS') IS NOT NULL
    DROP FUNCTION udf_CRM_GetListing_IdMLS
GO

CREATE FUNCTION [dbo].[udf_CRM_GetListing_IdMLS]
(
	@IdListing VARCHAR(50)
)
RETURNS
	VARCHAR(50)
AS
BEGIN

	DECLARE @Value VARCHAR(50)

	Select @Value=IdMLS FROM [ext].vw_DE_Endeca_Listings Where IdListing=@IdListing
	
	-----------------------------------------------------
	-- Return Value
	-----------------------------------------------------
	
	RETURN ISNULL(@Value,'')


END
GO


