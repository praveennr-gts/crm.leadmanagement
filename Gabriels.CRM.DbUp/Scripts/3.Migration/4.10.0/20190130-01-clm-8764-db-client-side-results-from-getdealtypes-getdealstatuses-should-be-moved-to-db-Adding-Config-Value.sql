Truncate TABLE Configuration_DealTypes

GO


INSERT INTO Configuration_DealTypes (
	IdDealType
	,IdWebsite
	,NAME
	)
SELECT 10
	,0
	,'Sales'
UNION
SELECT 20
	,0
	,'Rentals'


INSERT INTO Configuration_DealTypes (
	IdDealType
	,IdWebsite
	,NAME
	)
SELECT 10
	,526
	,'Sales - Listing Opportunity'
UNION
SELECT 15
	,526
	,'Sales - Buyer Side'
UNION
SELECT 20
	,526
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

INSERT INTO Configuration_DealStatuses (
	IdDealStatus
	,IdWebsite
	,NAME
	)
SELECT 10
	,526
	,'Under Contract'
UNION
SELECT 20
	,526
	,'Closed'
UNION
SELECT 30
	,526
	,'Dead'
UNION
SELECT 40
	,526
	,'Exclusive signed'
UNION
SELECT 50
	,526
	,'Offer accepted'
UNION
SELECT 60
	,526
	,'Fully executed contract'
UNION
SELECT 70
	,526
	,'Deal fell through'
UNION
SELECT 80
	,526
	,'Offer submitted'
UNION
SELECT 90
	,526
	,'Rented'
UNION
SELECT 20
	,513
	,'Closed'

GO

TRUNCATE TABLE Configuration_DealTypesStatuses

GO

INSERT INTO Configuration_DealTypesStatuses
SELECT 
	0
	,10
	,10
UNION
SELECT  
	0
	,10
	,20
UNION
SELECT  
	0
	,10
	,30
UNION
SELECT  
	0
	,20
	,10
UNION
SELECT  
	0
	,20
	,20
UNION
SELECT  
	0
	,20
	,30

INSERT INTO Configuration_DealTypesStatuses
SELECT 
	526
	,10
	,20
UNION
SELECT  
	526
	,15
	,20
UNION
SELECT  
	526
	,10
	,40
UNION
SELECT  
	526
	,20
	,40
UNION
SELECT  
	526
	,10
	,50
UNION
SELECT  
	526
	,15
	,50
UNION
SELECT  
	526
	,10
	,60
UNION
SELECT  
	526
	,15
	,60
UNION
SELECT  
	526
	,10
	,70
UNION
SELECT  
	526
	,15
	,70
UNION
SELECT  
	526
	,20
	,70
UNION
SELECT  
	526
	,15
	,80
UNION
SELECT  
	526
	,20
	,90