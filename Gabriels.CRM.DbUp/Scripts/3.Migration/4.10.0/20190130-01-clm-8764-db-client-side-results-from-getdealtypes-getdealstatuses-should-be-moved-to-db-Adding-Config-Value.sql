Truncate TABLE Configuration_DealTypes

GO

INSERT INTO Configuration_DealTypes (
	IdDealType
	,IdWebsite
	,NAME
	)
SELECT 10
	,0
	,'Sales - Listing Opportunity'
UNION
SELECT 15
	,0
	,'Sales - Buyer Side'
UNION
SELECT 20
	,0
	,'Rentals'

GO

Truncate TABLE Configuration_DealStatuses

GO

INSERT INTO Configuration_DealStatuses (
	IdDealStatus
	,IdWebsite
	,NAME
	)
SELECT 10
	,0
	,'Under Contract'
UNION
SELECT 20
	,0
	,'Closed'
UNION
SELECT 30
	,0
	,'Dead'
UNION
SELECT 40
	,0
	,'Exclusive signed'
UNION
SELECT 50
	,0
	,'Offer accepted'
UNION
SELECT 60
	,0
	,'Fully executed contract'
UNION
SELECT 70
	,0
	,'Deal fell through'
UNION
SELECT 80
	,0
	,'Offer submitted'
UNION
SELECT 90
	,0
	,'Rented'
UNION
SELECT 20
	,513
	,'Closed'

GO

TRUNCATE TABLE Configuration_DealTypesStatuses

GO

INSERT INTO Configuration_DealTypesStatuses
SELECT 10
	,20
UNION
SELECT 15
	,20
UNION
SELECT 10
	,40
UNION
SELECT 20
	,40
UNION
SELECT 10
	,50
UNION
SELECT 15
	,50
UNION
SELECT 10
	,60
UNION
SELECT 15
	,60
UNION
SELECT 10
	,70
UNION
SELECT 15
	,70
UNION
SELECT 20
	,70
UNION
SELECT 15
	,80
UNION
SELECT 20
	,90