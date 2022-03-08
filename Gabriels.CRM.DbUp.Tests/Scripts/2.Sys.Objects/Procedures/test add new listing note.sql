SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestListingDetailsPageAddListingNote].[test add new listing note]
AS
BEGIN
	
	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;    

	EXEC tSQLt.FakeTable @TableName = 'Listing_Note'
			,@Identity = 0
			,@Defaults = 1;

	CREATE TABLE [dbo].[Actual] (
		[IdListing] [varchar](50) NOT NULL,
		[Note] [varchar](max) NULL,
		[DateCreated] [datetime] NOT NULL,
		[IdAgent] [varchar](50) NULL,
		[Active] [char](1) NULL
		)

	CREATE TABLE [dbo].[Expected] (
		[IdListing] [varchar](50) NOT NULL,
		[Note] [varchar](max) NULL,
		[DateCreated] [datetime] NOT NULL,
		[IdAgent] [varchar](50) NULL,
		[Active] [char](1) NULL
		)
			
	DECLARE @IdListing NVARCHAR(100) = '526-l-581-11_1263369', @Note NVARCHAR(MAX) = 'Test Note', @IdAgent NVARCHAR(50) = '1-admin', @Datecreated DATETIME = GETDATE(), @Active CHAR(1) = 'Y'

	INSERT INTO [Expected]
		 (
			[IdListing],
			[Note],
			[DateCreated],
			[IdAgent],
			[Active]
		)

	SELECT 
		@IdListing,
		@Note,
		@Datecreated,
		@IdAgent,
		@Active

	EXEC [usp_CRM_CreateListingNote]
	@IdListing = @IdListing,
	@Note = @Note,
	@DateCreated = @Datecreated,
	@IdAgent = @IdAgent

	INSERT INTO [actual]
		 (
			[IdListing],
			[Note],
			[DateCreated],
			[IdAgent],
			[Active]
		)
	SELECT 
			[IdListing],
			[Note],
			@Datecreated,
			[IdAgent],
			[Active]
	FROM Listing_Note

	EXECUTE tSQLt.AssertEqualsTable 'expected'
			,'actual';
END
GO