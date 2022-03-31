USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROC [testListingDetailsPage].[test update listing note by Agent Account]
AS
BEGIN
	DROP TABLE

	IF EXISTS Actual;
		DROP TABLE

	IF EXISTS Expected;
		EXEC tSQLt.FakeTable @TableName = 'Listing_Note'
			,@Identity = 0
			,@Defaults = 1;

	CREATE TABLE Actual (Note VARCHAR(MAX))

	CREATE TABLE Expected (Note VARCHAR(MAX))

	DECLARE @IdNote INT = 1
		,@IdListing VARCHAR(50) = '288-l-702-hek66j'
		,@Note VARCHAR(max) = 'The bathrooms are renovated and fully done'
		,@NoteUpdate VARCHAR(max) = 'New text added for testing'
		,@DateCreated DATETIME
		,@Active CHAR = 'Y'
		,@IdAppUserContext INT = 307
	DECLARE @IdAgents NVarCharTVP

	INSERT INTO Listing_Note (
		IdNote
		,IdListing
		,Note
		,DateCreated
		,IdAgent
		,Active
		)
	SELECT @IdNote
		,@IdListing
		,@Note
		,@DateCreated
		,'495-me296974'
		,@Active

	INSERT INTO Expected (Note)
	SELECT @NoteUpdate

	EXECUTE [dbo].[usp_CRM_UpdateListingNote] @IdNote = @IdNote
		,@Note = @NoteUpdate
		,@IdAppUserContext = @IdAppUserContext
		,@IdAgents = @Idagents

	INSERT INTO actual (Note)
	SELECT Note
	FROM Listing_Note
	WHERE IdNote = @IdNote

	EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END