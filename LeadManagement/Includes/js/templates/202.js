var template = {
   "documenttype":"newsletter",
   "templayouts": { 
      "agent": 0,
      "text": 0 
   },
   "layouts":[
      {
         "name":"header",
         "layouts":[
            {
               "id":0,
               "name":"logo left"
            },
            {
               "id":1,
               "name":"logo right"
            }
         ]
      },{
         "name":"image",
         "layouts":''
      },{
         "name":"text",
         "layouts":''
      },{
         "name":"agent",
         "layouts":[
            {
               "id":0,
               "name":"photo right"
            },
            {
               "id":1,
               "name":"photo left"
            }
         ]
      },{
         "name":"footer",
         "layouts":[
            {
               "id":0,
               "name":"logo right"
            },
            {
               "id":1,
               "name":"logo left"
            }
         ]
      },{
         "name":"theme",
         "layouts":[
            {
               "id":0,
               "name":"marine blue"
            },
            {
               "id":1,
               "name":"burgundy"
            }
         ]
      }
   ],
   addData : function (generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;

        //add logo
        el = main.find($(".js-header-logo, .js-second-logo"));
        if (agentData.TemplateHeaderLogo != '' && agentData.TemplateHeaderLogo != null && el != undefined) {
          if (agentData.WebsiteURL != '') {
            el.find('a').attr("href", 'http://' + agentData.WebsiteURL);
          };
          el.find('a').empty().append('<img src="' + agentData.TemplateHeaderLogo + '" style="max-height:100px; max-width:250px"/>');
          el.find('img').load(function () {
            $(this).attr({
              height: $(this).height(),
              width: $(this).width()
            }).removeAttr("style");
          });
        };

        me.addAgentData(agentData);
        
        main.find($(".js-property-details")).attr('href', listingData.SeoURL);
        main.find($(".js-header-address")).html(listingData.AddressDisplay);
        main.find($(".js-property-price")).html(listingData.Price);
        main.find($(".js-city")).text(listingData.AddrCity);
        main.find($(".js-property-details")).text("Visit " + listingData.SeoURL);

        el = main.find($(".js-short-address"));
        if (listingData.Address != '' && el != undefined && listingData.Address != null) {
          el.html(listingData.Address + ' - ');
        };

        //add website
        el = main.find($(".js-website"));
        if (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null) {
          el.find('a').attr("href", agentData.WebsiteURL).text(agentData.WebsiteURL);
        };

        //advertiser name
        el = main.find($(".js-advertiser-name"));
        if (listingData.AdvertiserName != '' && el != undefined && listingData.AdvertiserName != null) {
          el.text(listingData.AdvertiserName);
        };

        //add property description
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
            me.flyerContent.propertyDetail = data;
        main.find($(".js-property-description")).html(data);
   },
   changeAgentLayout : function (layout, documentType) {
        var photo = $(".js-agent-photo:visible");
        var details = $(".js-agent-details:visible");

        switch (layout) {
            case "0":
                photo.before(details);
                break;
            case "1":
                details.before(photo);
                break;
        }
   },
   changeFooterLayout : function (layout, documentType) {
        var info = $(".js-footer-information:visible");
        var logo = $(".js-second-logo:visible");

        switch (layout) {
            case "0":
                logo.before(info);
                logo.css("text-align","right");
                info.css("text-align","left");
                break;
            case "1":
                info.before(logo);
                logo.css("text-align","left");
                info.css("text-align","right");
                break;
        }
   },
   "html": '<table class="js-main-table main-table" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' + 
     '<tr> <td> <div align="center"> <table class="js-header js-theme-modifier" modifier-type="background" bgcolor="#002349" border="0" cellspacing="0" cellpadding="0" width="600" style="background-color:#002349"> <tr> <td class="js-header-logo" width="50%" style="border:none; padding: 0px;"> <table border="0" cellspacing="0" cellpadding="0" width="100%"> <tr> <td style="padding:15px 25px"> <p><span style="font-size:18.0pt;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#195D93"><a href="http://heritagesir.com/" style="text-decoration:none"><img border="0" src="https://s3.amazonaws.com/gtsmedia/%5b191a13fd-884f-4b05-8863-570324075059%5dHSIR_logo_blue.png"></a></span> </p></td></tr></table> </td><td class="js-header-title" width="50%" style="border:none; padding:0px; text-align:center;"> <table border="0" cellspacing="0" cellpadding="0" width="100%"> <tr> <td style="padding:0 25px"><strong><span style="font-family:&#39;Arial&#39;,&#39;sans-serif&#39;; color:#fff; font-size:15px;">NEW REAL ESTATE LISTING</span></strong></td></tr></table> </td></tr></table> </div></td></tr>'+
     '<tr> <td style="padding: 0 0 10px"> <div align="center"> <table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF"> '+
     '<tr> <td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; padding:0">Drop image here</td></tr>'+
     '</table></div></td></tr>'+

     '<tr>'+
       '<td style="margin: 0 0 5px">' +
          '<div align="center">' + 
                  '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF">' +

                          '<td valign="top" width="66%">' +
                            '<div style="text-transform:uppercase; color:#BE413E; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; text-align: center; font-size: 20px;">Gorgeous home in <span class="js-city"></span></div>' +
                            '<div style="text-align: center; font-size: 16px;"><span style="color:#BE413E; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;;" class="js-short-address"></span><span style="color:#001F50; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-weight:bold" class="js-property-price"></span></div>' +
                            '<div class="js-property-description" style="color:#001F50; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:14px; border-top: 1px solid #B7BCD0; border-bottom: 1px solid #B7BCD0; margin:5px 10px 5px 5px; padding-top: 5px; padding-bottom: 5px; line-height: 20px;"></div>' +
                            '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; margin:5px 10px 5px 5px;">'+
                              '<table>' +
                                '<td class="js-agent-details" width="280" align="left" valign="top" style="padding-left:2px;">' +
                                    '<table style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;;" border="0" cellpadding="0" cellspacing="0">' +
                                            '<div style="color:#001F50; font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; padding-top:5px; font-weight:bold;">' +
                                                '<a style="color:#001F50; text-decoration:none;" class="js-agent-name" target="_blank"></a>' +
                                            '</div>' +
                                            '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#001F50;" class="js-agent-phoneM"></div>' +
                                            '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#001F50;" class="js-agent-phoneO"></div>' +
                                            '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#001F50; text-decoration:none;" class="js-agent-email"></div>' +
                                            '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#001F50;" class="js-website"><a style="color:#001F50; text-decoration:none;" href=""></a></div>' +
                                        '</tr>' +
                                    '</table>' +
                                '</td>' +
                                '<td class="js-agent-photo" width="80" align="right" height="102" valign="top" style="padding-right:10px"></td>' +
                              '</table>' +
                            '</div>' +
                          '</td>' +

                          '<td valign="top" width="34%">' +

                            '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +

                                '<tr>'+
                                  '<td class="js-small-image" width="100%" style="padding: 2px 0;" valign="top">' +
                                      '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="200">' +
                                          '<tr>' +
                                              '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                          '</tr>' +
                                      '</table>' +
                                   '</td>' +
                                '</tr>'+

                                '<tr>'+
                                  '<td class="js-small-image" width="100%" style="padding: 2px 0;" valign="top">' +
                                      '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="200">' +
                                          '<tr>' +
                                              '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                          '</tr>' +
                                      '</table>' +
                                   '</td>' +
                                '</tr>' +
                            '</table>' +

                          '</td>' +

                  '</table>' +
           '</div>' +
       '</td>' +
     '</tr>'+

     '<tr> <td style="padding: 10px 0 0"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background:#002349;">'+
        '<tr>' + 
          '<td style="border:none; padding:10px 20px">' + 
            '<div style="font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">'+
              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                '<tr>' +
                  '<td width="50%" valign="top" class="js-footer-information" style="padding: 5px 0">'+
                    '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:11px; color:#FFF;" class="js-advertiser-name"></div>' +
                    '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:11px; color:#FFF;" class="js-website"><a style="color:#FFF; text-decoration:none;" href=""></a></div>' +
                  '</td>' +
                  '<td width="50%" valign="top" class="js-second-logo js-theme-modifier" modifier-type="text" style="color: #002B5E; text-align:right"><a href="#" target="_blank"></a></td>' +
                '</tr>' +
              '</table>'+
            '</div>' +
          '</td>' + 
        '</tr>'+
     '</table> </div></td></tr>'+
'</table>'
}