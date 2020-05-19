SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Personalization_Saved_Searches_Listings') IS NOT NULL
	DROP VIEW [vw_Personalization_Saved_Searches_Listings]
GO

CREATE VIEW [dbo].[vw_Personalization_Saved_Searches_Listings]
AS
SELECT Id
	,IdClient
	,EntryType
	,Channel
	,IdUser
	,CallString
	,SearchLocation
	,Price
	,Bedroom
	,BathsFull
	,BathsPartial
	,Title
	,IsAlert
	,AlertType
	,DateCreated
	,LastModified
	,MarkToDelete
	,IdWebsite
FROM [ext].[vw_Saved_Searches_Listings]

UNION ALL

SELECT 1141529
	,526
	,'Listing'
	,'sales'
	,436442
	,'527-l-551-01_3541652'
	,NULL
	,NULL
	,NULL
	,NULL
	,NULL
	,'15 East 19th Street, 6d 15 EAST 19TH STREET, FLATBUSH, BROOKLYN'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526

UNION ALL

SELECT 1141534
	,526
	,'Listing'
	,'sales'
	,436442
	,'527-l-551-01_3541615'
	,NULL
	,NULL
	,NULL
	,NULL
	,NULL
	,'15 East 19th Street, Bc15 EAST 19TH STREET, FLATBUSH, BROOKLYN '
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526

UNION ALL

--SELECT 
--	1141535,526,'Listing','sales',436442,'526-l-693-81_18386780',NULL,NULL,NULL,NULL,NULL,'67 BEVERLY PARK COURT BEVERLY HILLS, CALIFORNIA 90210 UNITED STATES',0,0,GETDATE(),GETDATE(),0,526
--UNION ALL
--SELECT 
--	1141536,526,'Listing','sales',436442,'526-l-688-72_a10546368',NULL,NULL,NULL,NULL,NULL,'935 & 939 HILLSBORO MILE HILLSBORO BEACH, FLORIDA 33062 UNITED STATES',0,0,GETDATE(),GETDATE(),0,526
--UNION ALL
--SELECT 
--	1141536,526,'Listing','sales',436442,'526-l-689-86_pw17036550',NULL,NULL,NULL,NULL,NULL,'42143 Switzerland Drive BIG BEAR LAKE',0,0,GETDATE(),GETDATE(),0,526
--UNION ALL
-----
SELECT 1141537
	,526
	,'Listing'
	,'sales'
	,436443
	,'527-l-551-01_3827614'
	,NULL
	,NULL
	,NULL
	,NULL
	,NULL
	,'200 East 57th Street, 4f NEW YORK'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526

UNION ALL

SELECT 1141538
	,526
	,'Listing'
	,'sales'
	,436443
	,'527-l-551-01_3825031'
	,NULL
	,NULL
	,NULL
	,NULL
	,NULL
	,'225 East 47th Street, 5aMIDTOWN EAST, NEW YORK'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526
--UNION ALL
--SELECT 
--	1141536,526,'Listing','sales',436443,'526-l-688-72_a10546368',NULL,NULL,NULL,NULL,NULL,'935 & 939 HILLSBORO MILE HILLSBORO BEACH, FLORIDA 33062 UNITED STATES',0,0,GETDATE(),GETDATE(),0,526
--UNION ALL
--SELECT 
--	1141536,526,'Listing','sales',436443,'526-l-689-86_pw17036550',NULL,NULL,NULL,NULL,NULL,'42143 Switzerland Drive BIG BEAR LAKE',0,0,GETDATE(),GETDATE(),0,526

UNION ALL

SELECT 1141531
	,526
	,'Listing'
	,'sales'
	,436444
	,''
	,NULL
	,NULL
	,NULL
	,NULL
	,NULL
	,'10 EAST 92ND ST - CARNEGIE HILL, NEW YORK'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526

UNION ALL

SELECT 1141532
	,526
	,'Search'
	,'sales'
	,436442
	,'/sales/new-york-ny-usa'
	,'New York^NY^USA:3'
	,NULL
	,NULL
	,NULL
	,NULL
	,'Sales Search 1'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526
--UNION ALL
--SELECT 
---1141532,526,'Search','sales',436442,'/sales/usa','USA:0',NULL,NULL,NULL,NULL,'Sales Search 2',0,0,GETDATE(),GETDATE(),0,526

UNION ALL

SELECT 1141533
	,526
	,'Search'
	,'sales'
	,436443
	,'/sales/new-york-ny-usa'
	,'New York^NY^USA:3'
	,NULL
	,NULL
	,NULL
	,NULL
	,'Sales Search 2'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526

UNION ALL

SELECT 1141534
	,526
	,'Search'
	,'sales'
	,436444
	,'/sales/new-york-ny-usa'
	,'New York^NY^USA:3'
	,NULL
	,NULL
	,NULL
	,NULL
	,'Sales Search 3'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526

UNION ALL

SELECT 1141533
	,526
	,'Search'
	,'sales'
	,436443
	,'/sales/usa'
	,'USA:0'
	,NULL
	,NULL
	,NULL
	,NULL
	,'Sales Search 2'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526

UNION ALL

SELECT 1141533332
	,483
	,'Listing'
	,'sales'
	,443415
	,'483-l-492-rx-10498670'
	,NULL
	,NULL
	,NULL
	,NULL
	,NULL
	,'116 Tim Mara Drive'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,483

UNION ALL

SELECT 1141533333
	,483
	,'Listing'
	,'sales'
	,443415
	,'483-l-489-rx-10384297'
	,NULL
	,NULL
	,NULL
	,NULL
	,NULL
	,'16 Mandalay Road Stuart, Florida 34996 United States'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,483

UNION ALL

SELECT 1141533334
	,483
	,'Listing'
	,'sales'
	,443415
	,'483-l-492-rx-10495514'
	,NULL
	,NULL
	,NULL
	,NULL
	,NULL
	,'18411 SE Lakeside Drive'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,483

UNION ALL

SELECT 1141533334485
	,526
	,'Listing'
	,'sales'
	,583575
	,'527-l-551-01_4021334'
	,NULL
	,NULL
	,NULL
	,NULL
	,NULL
	,'The Joe, 15 Xmlsweb, Chelsea, NewYork, 10001'
	,0
	,NULL
	,GETDATE()
	,GETDATE()
	,0
	,526

UNION ALL

SELECT 1141533334486
	,526
	,'Search'
	,'sales'
	,583575
	,'/sales/new-york-ny-usa'
	,'New York^NY^USA:3'
	,NULL
	,NULL
	,NULL
	,NULL
	,'Sales Search'
	,0
	,0
	,GETDATE()
	,GETDATE()
	,0
	,526
GO