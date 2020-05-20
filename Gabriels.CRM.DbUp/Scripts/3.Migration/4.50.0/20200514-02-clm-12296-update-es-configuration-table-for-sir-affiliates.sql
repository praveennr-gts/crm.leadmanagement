DECLARE @IdWebsiteList table (IdWebsite int)

INSERT INTO @IdWebsiteList (IdWebsite)
SELECT DISTINCT(IdWebsite) FROM Cache_Websites_AccountHierarchy
WHERE IdWebsite IN (
10,
197,
198,
199,
204,
222,
223,
225,
242,
243,
255,
258,
272,
274,
280,
285,
287,
288,
293,
294,
295,
298,
300,
301,
303,
305,
310,
311,
313,
324,
326,
327,
328,
334,
336,
338,
339,
340,
346,
352,
375,
391,
395,
397,
398,
401,
406,
407,
412,
431,
435,
437,
439,
452,
453,
458,
461,
462,
468,
469,
470,
471,
474,
478,
479,
482,
486,
487,
490,
491,
507,
515,
518,
519,
522,
531,
535,
537,
538,
548,
550,
551,
553,
554,
555,
556,
559,
560,
561,
563,
564,
565,
570,
575,
580,
582,
583,
586,
610,
613,
614,
615,
616
)

DELETE FROM Configuration_ElasticSearch 
WHERE IdWebsite IN 
	(SELECT IdWebsite FROM @IdWebsiteList)

DECLARE @ContactsConnString NVARCHAR(200)
IF (DB_NAME()='CRM')
BEGIN
	SET @ContactsConnString = 'production-crm-contacts'
END
ELSE
BEGIN
	SET @ContactsConnString = 'development-crm-contacts'
END

DECLARE @IdWebsite INT
SELECT @IdWebsite = MIN(IdWebsite) FROM @IdWebsiteList
WHILE @IdWebsite IS NOT NULL
BEGIN
	INSERT INTO [dbo].[Configuration_ElasticSearch]
           ([IdWebsite]
           ,[Enabled]
           ,[Uri_Contacts]
           ,[Uri_Listings]
           ,[Uri_Agents]
           ,[Uri_OfflineListings]
           ,[Alias_Contacts]
           ,[Alias_Listings]
           ,[Alias_Agents]
           ,[Alias_OfflineListings])
	SELECT
           @IdWebsite
           ,1
           ,'http://172.20.1.63:9200'
           ,'http://172.20.0.53:9200'
           ,'http://172.20.0.53:9200'
           ,'http://172.20.0.53:9200'
           ,@ContactsConnString
           ,'listings-sir-affiliates'
           ,'agents-sir-affiliates'
           ,'offline-listings'

	SELECT @IdWebsite = MIN(IdWebsite) FROM @IdWebsiteList WHERE IdWebsite > @IdWebsite
END