var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",     //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": false,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": false,
  sections:[
   {//header
      "active":true,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"logo left"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"logo right"}
            ]
         }
      ]
   },
   {//image
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":false
         }
      ]
   },
   {//text
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":false
         }
      ]
   },
   {//agent
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"photo right"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"photo left"}
            ]
         },
         {
            "title":"content",
            "layouts":[
               { "id":0, "active":true , "class":"js-agent-content", "type":"agent", "name":"standard a"},
               { "id":1, "active":false, "class":"js-agent-content", "type":"agent", "name":"standard b"}
            ]
         },
         {
            "title":"source",
            "layouts":[
               { "id":0, "active":true , "class":"js-agent-change", "type":"agent", "name":"listing agent"},
               { "id":1, "active":false, "class":"js-agent-change", "type":"agent", "name":"current agent"}
            ]
         }
      ]
   },
   {//footer
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"footer", "name":"logo right"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"footer", "name":"logo left"}
            ]
         }
      ]
   },
   {//themes
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"theme", "name":"marine blue"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"theme", "name":"burgundy"},
               { "id":2, "active":false, "class":"js-activate-suboption", "type":"theme", "name":"wine berry"}
            ]
         }
      ]
   },
   {//page
      "active":false,
      "subsections":[
         {
            "title":"floorplan",
            "layouts":false
         }
      ],
      "name": "page"
    }
  ],
   addData : function (generateBrochure, data) {
        var me = generateBrochure, el;

        var listingData = me.listingData;
        var agentData = (data != undefined) ? data : me.agentData;
        var main = $(".js-main-table:visible");

        //adding header logo
        me.companyLogo(me.agentData, ".js-header-logo", "white",250,null);

        //adding listing data
         el = main.find(".js-property-addrdisplay");
          (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.html(listingData.AddrDisplay) : el.remove();
        el = main.find(".js-city");
          (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.html(listingData.AddrCity) : el.remove();
        el = main.find(".js-property-price");
          (listingData.Price != '' && listingData.Price != null) ? el.html(listingData.Price) : el.remove();
        el = main.find(".js-short-address");
          (listingData.Address != '' &&  listingData.Address != null) ? el.html(listingData.Address + ' - ') : el.remove();
           el = main.find($(".js-advertiser-name"));
        el.empty();
        if (listingData.AdvertiserName != '' && el != undefined && listingData.AdvertiserName != null) {
            el.append(listingData.AdvertiserName.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };
        main.find($(".js-property-description")).html(listingData.CommentsLong);
        
        el = main.find(".js-property-description");
          if (agentData.IdWebsite == 242) {
            var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
                me.flyerContent.propertyDetail = data;
                el.html(data); } 

         if (agentData.IdWebsite == 525) {
          main.find($(".js-address-price")).html(listingData.AddressDisplay +", Belize"+ '<br>' + text);
         }

        //adding agent data
        me.addAgentData(agentData);
        el = main.find(".js-website");
        el.empty();
        (agentData.AgentUrl != '' && el != undefined && agentData.AgentUrl != null)? el.append(agentData.AgentUrl).attr("href", agentData.AgentUrl): el.remove();     

        //adding footer logo
        me.companyLogo(me.agentData, ".js-footer-logo", "white");

         if (agentData.IdWebsite == 525) {
           main.find($(".js-header-title")).css("color","#666");
           main.find($(".js-advertiser-name")).css("color","#666");
           main.find($(".js-website")).css("color","#666");
         }
        

    if (agentData.IdWebsite == 479) {
        html = '<td>'+
                '<table width="600" align="center" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D"><tr>'+
                '<td valign="center" style="padding:10px 0px;text-align:center"><img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/listsir.png" width="200">'+
                '</td>'+
                '</tr><tr>'+
                  '<td style="font-size: 9px;color: #ffffff;text-align:center">'+
                  '<div>KAHALA OFFICE:42&nbsp;|&nbsp;|&nbsp;Waialae Avenue Suite 100&nbsp;|&nbsp;Honolulu. HI 96816&nbsp;| t 808.735.2411&nbsp;| f808.739.4411&nbsp;|&nbsp;<a href="www.listsothebysrealty.com" style="color:#ffffff;text-decoration:none">www.listsothebysrealty.com</a></div>'+
                  '</td></tr><tr><td align="center" style="font-size: 9px;color: #ffffff; padding: 5px 4px;word-break: break-word;">'+
                 '<div>Each Office is independently Owned and Operated.the above information was gathered from sources deemed releable but is not guaranted by LIST Sotheby&#39;s International Realty ot its agents. All square footage is approximate and may not match tax office records.</div></td></tr><tr><td>&nbsp;</td></tr></table></td>';

        el = main.find(".js-footer-list");
        el.replaceWith(html);
    };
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
        var logo = $(".js-footer-logo:visible");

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
     '<tr> <td> <div align="center">'+ 
     ' <table class="js-header js-theme-modifier" modifier-type="background" bgcolor="#002349" border="0" cellspacing="0" cellpadding="0" width="600" style="background-color:#002349">'+
                '<tr>' +
                    '<td>' +
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                            '<tr width="100%">' +
                                '<td class="js-header-logo" style="border:none;margin: 5px; padding: 15px; width:290px;" align="left">' +
                                '</td>' +
                                '<td class="js-header-title" align="center" style="margin:0; padding:10px; width:310px; font-family: times new roman,times,serif; font-size: 20px; color:#FFF;">' +
                                    'NEW REAL ESTATE LISTING' +
                                '</td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                '</tr>' +
          '</table>' +
      '</div></td></tr>'+
     '<tr> <td style="padding: 0 0 10px"> <div align="center"> <table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF"> '+
     '<tr> <td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; padding:0">Drop image here</td></tr>'+
     '</table></div></td></tr>'+

     '<tr>'+
       '<td style="margin: 0 0 5px">' +
          '<div align="center">' + 
                  '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF">' +

                          '<td valign="top" width="66%">' +
                            '<div class="js-property-addrdisplay" style="text-transform:uppercase; color:#BE413E; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; text-align: center; font-size: 20px;"></div>' +
                            '<div style="text-align: center; font-size: 16px;"><span style="color:#BE413E; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;;" class="js-short-address"></span><span style="color:#001F50; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-weight:bold" class="js-property-price"></span></div>' +
                            '<div class="js-property-description" style="color:#001F50; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:14px; border-top: 1px solid #B7BCD0; border-bottom: 1px solid #B7BCD0; margin:5px 10px 5px 5px; padding-top: 5px; padding-bottom: 5px; line-height: 20px;"></div>' +
                            '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; margin:5px 10px 5px 5px;">'+
                              '<table>' +
                                '<td class="js-agent-details" width="280" align="left" valign="top" style="padding-left:2px;">' +
                                    '<table style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;;" border="0" cellpadding="0" cellspacing="0">' +
                                            '<div style="color:#001F50; font-size:18px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; padding-top:5px; font-weight:bold;">' +
                                                '<a style="text-decoration:none;" class="js-agent-name" target="_blank"></a>' +
                                            '</div>' +
                                            '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px;" class="js-agent-title"></div>' +
                                            '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px;" class="js-agent-phoneM"></div>' +
                                             '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px;" class="js-agent-phoneO"></div>' +    '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px;text-decoration:none;" class="js-agent-email"></div>' +
                                             '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px;text-decoration:none;">'+
                                             '<a class="js-website" href="" style="text-decoration:none;"></a>'+
                                             '</div>' +
                                        '</tr>' +
                                    '</table>' +
                                '</td>' +
                                '<td class="js-agent-photo" width="80" align="right" height="102" valign="top" style="padding-LEFT:10px"></td>' +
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

     '<tr> <td style="padding: 10px 0 0" class="js-footer-list"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background:#002349;">'+
        '<tr>' + 
          '<td style="border:none; padding:10px 20px">' + 
            '<div style="font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">'+
              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                '<tr>' +
                  '<td width="60%" valign="middle" class="js-footer-information" style="padding: 5px 0">'+
                    '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:11px; color:#FFF;" class="js-advertiser-name"></div>' +
                  '</td>' +
                  '<td width="40%" valign="top" class="js-footer-logo" style="color: #002B5E; text-align:right"></td>' +
                '</tr>' +
              '</table>'+
            '</div>' +
          '</td>' + 
        '</tr>'+
        '<tr>'+
          '<td valign="top">' +
              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFF" width="100%">' +  
                  '<tr class="js-footer2" valign="middle" >' +
                  '</tr>' +
              '</table>' +
          '</td>' +
        '</tr>'+
     '</table> </div></td>'+
     '</tr>'+

    
'</table>'
}