
IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_MenuLinks'
			)
		)
BEGIN
	CREATE TABLE [dbo].[Configuration_MenuLinks] (
		[IdWebsite] [int] 
		,[LinksJSON] NVARCHAR(MAX) 
		)
END
GO

IF (
		EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_MenuLinks'
			)
		)
BEGIN
	
	INSERT INTO [Configuration_MenuLinks]([IdWebsite],[LinksJSON])
	SELECT 170, '{"isDark":true,"id":"Links","className":"nonrestrictive","label":"Links","view":"links","icon":"link","hasSub":true,"permission":"ViewLinks","subItems":{"extranet":{"href":"https://www.christiesrealestate.net","label":"Extranet"},"docusign":{"className":"js-docu-sign","label":"DocuSign","redirectFromScript":true,"condition":"enableDocuSignSSO"},"paperlesspipeline":{"href":"https://app.paperlesspipeline.com/accounts/login/","label":"Paperless Pipeline","condition":"enablePaperlessPipeline"},"myramseyportal":{"href":"http://cirennjportal.com","label":"MyRamsey Portal","condition":"enableMyRamseyPortal"},"myhobokenportal":{"href":"http://mychristiesportal.com","label":"MyHoboken Portal","condition":"enableMyHobokenPortal"},"nnjdashboard":{"href":"https://spresimages.s3.us-east-2.amazonaws.com/agentpage/ADashboard_NJ.html","label":"NNJ Dashboard","condition":"enableNNJDashboard"},"whvdashboard":{"href":"https://spresimages.s3.us-east-2.amazonaws.com/agentpage/ADashboard_WHV.html","label":"WHV Dashboard","condition":"enableWHVDashboard"}}}'
	UNION ALL
	SELECT 258, '{"isDark":true,"id":"Links","className":"nonrestrictive","label":"Links","view":"links","icon":"link","hasSub":true,"permission":"ViewLinks","subItems":{"access":{"href":"http://www.access.sir.com/","label":"Access"},"AFHAgentApp":{"href":"http://atlantafinehomes2.yapmo.com/","label":"AFH Agent App"},"AFHSIR":{"href":"http://www.afhsir.com/","label":"AFHSIR.com"},"docusign":{"href":"http://www.docusign.com/","label":"DocuSign"},"Egnyte":{"href":"https://atlantafinehomes.egnyte.com/","label":"Egnyte"},"FMLS":{"href":"http://www.fmls.com/","label":"FMLS"},"HelpAtlantaFineHomes":{"href":"http://help.atlantafinehomes.com/","label":"Help. AtlantaFineHomes.com"},"MarketKetchup":{"href":"https://www.marketketchup.com/","label":"Market Ketchup"},"PriceChange":{"href":"http://pricechange.atlantafinehomes.com","label":"Price Change"},"SIR":{"href":"http://www.sir.com/","label":"SIR.com"}}}'
	UNION ALL
	SELECT 280, '{"isDark":true,"id":"Links","className":"nonrestrictive","label":"Links","view":"links","icon":"link","hasSub":true,"permission":"ViewLinks","subItems":{"Create":{"href":"http://create.summitsir.com","label":"Create"},"SkySlope":{"href":"https://app.skyslope.com/","label":"SkySlope"},"TourBuzz":{"href":"https://tours.summitsothebysrealty.com/login","label":"TourBuzz"},"SIRAccess":{"href":"https://access.sir.com/content/landing/sir/en/public.html","label":"SIR Access"},"AgentWebsite":{"href":"http://admintool.gabriels.net/","label":"Agent Website"},"ListTrac":{"href":"https://access.sir.com/content/landing/sir/en/public.html","label":"ListTrac"},"SSIRPortal":{"href":"http://portal.summitsir.com/","label":"SSIR Portal"},"HumanityFloorTime":{"href":"https://www.humanity.com/app/","label":"Humanity Floor Time"},"PayAgentBill":{"href":"https://create.summitsir.com/pay-agent-bill","label":"Pay Agent Bill"},"zipFormPlus":{"href":"https://www.zipformplus.com/","label":"zipForm Plus"},"DocuSign":{"href":"https://www.docusign.com/","label":"DocuSign"},"Humanity":{"href":"https://summit3.humanity.com/app/ ","label":"Humanity"}}}'
	UNION ALL
	SELECT 288, '{"isDark":true,"id":"Links","className":"nonrestrictive","label":"Links","view":"links","icon":"link","hasSub":true,"permission":"ViewLinks","subItems":{"dash":{"href":"https://access.sir.com/content/landing/sir/en/public.html","label":"Access/DASH"},"zipforms":{"href":"https://www.car.org/zipform/zf/plus","label":"CAR - Zipforms"},"docusign":{"href":"https://www.docusign.com/","label":"Docusign","style":"background:linear-gradient(to left,#134366 0, #134366 10%, white 10%, white 80%, #134366 10%,#134366 )no-repeat;background-size:100% 1px ;"},"office365mail":{"href":"https://login.microsoftonline.com/","label":"Office 365 Webmail","style":"background:linear-gradient(to left,#134366 0, #134366 10%, white 10%, white 80%, #134366 10%, #134366 )no-repeat; background-size:100% 1px ;"},"resources":{"href":"/SSO?ConsumerServiceUrl=https://resources.ggsir.com/&RelayState=Dashboard&Issuer=https://resources.ggsir.com/wp-content/plugins/miniorange-saml-20-single-sign-on/","label":"GGSIR Resources","style":"background:linear-gradient(to left,#134366 0, #134366 10%, white 10%, white 80%, #134366 10%, #134366 )no-repeat; background-size:100% 1px ;"}}}'
	UNION ALL
	SELECT 406, '{"isDark":true,"id":"Links","className":"nonrestrictive","label":"Links","view":"links","icon":"link","hasSub":true,"permission":"ViewLinks","subItems":{"Sharepoint":{"href":"https://gulftobay.sharepoint.com/SitePages/Home.aspx","label":"Sharepoint"},"DASH":{"href":"https://access.sir.com/content/landing/sir/en/public.html","label":"SIR Access"}}}'
	UNION ALL
	SELECT 412, '{"isDark":true,"id":"Links","className":"nonrestrictive","label":"Links","view":"links","icon":"link","hasSub":true,"permission":"ViewLinks","subItems":{"AccessSIR":{"href":"https://access.sir.com/content/landing/sir/en/public.html","label":"Access.sir.com"},"SSIRAgentIntranet":{"href":"http://members.steamboatsir.com/","label":"SSIR Agent Intranet"},"REColorado":{"href":"https://www.recolorado.com/","label":"REColorado"},"CTMeContracts":{"href":"https://www.ctmecontracts.com/eContracts/wp/index.htm","label":"CTMe Contracts"},"RezoraLogin":{"href":"http://steamboatsir.rezora.com","label":"Rezora Login"},"steamboatsir":{"href":"https://steamboatsir.com/","label":"steamboatsir.com"},"Sothebysrealty":{"href":"https://sothebysrealty.com/","label":"Sothebysrealty.com"},"SteamboatSIRFacebookPage":{"href":"https://www.facebook.com/SteamboatSothebys/","label":"Steamboat SIR Facebook page"}}}'
	UNION ALL
	SELECT 558, '{"isDark":true,"id":"Links","label":"Links","icon":"link","hasSub":true,"permission":"ViewLinks","subItems":{"mls":{"label":"MLS","href":"http://www.flexmls.com"},"ZipForms":{"label":"ZipForms","href":"http://www.zipformplus.com"},"Office365":{"label":"Office 365","href":"https://login.microsoftonline.com"},"GuamGIS":{"label":"Guam GIS","href":"http://www.guam-am-gis.com/html5viewer/Index.html?viewer=GMobileApp"},"lmwc":{"label":"Land Mgt Web Center","href":"http://egis.guam.gov"},"SupraLockbox":{"label":"Supra Lockbox","href":"http://supraweb.suprakim.com"},"Sharepoint":{"label":"Today’s Sharepoint","href":"https://guamhome365.sharepoint.com/default.aspx"},"timeanddate":{"label":"Time & Date Calculator","href":"https://www.timeanddate.com/date/dateadded.html"},"dlmpostings":{"label":"DLM Postings","href":"http://guamhome.knack.com/postings"},"realestatetrainingbydavidknox":{"label":"David Knox Training","href":"http://www.realestatetrainingbydavidknox.com/login"},"Skyslope":{"label":"Skyslope","href":"http://app.skyslope.com/"}}}'
	UNION ALL
	SELECT 567, '{"isDark":true,"id":"Links","label":"Links","icon":"link","hasSub":true,"permission":"ViewLinks","subItems":{"olr":{"label":"OLR","href":"/OLR"},"XpressDocs":{"label":"XpressDocs","href":"/XpressDocs"},"docusign":{"subImage":{"url":"../../includes/images/docusign_logo_gray.png","width":82},"href":"https://account.docusign.com/organizations/8cdfb13c-4ae0-4019-ba43-6e5bac4476de/saml2/login/sp/afe973b6-00c2-44fb-8d85-1a6c26091ec3"},"townresidential":{"label":"TOWN Website","href":"http://www.townresidential.com/"},"REBNY":{"label":"REBNY","href":"https://www.rebny.com/"},"RLS":{"label":"RLS","href":"https://rlsny.com/"},"Office365":{"label":"Office 365","href":"http://portal.office.com"},"TownPortals":{"label":"Town Portals","href":"https://marketing.townresidential.com/default.aspx"}}}'
	UNION ALL
	SELECT 585, '{"isDark":true,"id":"Links","className":"nonrestrictive","label":"Links","view":"links","icon":"link","hasSub":true,"permission":"ViewLinks","subItems":{"DASH":{"href":"https://dash.bhgrealestate.com/home.html","label":"DASH"},"GREENHOUSE":{"href":"https://greenhouse.bhgre.com/content/BHGRE/en/public.html","label":"GREENHOUSE"},"YOUTUBE":{"href":"http://www.youtube.com/channel/UCmZ_0CztKpdtIdO_B82MKvQ","label":"YOUTUBE"},"FACEBOOK":{"href":"http://www.facebook.com/bettermcr","label":"FACEBOOK"},"INSTAGRAM":{"href":"http://www.instagram.com/bhgremcrbahamasgroup","label":"INSTAGRAM"},"LINKEDIN":{"href":"http://www.linkedin.com/company/better-homes-gardens-real-estate-mcr-bahamas-group","label":"LINKEDIN"}}}'
	UNION ALL
	SELECT 598, '{"isDark":true,"id":"Links","label":"Links","icon":"link","hasSub":true,"subItems":{"ClosingSite":{"href":"http://portal.bethwolff.com/","label":"Closing Site"},"PromoRepublic":{"href":"https://app.promorepublic.com/","label":"PromoRepublic"},"Dotloop":{"href":"/saml/dotloop","label":"Dotloop"}}}'

END
GO