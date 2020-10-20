
DECLARE @NoOfRows INT
SET @NoOfRows = (SELECT MAX(IdPropertyType) FROM Configuration_PropertyType)


IF NOT EXISTS(SELECT 1 FROM Configuration_PropertyType WHERE IdWebsite = 170)
BEGIN
Insert INTO Configuration_PropertyType
Select @NoOfRows+1,'Apartments / Flats','apartments-flats-type',170
UNION ALL
Select @NoOfRows+2,'Building','building-type',170
UNION ALL
Select @NoOfRows+3,'Co-op Properties','co-op-Properties-type',170
UNION ALL
Select @NoOfRows+4,'Commercial / Office','commercial-office-type',170
UNION ALL
Select @NoOfRows+5,'Condominiums','condominiums-type',170
UNION ALL
Select @NoOfRows+6,'CoolingType','coolingType-type',170
UNION ALL
Select @NoOfRows+7,'Cottages','cottages-type',170
UNION ALL
Select @NoOfRows+8,'Estate','estate-type',170
UNION ALL
Select @NoOfRows+9,'Farm / Ranch / Plantation','farm-ranch-plantation-type',170
UNION ALL
Select @NoOfRows+10,'Horse Property','horse-property-type',170
UNION ALL
Select @NoOfRows+11,'Land / Lots','land-lots-type',170
UNION ALL
Select @NoOfRows+12,'Other','other-type',170
UNION ALL
Select @NoOfRows+13,'Private Islands','private-islands-type',170
UNION ALL
Select @NoOfRows+14,'Recreational Property','recreational-property-type',170
UNION ALL
Select @NoOfRows+15,'Rental Apartments','rental-apartments-type',170
UNION ALL
Select @NoOfRows+16,'Single Family Homes','single-family-homes-type',170
UNION ALL
Select @NoOfRows+17,'Villas / Townhouses','villas-townhouses-type',170
UNION ALL
Select @NoOfRows+18,'Vineyard Real Estate','vineyard-real-estate-type',170
END


DECLARE @NoOfRows_Style INT
SET @NoOfRows_Style = (SELECT MAX(IdLifeStyle) FROM Configuration_LifeStyle)

IF NOT EXISTS(SELECT 1 FROM Configuration_LifeStyle WHERE IdWebsite = 170)
BEGIN
INSERT INTO Configuration_LifeStyle
Select @NoOfRows_Style+1,'55+ Retirement Community','55-retirement-community-lstyle',170
UNION ALL
Select @NoOfRows_Style+2,'Beach Resort Community','beach-resort-community-lstyle',170
UNION ALL
Select @NoOfRows_Style+3,'Boating / Yachting','boating-yachting-lstyle',170
UNION ALL
Select @NoOfRows_Style+4,'Castles and Palaces','castles-and-palaces-lstyle',170
UNION ALL
Select @NoOfRows_Style+5,'Country Club','country-club-lstyle',170
UNION ALL
Select @NoOfRows_Style+6,'Countryside / Rural','countryside-rural-lstyle',170
UNION ALL
Select @NoOfRows_Style+7,'Eco-Friendly','eco-friendly-lstyle',170
UNION ALL
Select @NoOfRows_Style+8,'Eco-friendly/Green Living','eco-friendly-green-living-lstyle',170
UNION ALL
Select @NoOfRows_Style+9,'Equestrian / Polo','equestrian-polo-lstyle',170
UNION ALL
Select @NoOfRows_Style+10,'Fishing','fishing-lstyle',170
UNION ALL
Select @NoOfRows_Style+11,'Fly-In Community','fly-in-community-lstyle',170
UNION ALL
Select @NoOfRows_Style+12,'Golf','golf-lstyle',170
UNION ALL
Select @NoOfRows_Style+13,'Historic / Antique','historic-antique-lstyle',170
UNION ALL
Select @NoOfRows_Style+14,'Island','island-lstyle',170
UNION ALL
Select @NoOfRows_Style+15,'Lakefront / Riverfront','lakefront-riverfront-lstyle',170
UNION ALL
Select @NoOfRows_Style+16,'Metropolitan / Urban','metropolitan-urban-lstyle',170
UNION ALL
Select @NoOfRows_Style+17,'Mountain','mountain-lstyle',170
UNION ALL
Select @NoOfRows_Style+18,'Ocean and Beach','ocean-and-beach-lstyle',170
UNION ALL
Select @NoOfRows_Style+19,'Outdoor Recreation','outdoor-recreation-lstyle',170
UNION ALL
Select @NoOfRows_Style+20,'Privacy','privacy-lstyle',170
UNION ALL
Select @NoOfRows_Style+21,'Ranch / Farm / Plantation','ranch-farm-plantation-lstyle',170
UNION ALL
Select @NoOfRows_Style+22,'Resort','resort-lstyle',170
UNION ALL
Select @NoOfRows_Style+23,'Skiing','skiing-lstyle',170
UNION ALL
Select @NoOfRows_Style+24,'Suburban','suburban-lstyle',170
UNION ALL
Select @NoOfRows_Style+25,'Tennis','tennis-lstyle',170
UNION ALL
Select @NoOfRows_Style+26,'University and College','university-and-college-lstyle',170
UNION ALL
Select @NoOfRows_Style+27,'Waterfalls','waterfalls-lstyle',170
UNION ALL
Select @NoOfRows_Style+28,'Waterfront','waterfront-lstyle',170
UNION ALL
Select @NoOfRows_Style+29,'Wine Country','wine-country-lstyle',170
UNION ALL
Select @NoOfRows_Style+30,'Wine Country / Vineyard','wine-country-vineyard-lstyle',170
UNION ALL
Select @NoOfRows_Style+31,'Yacht Club','yacht-club-lstyle',170
END
