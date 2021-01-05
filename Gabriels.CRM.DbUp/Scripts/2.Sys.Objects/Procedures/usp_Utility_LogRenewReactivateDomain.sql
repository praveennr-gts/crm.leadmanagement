SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_LogRenewReactivateDomain] @IdListing VARCHAR(50)
	,@IdPropertyWebsite INT
	,@IdAppUserContext INT
	,@RawResponse VARCHAR(MAX) = NULL
	,@DomainName VARCHAR(500) = NULL
	,@DomainId INT = NULL
	,@OrderId VARCHAR(500) = NULL
	,@TransactionID INT = NULL
	,@ChargedAmount MONEY = NULL
	,@ExpiredDate DATETIME = NULL
AS
BEGIN
	INSERT INTO LogRenewReactivateDomain (
		IdListing
		,IdPropertyWebsite
		,IdAppUserContext
		,RawResponse
		,DomainName
		,DomainId
		,OrderId
		,TransactionID
		,ChargedAmount
		,ExpiredDate
		,LoggedDate
		)
	SELECT @IdListing
		,@IdPropertyWebsite
		,@IdAppUserContext
		,@RawResponse
		,@DomainName
		,@DomainId
		,@OrderId
		,@TransactionID
		,@ChargedAmount
		,@ExpiredDate
		,GETDATE()
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_LogRenewReactivateDomain
	TO [crm]