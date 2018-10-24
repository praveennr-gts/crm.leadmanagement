IF NOT EXISTS(Select * from sys.tables where name='Configuration_Website_ListingExpenseCategories')
Create table Configuration_Website_ListingExpenseCategories(IdWebsite INT,IdListingExpenseCategory INT IDENTITY(1,1),Name VARCHAR(100),Color VARCHAR(50))

--Default Categories
IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Website')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 0,'Website','#6BAED6'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Direct Mail')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 0,'Direct Mail','#E8EEF1'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Property Flyer / Brochure')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 0,'Property Flyer / Brochure','#A1D99B'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Miscellaneous')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 0,'Miscellaneous','#d8efd6'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Advertisement')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 0,'Advertisement','#5198CB'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Open House')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 0,'Open House','#4da944'

---Saunders Categories
IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Newspaper Print')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Newspaper Print',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Magazine Print')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Magazine Print',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Saunders Sales Book')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Saunders Sales Book',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Social Media')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Social Media',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Google Display')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Google Display',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='YouTube')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'YouTube',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Syndication Feeds')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Syndication Feeds',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Photography')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Photography',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Video')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Video',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Signage')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Signage',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Brochures')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Brochures',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Postcards')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Postcards',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Floorplans')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Floorplans',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Rendertings')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Rendertings',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Personal')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Personal',NULL

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Miscellaneous')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 524,'Miscellaneous',NULL



IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Agent Marketing/Spending')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Agent Marketing/Spending','#898CFF'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Broker Direct Mail')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Broker Direct Mail','#FF89B5'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Corporate Just Listed')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Corporate Just Listed','#FFDC89'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Floorplans')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Floorplans','#90D4F7'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Homes Magazine')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Homes Magazine','#71E096'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='New Development Costs')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'New Development Costs','#F5A26F'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='New York Observer')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'New York Observer','#668DE5'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='NYT DIGITAL')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'NYT DIGITAL','#ED6D79'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='NYT House and Home')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'NYT House and Home','#5AD0E5'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Photography Expense')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Photography Expense','#DA97E0'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Property Brochures')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Property Brochures','#CFF381'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Signage Costs')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Signage Costs','#FF96E3'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Wall Street Journal - Media')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Wall Street Journal - Media','#BB96FF'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Wall Street Journal Digital')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 533,'Wall Street Journal Digital','#67EEBD'

----- Damianos ----

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Abaconian')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Abaconian','#898CFF'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Eleutheran')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Eleutheran','#FF89B5'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Tribune Home Buyers Guide')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Tribune Home Buyers Guide','#FFDC89'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Tribune Business Front')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Tribune Business Front','#90D4F7'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Tribune Classifieds')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Tribune Classifieds','#71E096'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Online Marketing')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Online Marketing','#F5A26F'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='2pg Brochure')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'2pg Brochure','#668DE5'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Trifold Brochure')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Trifold Brochure','#ED6D79'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='4pg Brochure')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'4pg Brochure','#5AD0E5'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Brochure Mailout')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Brochure Mailout','#DA97E0'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Broker Open House')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Broker Open House','#CFF381'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Website')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Website','#FF96E3'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Still Photography')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Still Photography','#BB96FF'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Aerial Photography')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Aerial Photography','#67EEBD'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Video')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Video','#CC87FF'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Signage')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Signage','#87FFE4'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Custom Signage')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Custom Signage','#BAFF87'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Matterport')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Matterport','#FFB487'


IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Misc')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,Color)
Select 198,'Misc','#FF87A2'

