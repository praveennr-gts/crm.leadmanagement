SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [TestListingDetailsPageCreatePropertyWebsiteRequest].[test CreatePropertyWebsiteRequest New Listing]
AS 
BEGIN
	
	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;    

	EXEC tSQLt.FakeTable @TableName = 'Listing_PropertyWebsite'
			
	EXEC tSQLt.FakeTable @TableName = 'PropertyWebsiteRequest'
			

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
			[RequestType] [int] NULL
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
			[RequestType] [int] NULL
			)

	DECLARE @TodDate DATETIME = GETDATE(), @IdListing VARCHAR(100) = '526-l-552-01_2996461', @DateExpired DATETIME = DATEADD(MM,12,GETDATE())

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
			[RequestType]
			)
	SELECT '526-l-552-01_2996461',0,
	    @DateExpired,1030,1,'',NULL,'526-l-552-01_2996461',149,0,0,0,NULL,1030,
		'325 Fifth Avenue, apt.34B, New York, NY, 10016',1


	 EXECUTE [usp_Listing_CreatePropertyWebsiteRequest] @IdListing = @IdListing
	,@IdAppUser = 149
	,@DomainName  = ''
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
			[RequestType]
			)
	SELECT 
			a.[IdListing],
			a.[ProcessStatus],
			@DateExpired,
			a.[IdTemplate],
			a.[IncludeBilling],
			a.[InitialDedicatedDomain],
			a.[DateAddedInitialDedicatedDomain],
			b.[IdListing],
			b.[IdAppUser],
			b.[ProcessStatus],
			b.[CreateDomainName],
			b.[ResetDomainName],
			b.[DomainName],
			b.[IdTemplate],
			b.[ListingAddress],
			b.[RequestType]
	FROM Listing_PropertyWebsite a
	INNER JOIN PropertyWebsiteRequest b
	ON a.IdListing = @Idlisting

	EXECUTE tSQLt.AssertEqualsTable 'expected'
			,'actual';
END
GO