SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_RefreshListing') IS NOT NULL
	DROP PROCEDURE usp_Cache_RefreshListing
GO

CREATE PROCEDURE [dbo].[usp_Cache_RefreshListing]
AS
BEGIN
	SET NOCOUNT ON

	------------------------------------------------------------------------------------------------------------------------------  
	-- Listings Area Description  
	------------------------------------------------------------------------------------------------------------------------------  
	BEGIN TRY
		BEGIN TRANSACTION

		TRUNCATE TABLE dbo.Cache_Listing_AreaDesc

		INSERT INTO Cache_Listing_AreaDesc (
			AdminGroup
			,IdWebsite
			,IdAccountGroup
			,IdAccount
			,IdListing
			,IdListing_Web
			,AreaDescription
			,OrderNo
			)
		SELECT 
			AdminGroup = 'SIR',
			IdWebsite = b.IdWebsite,
			IdAccountGroup = a.IdAccountGroup,
			IdAccount = a.IdAccount,
			IdListing = SUBSTRING(a.IdListing, CHARINDEX('-l-', a.IdListing) + 3, LEN(a.IdListing)),
			IdListing_Web = b.IdListing_Web,
			AreaDescription = a.AreaDescription,
			OrderNo = 1
		FROM [ext].vw_SIR_Endeca_Listings a
			INNER JOIN [ext].vw_SIR_Endeca_ListingsByIdWebsite b
				ON a.IdListing = b.IdListing
		WHERE a.AreaDescription <> ''

		/*INSERT INTO crm.dbo.Queue_Email  
   (  
    FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments, DateCreated, IdSMTPConfig  
   )  
   VALUES  
   (  
   'gts.xcelerate@gmail.com', '', 'praveen@gabriels.net', '', '', 'Listing', 'Listing', '', '', GETDATE(), 100  
   )*/
		COMMIT TRANSACTION
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION
	END CATCH

	---Open House Import to CRM DB  
	--EXEC [usp_CRM_ImportOpenHouse] -- Moved to usp_CRM_Process_ListingsOpenHouses SP in CRM_Listings DB  
	---Kuper SIR Open House Import  
	IF CONVERT(VARCHAR(10), GETDATE(), 108) > '04:00:00'
		AND CONVERT(VARCHAR(10), GETDATE(), 108) < '08:00:00'
	BEGIN
		EXEC [usp_CRM_ImportDeal]

		EXEC [usp_CRM_ImportListingExpenses]
	END

	----Custom Neighborhoods import  
	TRUNCATE TABLE InternalProcessing_Cache_CustomNeighborhoods

	INSERT INTO dbo.InternalProcessing_Cache_CustomNeighborhoods
	SELECT idwebsite
		,regionid
		,name
	FROM [ext].[vw_DX_G_Region_Custom]

	IF EXISTS (
			SELECT 1
			FROM InternalProcessing_Cache_CustomNeighborhoods WITH (NOLOCK)
			)
	BEGIN
		TRUNCATE TABLE Cache_CustomNeighborhoods

		INSERT INTO dbo.Cache_CustomNeighborhoods
		SELECT *
		FROM InternalProcessing_Cache_CustomNeighborhoods WITH (NOLOCK)
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Cache_RefreshListing
	TO [crm]