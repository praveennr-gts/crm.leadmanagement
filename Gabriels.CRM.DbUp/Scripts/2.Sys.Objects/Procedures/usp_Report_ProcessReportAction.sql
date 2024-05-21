SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_ProcessReportAction] @Action VARCHAR(500)
	,@IdObject VARCHAR(500)
AS
BEGIN
	IF @Action = 'MarkAsInvoiced'
	BEGIN
		IF EXISTS (
				SELECT *
				FROM Log_InvoicedBillableItem
				WHERE TicketId = @IdObject
				)
			UPDATE dbo.Log_InvoicedBillableItem
			SET IsInvoiced = 'Y'
			WHERE TicketId = @IdObject
		ELSE
			INSERT INTO dbo.Log_InvoicedBillableItem (
				TicketId
				,IsInvoiced
				)
			VALUES (
				@IdObject
				,-- TicketId - varchar(100)
				'Y' -- IsInvoiced - char(1)
				)

		SELECT CASE 
				WHEN @@ROWCOUNT = 0
					THEN 0
				ELSE 1
				END AS [ProcessStatus]
	END
	ELSE IF @Action = 'MarkAsBillingInvoiced'
	BEGIN
		IF EXISTS (
				SELECT *
				FROM Log_InvoicedDeal
				WHERE IdDeal = @IdObject
				)
			UPDATE dbo.Log_InvoicedDeal
			SET IsInvoiced = 'Y'
			WHERE IdDeal = @IdObject
		ELSE
			INSERT INTO dbo.Log_InvoicedDeal (
				IdDeal
				,IsInvoiced
				)
			VALUES (
				@IdObject
				,-- IdDeal - varchar(100)
				'Y' -- IsInvoiced - char(1)
				)

		SELECT CASE 
				WHEN @@ROWCOUNT = 0
					THEN 0
				ELSE 1
				END AS [ProcessStatus]
	END
	ELSE IF @Action = 'Delete'
	BEGIN
		UPDATE dbo.Log_KuperSIR_AEProject
		SET Active = 'N'
		WHERE IdLogAEProject = @IdObject

		SELECT CASE 
				WHEN @@ROWCOUNT = 0
					THEN 0
				ELSE 1
				END AS [ProcessStatus]
	END
	ELSE IF @Action = 'PropertyWebsiteDelete'
	BEGIN
		DECLARE @IdPropertyWebsite INT
			,@IdListing VARCHAR(50)
			,@IdAppUser INT
			,@DomainName VARCHAR(500)
			,@IdTemplate INT
			,@ListingAddress VARCHAR(500)
			,@RequestType INT = 1
			,@PrimaryColor VARCHAR(200)

		SELECT @IdPropertyWebsite = PARSENAME(@IdObject, 2)

		SELECT @IdAppUser = PARSENAME(@IdObject, 1)

		SELECT @IdListing = A.IdListing
			,@DomainName = B.DomainName
			,@IdTemplate = B.IdTemplate
			,@ListingAddress = B.ListingAddress
			,@PrimaryColor = B.PrimaryColor
		FROM Listing_PropertyWebsite A WITH (NOLOCK)
		INNER JOIN (
			SELECT IdPropertyWebsite
				,DomainName
				,IdTemplate
				,ListingAddress
				,PrimaryColor
				,ROW_NUMBER() OVER (
					PARTITION BY IdPropertyWebsite ORDER BY IdRequest DESC
					) AS RowNo
			FROM PropertyWebsiteRequest WITH (NOLOCK)
			) B ON A.IdPropertyWebsite = B.IdPropertyWebsite
			AND RowNo = 1
		WHERE A.IdPropertyWebsite = @IdPropertyWebsite

		EXEC usp_Listing_CreatePropertyWebsiteRequest @IdListing = @IdListing
			,@IdAppUser = @IdAppUser
			,@DomainName = @DomainName
			,@IdTemplate = @IdTemplate
			,@ListingAddress = @ListingAddress
			,@RequestType = 3
			,@PrimaryColor = @PrimaryColor

		UPDATE Listing_PropertyWebsite
		SET ProcessStatus = 0
		WHERE IdPropertyWebsite = @IdPropertyWebsite
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Report_ProcessReportAction
	TO [crm]