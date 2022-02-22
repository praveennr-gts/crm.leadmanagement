SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [TestListingDetailsPageCreatePropertyWebsiteRequest].[test CreatePropertyWebsiteRequest FailedRequest]
AS 
BEGIN
	
	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;    

	EXEC tSQLt.FakeTable @TableName = 'Listing_PropertyWebsite'
			,@Identity = 0
			,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'PropertyWebsiteRequest'
			,@Identity = 0
			,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'Queue_Email'
			,@Identity = 0
			,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'Listing_PropertyWebsite_AdditionalDomain'
			,@Identity = 0
			,@Defaults = 1;

	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_Listing_GetPropertyWebsite'

	CREATE TABLE [dbo].[Actual] (
			FromAddress NVARCHAR(500)
			,ToAddress NVARCHAR(500)
			,[Subject] NVARCHAR(500)
			,Body NVARCHAR(500)
			,DateCreated DATETIME
			)

	CREATE TABLE [dbo].[Expected] (
			FromAddress NVARCHAR(500)
			,ToAddress NVARCHAR(500)
			,[Subject] NVARCHAR(500)
			,Body NVARCHAR(500)
			,DateCreated DATETIME
			)

	DECLARE @TodDate DATETIME = GETDATE(), @IdListing VARCHAR(100) = '526-l-552-01_2996461'

	INSERT INTO Listing_PropertyWebsite(
			[IdPropertyWebsite],[IdListing],[ProcessStatus],[WebsiteUrl],[DedicatedDomain],[Username],[Password],[ResponseLog]
       ,[DateCreated],[DateExpired],[IdTemplate],[IncludeBilling],[InitialDedicatedDomain],[RenewedDate],[RedirectURL],[DateAddedInitialDedicatedDomain])
	    SELECT 1,'526-l-552-01_2996461',0,'325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net','325-fifth-avenue.com','325-fifth-avenue-new-york-ny-10016','MUbGj0RBcUQM',
	   '{"SiteStatus":true,"DomainStatus":false,"SiteMessage":"Site created successfully","DomainMessage":"Domain Name creation failed","TimeStamp":"05-15-2019 16:05:00","WebsiteUrl":"325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net","Username":"325-fifth-avenue-new-york-ny-10016","Password":"MUbGj0RBcUQM","DomainData":""}',
	    @TodDate,@TodDate,1030,1,NULL,NULL,NULL,NULL

	INSERT INTO PropertyWebsiteRequest(
			[IdRequest],[IdPropertyWebsite],[IdListing],[DateCreated],[IdAppUser],[ProcessStatus],[CreateDomainName]
      ,[ResetDomainName],[DomainName],[IdTemplate],[ResponseLog],[ListingAddress],[RequestType])
		SELECT 1,1,'526-l-552-01_2996461',@TodDate,149,2,1,0,'325-fifth-avenue.com',1030,
		'{"SiteStatus":true,"DomainStatus":false,"SiteMessage":"Site created successfully","DomainMessage":"Domain Name creation failed","TimeStamp":"05-15-2019 16:05:00","WebsiteUrl":"325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net","Username":"325-fifth-avenue-new-york-ny-10016","Password":"MUbGj0RBcUQM","DomainData":""}',
		'325 Fifth Avenue, apt.34B, New York, NY, 10016',1

	INSERT INTO [Expected]
		( 
			FromAddress 
			,ToAddress
			,[Subject]
			,Body
			,DateCreated
			)
	SELECT 'Xcelerate CRM <crm@gabriels.net>'
			,'praveen@gabriels.net,robertg@GABRIELS.NET,ragul@gabriels.net,vinoth@gabriels.net'
			,'Property Website Request in Pending Status'
			,'Hi Team,<br><br>Please check on the Pending Property Website request for the listing ' + @IdListing + ' .<br><br>Thank You,<br>CRM'
			,@TodDate

	 EXECUTE [usp_Listing_CreatePropertyWebsiteRequest] @IdListing = @IdListing
	,@IdAppUser = 149
	,@DomainName  = '3255-fifth-avenue.com'
	,@IdTemplate = 1030
	,@ListingAddress = '325 Fifth Avenue, apt.34B, New York, NY, 10016'
	,@RequestType  = 1

	 INSERT INTO actual
	 ( 
			FromAddress 
			,ToAddress
			,[Subject]
			,Body
			,DateCreated
			)
	SELECT 
			FromAddress 
			,ToAddress
			,[Subject]
			,Body
			,@TodDate
			FROM Queue_Email

	EXECUTE tSQLt.AssertEqualsTable 'expected'
			,'actual';
END
GO