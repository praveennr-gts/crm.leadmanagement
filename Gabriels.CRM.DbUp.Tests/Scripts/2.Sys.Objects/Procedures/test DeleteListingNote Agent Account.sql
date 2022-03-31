USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestDeleteListingNote].[test DeleteListingNote Agent Account]
AS
BEGIN
	--ARRANGE
	DROP TABLE IF EXISTS Actual;
	DROP TABLE IF EXISTS Expected;

	EXEC tSQLt.FakeTable @TableName = 'Listing_Note'
			,@Identity = 1
			,@Defaults = 0;

	SELECT
		IdListing
		,Note
		,DateCreated
		,IdAgent
		,Active
	INTO Actual
	FROM Listing_Note;
	
	SELECT
		IdListing
		,Note
		,DateCreated
		,IdAgent
		,Active
	INTO Expected
	FROM Listing_Note;
	
	DECLARE @IdNote INT
	
	INSERT INTO Listing_Note(IdListing,Note,DateCreated,IdAgent,Active)
	SELECT '527-l-704-17_21314618','Test Note',GETDATE(),'537-aux0000001','Y'
	
	SET @IdNote = SCOPE_IDENTITY()
	
	INSERT INTO Expected(IdListing,Note,DateCreated,IdAgent,Active)
	SELECT IdListing,Note,DateCreated,IdAgent,'N' FROM Listing_Note WHERE IdNote = @IdNote
	
	DECLARE @p AS NVarCharTVP
	EXEC [usp_CRM_DeleteListingNote] @IdAppUserContext = 930
	,@IdNote = @IdNote
	,@IdAgents = @p

	INSERT INTO Actual(IdListing,Note,DateCreated,IdAgent,Active)
	SELECT IdListing,Note,DateCreated,IdAgent,Active FROM Listing_Note WHERE IdNote = @IdNote
	
	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO