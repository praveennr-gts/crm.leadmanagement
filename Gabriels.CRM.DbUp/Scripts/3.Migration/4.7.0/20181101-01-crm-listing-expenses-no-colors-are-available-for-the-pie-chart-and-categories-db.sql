IF NOT EXISTS(Select * from sys.tables where name='Configuration_Website_ListingExpenseCategories')
Create table Configuration_Website_ListingExpenseCategories(IdWebsite INT,IdListingExpenseCategory INT IDENTITY(1,1),Name VARCHAR(100),CssClass VARCHAR(500))

--Default Categories
IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Website')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 0,'Website','expenses--color-malibu'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Direct Mail')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 0,'Direct Mail','expenses--color-alice-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Property Flyer / Brochure')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 0,'Property Flyer / Brochure','expenses--color-moss-green'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Miscellaneous')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 0,'Miscellaneous','expenses--color-zanah'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Advertisement')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 0,'Advertisement','expenses--color-picton-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=0 AND Name='Open House')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 0,'Open House','expenses--color-apple'

---Saunders Categories
IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Newspaper Print')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Newspaper Print','expenses--color-pastel-green'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Magazine Print')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Magazine Print','expenses--color-light-sky-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Saunders Sales Book')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Saunders Sales Book','expenses--color-plum'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Social Media')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Social Media','expenses--color-lavender-rose'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Google Display')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Google Display','expenses--color-golden-glow'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='YouTube')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'YouTube','expenses--color-heliotrope'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Syndication Feeds')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Syndication Feeds','expenses--color-mauve'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Photography')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Photography','expenses--color-cornflower-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Video')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Video','expenses--color-green-cyan'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Signage')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Signage','expenses--color-sulu'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Brochures')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Brochures','expenses--color-light-slate-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Postcards')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Postcards','expenses--color-froly'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Floorplans')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Floorplans','expenses--color-pink-salmon'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Rendertings')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Rendertings','expenses--color-turquoise-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Personal')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Personal','expenses--color-sandy-brown'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=524 AND Name='Miscellaneous')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 524,'Miscellaneous','expenses--color-pink-red'



IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Agent Marketing/Spending')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Agent Marketing/Spending','expenses--color-light-slate-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Broker Direct Mail')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Broker Direct Mail','expenses--color-pink-salmon'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Corporate Just Listed')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Corporate Just Listed','expenses--color-golden-glow'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Floorplans')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Floorplans','expenses--color-light-sky-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Homes Magazine')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Homes Magazine','expenses--color-pastel-green'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='New Development Costs')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'New Development Costs','expenses--color-sandy-brown'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='New York Observer')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'New York Observer','expenses--color-cornflower-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='NYT DIGITAL')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'NYT DIGITAL','expenses--color-froly'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='NYT House and Home')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'NYT House and Home','expenses--color-turquoise-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Photography Expense')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Photography Expense','expenses--color-plum'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Property Brochures')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Property Brochures','expenses--color-sulu'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Signage Costs')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Signage Costs','expenses--color-lavender-rose'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Wall Street Journal - Media')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Wall Street Journal - Media','expenses--color-mauve'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=533 AND Name='Wall Street Journal Digital')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 533,'Wall Street Journal Digital','expenses--color-green-cyan'

----- Damianos ----

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Abaconian')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Abaconian','expenses--color-light-slate-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Eleutheran')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Eleutheran','expenses--color-pink-salmon'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Tribune Home Buyers Guide')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Tribune Home Buyers Guide','expenses--color-golden-glow'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Tribune Business Front')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Tribune Business Front','expenses--color-light-sky-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Tribune Classifieds')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Tribune Classifieds','expenses--color-pastel-green'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Online Marketing')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Online Marketing','expenses--color-sandy-brown'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='2pg Brochure')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'2pg Brochure','expenses--color-cornflower-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Trifold Brochure')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Trifold Brochure','expenses--color-froly'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='4pg Brochure')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'4pg Brochure','expenses--color-turquoise-blue'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Brochure Mailout')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Brochure Mailout','expenses--color-plum'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Broker Open House')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Broker Open House','expenses--color-sulu'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Website')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Website','expenses--color-lavender-rose'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Still Photography')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Still Photography','expenses--color-mauve'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Aerial Photography')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Aerial Photography','expenses--color-green-cyan'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Video')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Video','expenses--color-heliotrope'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Signage')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Signage','expenses--color-aquamarine'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Custom Signage')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Custom Signage','expenses--color-reef'

IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Matterport')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Matterport','expenses--color-hit-pink'


IF NOT EXISTS(Select 1 FROM Configuration_Website_ListingExpenseCategories WHERE IdWebsite=198 AND Name='Misc')
INSERT INTO Configuration_Website_ListingExpenseCategories(IdWebsite,Name,CssClass)
Select 198,'Misc','expenses--color-pink-red'