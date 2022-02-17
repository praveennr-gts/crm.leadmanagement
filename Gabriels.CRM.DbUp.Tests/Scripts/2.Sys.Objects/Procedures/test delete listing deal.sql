USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROC [testListingDetailsPage].[test delete listing deal]
AS
BEGIN
	DROP TABLE

	IF EXISTS Actual;
		DROP TABLE

	IF EXISTS Expected;
		EXEC tSQLt.FakeTable @TableName = 'Deal'
			,@Identity = 0
			,@Defaults = 1;

	CREATE TABLE Actual (Active CHAR)

	CREATE TABLE Expected (Active CHAR)

	DECLARE @IdDeal INT = 1
		,@IdAccountGroup INT = 170
		,@IdAccount INT = 170
		,@IdLead INT = 0
		,@IdListing VARCHAR(50) = '170-l-563-f1433103132'
		,@AddressDisplay VARCHAR(500) = '1556 Eastbrook Dr, Sarasota, FL, 34231'
		,@ListingPrice MONEY = 568422
		,@MLSId VARCHAR(50) = 'A4455192'
		,@IdDealSide INT = 3
		,@CommissionBuy MONEY = 5000
		,@CommissionList MONEY = 3000
		,@DateCreated DATETIME = GETDATE()
		,@CreatedBy INT = 1617
		,@Active CHAR = 'Y'
		,@IdDealStatus INT = 10
		,@IdDealType INT = 10

	INSERT INTO DEAL (
		IdDeal
		,IdAccountGroup
		,IdAccount
		,IdLead
		,IdListing
		,AddressDisplay
		,ListingPrice
		,MLSId
		,CommissionBuy
		,CommissionList
		,DateCreated
		,CreatedBy
		,Active
		,IdDealStatus
		,IdDealType
		)
	SELECT @IdDeal
		,@IdAccountGroup
		,@IdAccount
		,@IdLead
		,@IdListing
		,@AddressDisplay
		,@ListingPrice
		,@MLSId
		,@CommissionBuy
		,@CommissionList
		,@DateCreated
		,@CreatedBy
		,@Active
		,@IdDealStatus
		,@IdDealType

	INSERT INTO Expected (Active)
	SELECT 'N'

	EXECUTE [dbo].[usp_CRM_DeleteDeal] @IdDeal = @IdDeal

	INSERT INTO actual (Active)
	SELECT Active
	FROM Deal
	WHERE IdDeal = @IdDeal

	
	EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END