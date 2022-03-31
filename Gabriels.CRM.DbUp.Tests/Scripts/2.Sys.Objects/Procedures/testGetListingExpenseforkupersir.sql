USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestGetListingExpense].[test GetListingExpense for kuper sir]
AS
BEGIN
	--ARRANGE
	DROP TABLE IF EXISTS Actual;
	DROP TABLE IF EXISTS Expected;
	
	EXEC tSQLt.FakeTable @TableName = 'Listing_Expense'
			,@Identity = 0
			,@Defaults = 0;

	EXEC tSQLt.FakeTable @TableName = 'Log_KuperSIR_AEProject'
		,@Identity = 0
		,@Defaults = 0;

	EXEC tSQLt.FakeTable @TableName = 'Configuration_KuperSIR_AEProject'
		,@Identity = 0
		,@Defaults = 0;

	SELECT IdListingExpense
		,IdListing
		,Category
		,Amount
		,DateCreated
		,Comments
		,Active
		,Attachments
	INTO Actual
	FROM Listing_Expense;

	SELECT IdListingExpense
		,IdListing
		,Category
		,Amount
		,DateCreated
		,Comments
		,Active
		,Attachments
	INTO Expected
	FROM Listing_Expense;

	INSERT INTO Configuration_KuperSIR_AEProject (
		IdAEProject
		,Name
		)
	SELECT 1
		,'Marketing'

	INSERT INTO Log_KuperSIR_AEProject (
		IdLogAEProject
		,IdAEProject
		,Description
		,TimeSpent
		,InteractionVia
		,ProjectValue
		,Category
		,IdListings
		)
	SELECT 1
		,1
		,'Test Description'
		,10
		,'phone'
		,20
		,'PR'
		,'452-l-704-17_21314618'

	INSERT INTO Expected (
		IdListingExpense
		,IdListing
		,Category
		,Amount
		,DateCreated
		,Comments
		,Active
		,Attachments
		)
	SELECT 0
		,IdListings
		,'Advertisement'
		,ProjectValue
		,DateCreated
		,'Marketing-PR-Test Description'
		,'Y'
		,''
	FROM Log_KuperSIR_AEProject
	WHERE IdListings = '452-l-704-17_21314618'

	INSERT INTO Actual
	EXEC [usp_Listing_GetExpense] @IdListing = '452-l-704-17_21314618'

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO