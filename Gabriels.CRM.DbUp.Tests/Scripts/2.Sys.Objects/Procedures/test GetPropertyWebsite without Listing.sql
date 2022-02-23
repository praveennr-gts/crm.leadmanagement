SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER  PROCEDURE [TestListingDetailsPageGetPropertyWebsite].[test GetPropertyWebsite without Listing]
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

	DECLARE @IdListing NVARCHAR(100) = '526-l-552-01_2996461';

	INSERT INTO actual
	 EXECUTE [usp_Listing_GetPropertyWebsite] @IdListing = @Idlisting

	 EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO