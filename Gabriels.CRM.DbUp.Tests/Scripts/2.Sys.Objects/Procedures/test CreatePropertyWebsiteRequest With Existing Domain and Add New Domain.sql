SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [TestListingDetailsPageCreatePropertyWebsiteRequest].[test CreatePropertyWebsiteRequest With Existing Domain and Add New Domain]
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
			[IdListing] [varchar](50) NOT NULL,
			[ProcessStatus] [int] NOT NULL,
			[DateExpired] [datetime] NULL,
			[IdTemplate] [int] NULL,
			[IncludeBilling] [int] NULL,
			[InitialDedicatedDomain] [varchar](500) NULL,
			[DateAddedInitialDedicatedDomain] [datetime] NULL,
			[Request IdListing] [varchar](50) NULL,
			[IdAppUser] [int] NULL,
			[Request ProcessStatus] [int] NULL,
			[CreateDomainName] [bit] NULL,
			[ResetDomainName] [bit] NULL,
			[DomainName] [varchar](500) NULL,
			[Request IdTemplate] [int] NULL,
			[ListingAddress] [varchar](500) NULL,
			[RequestType] [int] NULL,
			[Additional IdWebsite] INT, 
			[Additional IdListing] VARCHAR(500),
			[Additional DomainName] VARCHAR(500),
			[Additional DateCreated] DATETIME,
			[Additional IncludeBilling] INT
			)

	CREATE TABLE [dbo].[Expected] (
			[IdListing] [varchar](50) NOT NULL,
			[ProcessStatus] [int] NOT NULL,
			[DateExpired] [datetime] NULL,
			[IdTemplate] [int] NULL,
			[IncludeBilling] [int] NULL,
			[InitialDedicatedDomain] [varchar](500) NULL,
			[DateAddedInitialDedicatedDomain] [datetime] NULL,
			[Request IdListing] [varchar](50) NULL,
			[IdAppUser] [int] NULL,
			[Request ProcessStatus] [int] NULL,
			[CreateDomainName] [bit] NULL,
			[ResetDomainName] [bit] NULL,
			[DomainName] [varchar](500) NULL,
			[Request IdTemplate] [int] NULL,
			[ListingAddress] [varchar](500) NULL,
			[RequestType] [int] NULL,
			[Additional IdWebsite] INT, 
			[Additional IdListing] VARCHAR(500),
			[Additional DomainName] VARCHAR(500),
			[Additional DateCreated] DATETIME,
			[Additional IncludeBilling] INT
			)

	DECLARE @TodDate DATETIME = GETDATE(), @IdListing VARCHAR(100) = '526-l-552-01_2996461', @DateExpired DATETIME = DATEADD(MM,12,GETDATE())

	INSERT INTO Listing_PropertyWebsite(
			[IdPropertyWebsite],[IdListing],[ProcessStatus],[WebsiteUrl],[DedicatedDomain],[Username],[Password],[ResponseLog]
       ,[DateCreated],[DateExpired],[IdTemplate],[IncludeBilling],[InitialDedicatedDomain],[RenewedDate],[RedirectURL],[DateAddedInitialDedicatedDomain])
	    SELECT 1,'526-l-552-01_2996461',1,'325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net','temp@test.com','325-fifth-avenue-new-york-ny-10016','MUbGj0RBcUQM',
	   '{"SiteStatus":true,"DomainStatus":false,"SiteMessage":"Site created successfully","DomainMessage":"Domain Name creation failed","TimeStamp":"05-15-2019 16:05:00","WebsiteUrl":"325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net","Username":"325-fifth-avenue-new-york-ny-10016","Password":"MUbGj0RBcUQM","DomainData":""}',
	    @TodDate,@TodDate,1030,1,'Test@test.com',NULL,NULL,@TodDate

	INSERT INTO PropertyWebsiteRequest(
			[IdRequest],[IdPropertyWebsite],[IdListing],[DateCreated],[IdAppUser],[ProcessStatus],[CreateDomainName]
      ,[ResetDomainName],[DomainName],[IdTemplate],[ResponseLog],[ListingAddress],[RequestType])
		SELECT 1,1,'526-l-552-01_2996461',@TodDate,149,1,1,0,'temp@test.com',1030,
		'{"SiteStatus":true,"DomainStatus":false,"SiteMessage":"Site created successfully","DomainMessage":"Domain Name creation failed","TimeStamp":"05-15-2019 16:05:00","WebsiteUrl":"325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net","Username":"325-fifth-avenue-new-york-ny-10016","Password":"MUbGj0RBcUQM","DomainData":""}',
		'325 Fifth Avenue, apt.34B, New York, NY, 10016',1

	INSERT INTO Listing_PropertyWebsite_AdditionalDomain([IdWebsite],[IdListing],[DomainName],[DateCreated],[IncludeBilling])
	SELECT 526,'526-l-552-01_2996461','Test@test.com',@TodDate,1

	INSERT INTO [Expected]
		( 
			[IdListing],
			[ProcessStatus],
			[DateExpired],
			[IdTemplate],
			[IncludeBilling],
			[InitialDedicatedDomain],
			[DateAddedInitialDedicatedDomain],
			[Request IdListing],
			[IdAppUser],
			[Request ProcessStatus],
			[CreateDomainName],
			[ResetDomainName],
			[DomainName],
			[Request IdTemplate],
			[ListingAddress],
			[RequestType],
			[Additional IdWebsite], 
			[Additional IdListing],
			[Additional DomainName],
			[Additional DateCreated],
			[Additional IncludeBilling] 
			)
	SELECT '526-l-552-01_2996461',1,
	    @DateExpired,1030,1,'Test@test.com',@TodDate,'526-l-552-01_2996461',149,0,1,0,'Test@test.com',1030,
		'325 Fifth Avenue, apt.34B, New York, NY, 10016',1,526,'526-l-552-01_2996461','Test@test.com',@TodDate,1


	 EXECUTE [usp_Listing_CreatePropertyWebsiteRequest] @IdListing = @IdListing
	,@IdAppUser = 149
	,@DomainName  = 'Test@test.com'
	,@IdTemplate = 1030
	,@ListingAddress = '325 Fifth Avenue, apt.34B, New York, NY, 10016'
	,@RequestType  = 1

	 INSERT INTO actual
	 ( 
			[IdListing],
			[ProcessStatus],
			[DateExpired],
			[IdTemplate],
			[IncludeBilling],
			[InitialDedicatedDomain],
			[DateAddedInitialDedicatedDomain],
			[Request IdListing],
			[IdAppUser],
			[Request ProcessStatus],
			[CreateDomainName],
			[ResetDomainName],
			[DomainName],
			[Request IdTemplate],
			[ListingAddress],
			[RequestType],
			[Additional IdWebsite], 
			[Additional IdListing],
			[Additional DomainName],
			[Additional DateCreated],
			[Additional IncludeBilling]
			)
	SELECT DISTINCT
			a.[IdListing],
			a.[ProcessStatus],
			@DateExpired,
			a.[IdTemplate],
			a.[IncludeBilling],
			a.[InitialDedicatedDomain],
			@TodDate,
			b.[IdListing],
			b.[IdAppUser],
			b.[ProcessStatus],
			b.[CreateDomainName],
			b.[ResetDomainName],
			b.[DomainName],
			b.[IdTemplate],
			b.[ListingAddress],
			b.[RequestType],
			c.[IdWebsite], 
			c.[IdListing],
			c.[DomainName],
			@TodDate,
			c.[IncludeBilling]
	FROM Listing_PropertyWebsite a
	INNER JOIN PropertyWebsiteRequest b
	ON a.IdListing = b.Idlisting
	INNER JOIN Listing_PropertyWebsite_AdditionalDomain c
	ON a.IdListing = c.IdListing
	WHERE a.Idlisting = @Idlisting
	AND b.ProcessStatus = 0

	EXECUTE tSQLt.AssertEqualsTable 'expected'
			,'actual';
END
GO