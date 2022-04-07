SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER  PROCEDURE [TestListingDetailsPageGetPropertyWebsite].[test GetPropertyWebsite with Listing]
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


	CREATE TABLE [dbo].[Actual] (
		IdPropertyWebsite [int] NOT NULL
		,WebsiteUrl [varchar](500) NULL
		,DedicatedDomain [varchar](500) NULL
		,Username [varchar](500) NULL
		,[Password] [varchar](500) NULL
		,DateCreated [datetime] NOT NULL
		,IdTemplate [int] NULL
		,IdRequest [int] NOT NULL
		,[Request DateCreated] [datetime] NULL
		,ProcessStatus [int] NOT NULL
		,ResponseLog [varchar](max) NULL
		,DateExpired [datetime] NULL
		,RenewedDate [datetime] NULL
		)

	CREATE TABLE [dbo].[Expected] (
		IdPropertyWebsite [int] NOT NULL
		,WebsiteUrl [varchar](500) NULL
		,DedicatedDomain [varchar](500) NULL
		,Username [varchar](500) NULL
		,[Password] [varchar](500) NULL
		,DateCreated [datetime] NOT NULL
		,IdTemplate [int] NULL
		,IdRequest [int] NOT NULL
		,[Request DateCreated] [datetime] NULL
		,ProcessStatus [int] NOT NULL
		,ResponseLog [varchar](max) NULL
		,DateExpired [datetime] NULL
		,RenewedDate [datetime] NULL
		)


		DECLARE @IdListing NVARCHAR(100) = '526-l-552-01_2996461', @Datecreated DATETIME = GETDATE(), @DateExpired DATETIME = DATEADD(MM,6,GETDATE());

		INSERT INTO Listing_PropertyWebsite(
			[IdPropertyWebsite],[IdListing],[ProcessStatus],[WebsiteUrl],[DedicatedDomain],[Username],[Password],[ResponseLog]
       ,[DateCreated],[DateExpired],[IdTemplate],[IncludeBilling],[InitialDedicatedDomain],[RenewedDate],[RedirectURL],[DateAddedInitialDedicatedDomain])
	    SELECT 1,'526-l-552-01_2996461',1,'325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net','325-fifth-avenue.com','325-fifth-avenue-new-york-ny-10016','MUbGj0RBcUQM',
	   '{"SiteStatus":true,"DomainStatus":false,"SiteMessage":"Site created successfully","DomainMessage":"Domain Name creation failed","TimeStamp":"05-15-2019 16:05:00","WebsiteUrl":"325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net","Username":"325-fifth-avenue-new-york-ny-10016","Password":"MUbGj0RBcUQM","DomainData":""}',
	    @Datecreated,@DateExpired,1030,1,NULL,NULL,NULL,NULL

	 INSERT INTO PropertyWebsiteRequest(
			[IdRequest],[IdPropertyWebsite],[IdListing],[DateCreated],[IdAppUser],[ProcessStatus],[CreateDomainName]
      ,[ResetDomainName],[DomainName],[IdTemplate],[ResponseLog],[ListingAddress],[RequestType])
		SELECT 1,1,'526-l-552-01_2996461',@Datecreated,149,1,1,0,'325-fifth-avenue.com',1030,
		'{"SiteStatus":true,"DomainStatus":false,"SiteMessage":"Site created successfully","DomainMessage":"Domain Name creation failed","TimeStamp":"05-15-2019 16:05:00","WebsiteUrl":"325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net","Username":"325-fifth-avenue-new-york-ny-10016","Password":"MUbGj0RBcUQM","DomainData":""}',
		'325 Fifth Avenue, apt.34B, New York, NY, 10016',1

	INSERT INTO [Expected]
		( 
		IdPropertyWebsite
		,WebsiteUrl 
		,DedicatedDomain
		,Username 
		,[Password] 
		,DateCreated 
		,IdTemplate 
		,IdRequest
		,[Request DateCreated]
		,ProcessStatus
		,ResponseLog
		,DateExpired
		,RenewedDate
		)
	SELECT 1,'325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net','325-fifth-avenue.com','325-fifth-avenue-new-york-ny-10016','MUbGj0RBcUQM',@Datecreated,1030,1,@Datecreated,1,
	'{"SiteStatus":true,"DomainStatus":false,"SiteMessage":"Site created successfully","DomainMessage":"Domain Name creation failed","TimeStamp":"05-15-2019 16:05:00","WebsiteUrl":"325-fifth-avenue-new-york-ny-10016.listings.elliman-beta.gabriels.net","Username":"325-fifth-avenue-new-york-ny-10016","Password":"MUbGj0RBcUQM","DomainData":""}',
	@DateExpired,NULL


	INSERT INTO actual
	 EXECUTE [usp_Listing_GetPropertyWebsite] @IdListing = @Idlisting

	 EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO