IF OBJECT_ID('Configuration_LeadConversion') IS NULL
BEGIN
	CREATE TABLE Configuration_LeadConversion (
		IdAccountGroup INT
		,IdAccount INT
		,IdAccountPrimary INT
		,Channel NVARCHAR(20)
		,IdLeadType INT
		,[Location] NVARCHAR(400)
		,LeadIdAgent NVARCHAR(MAX)
		,ProcessingIdAgent NVARCHAR(50)
		,LeadFlag NVARCHAR(100)
		,QueueNotification BIT
		)

	DECLARE @IdLeadType INT

	INSERT INTO Configuration_LeadConversion
	SELECT 10
		,601
		,NULL
		,NULL
		,NULL
		,NULL
		,''
		,'601-4033534'
		,'CompanyLead'
		,NULL

	INSERT INTO Configuration_LeadConversion
	SELECT 10
		,3138
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,''
		,NULL

	INSERT INTO Configuration_LeadConversion
	SELECT 585
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,'df18041716355855862,me309995,me309996'
		,''
		,NULL
		,NULL

	INSERT INTO Configuration_LeadConversion
	SELECT 528
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,''
		,'81688-me286701'
		,NULL
		,NULL

	SELECT @IdLeadType = IdLeadType
	FROM LeadType
	WHERE [Key] = 'streeteasy'

	INSERT INTO Configuration_LeadConversion
	SELECT 562
		,NULL
		,NULL
		,NULL
		,@IdLeadType
		,NULL
		,NULL
		,'563-64669'
		,NULL
		,NULL

	INSERT INTO Configuration_LeadConversion
	SELECT 581
		,NULL
		,584
		,NULL
		,NULL
		,'Milford Office'
		,''
		,'584-AUX0000001'
		,NULL
		,0

	INSERT INTO Configuration_LeadConversion
	SELECT 581
		,NULL
		,585
		,NULL
		,NULL
		,'Hawley Office'
		,''
		,'585-AUX0000001'
		,NULL
		,0

	INSERT INTO Configuration_LeadConversion
	SELECT 581
		,NULL
		,586
		,NULL
		,NULL
		,'Hemlock Farms Office'
		,''
		,'586-AUX0000001'
		,NULL
		,0

	INSERT INTO Configuration_LeadConversion
	SELECT 581
		,NULL
		,588
		,NULL
		,NULL
		,'Honesdale Office'
		,''
		,'588-AUX0000001'
		,NULL
		,0

	INSERT INTO Configuration_LeadConversion
	SELECT 531
		,532
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,''
		,NULL
		,NULL

	INSERT INTO Configuration_LeadConversion
	SELECT 556
		,3030
		,NULL
		,'Rentals'
		,NULL
		,NULL
		,NULL
		,'83105-AUX0000001'
		,NULL
		,NULL

	INSERT INTO Configuration_LeadConversion
	SELECT 10
		,3989
		,NULL
		,NULL
		,NULL
		,NULL
		,'3989-67357256'
		,'83146-67357256'
		,NULL
		,NULL

	SELECT @IdLeadType = IdLeadType
	FROM LeadType
	WHERE [Key] = 'rental-request'

	INSERT INTO Configuration_LeadConversion
	SELECT 569
		,NULL
		,NULL
		,NULL
		,@IdLeadType
		,NULL
		,NULL
		,'570-aux0000001'
		,NULL
		,NULL

	SELECT @IdLeadType = IdLeadType
	FROM LeadType
	WHERE [Key] = 'zillow-ztc-'

	INSERT INTO Configuration_LeadConversion
	SELECT 10
		,82809
		,NULL
		,NULL
		,@IdLeadType
		,NULL
		,NULL
		,''
		,NULL
		,NULL
END
GO

IF OBJECT_ID('Configuration_LeadConversion_ContactTypes') IS NULL
BEGIN

CREATE TABLE Configuration_LeadConversion_ContactTypes(
IdWebsite INT,
Channel NVARCHAR(20)
,IdContactType INT
)


DECLARE @IdContactType INT

SELECT @IdContactType = IdContactType FROM Contact_ContactTypes WHERE [Key] = 'Residential Buyer'

INSERT INTO Configuration_LeadConversion_ContactTypes
SELECT 0,'Sales',@IdContactType

SELECT @IdContactType = IdContactType FROM Contact_ContactTypes WHERE [Key] = 'Renter'

INSERT INTO Configuration_LeadConversion_ContactTypes
SELECT 0,'Rentals',@IdContactType

INSERT INTO Configuration_LeadConversion_ContactTypes
SELECT 479,'Sales',NULL

INSERT INTO Configuration_LeadConversion_ContactTypes
SELECT 479,'Rentals',NULL

END
GO