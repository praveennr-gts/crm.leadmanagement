var template = {
   "documenttype":"newsletter", //specify document type (value: flyer or newsletter)
   "templayouts": { 
      "agent": 0,               // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                 // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
   },
   "imageasbackground": false,
   "multipleagents": false,     // for layouts with multiple agents (value: true or false)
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
     }
   ],
   addData : function (generateBrochure, data) {
        var me = generateBrochure, el;

        var listingData = me.listingData;
        var agentData = (data != undefined) ? data : me.agentData;
        var main = $(".js-main-table:visible");

        //adding header logo
        me.companyLogo(me.agentData, ".js-header-logo", "white");

        //adding listing data
         el = main.find(".js-property-addrdisplay");
          (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.html(listingData.AddrDisplay) : el.remove();
        el = main.find(".js-city");
          (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.html(listingData.AddrCity) : el.remove();
        el = main.find(".js-property-price");
          (listingData.Price != '' && listingData.Price != null) ? el.html(listingData.Price) : el.remove();
        el = main.find(".js-short-address");
          (listingData.Address != '' &&  listingData.Address != null) ? el.html(listingData.Address + ' - ') : el.remove();
        el = main.find(".js-advertiser-name");
          (listingData.AdvertiserName != '' && listingData.AdvertiserName != null) ? el.text(listingData.AdvertiserName) : el.remove();
        el = main.find(".js-property-description");
          if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); 
                me.flyerContent.propertyDetail = data;
                el.html(data); } 

        //adding agent data
        me.addAgentData(agentData);
        el = main.find(".js-website");
          (agentData.WebsiteURL != '' && agentData.WebsiteURL != null) ? el.find('a').attr("href", 'http://' + agentData.WebsiteURL).text(agentData.WebsiteURL) : el.empty();     

        //adding footer logo
        me.companyLogo(me.agentData, ".js-footer-logo", "white");

         if (agentData.IdWebsite == 525) {
           main.find($(".js-header-title")).css("color","#666");
           main.find($(".js-advertiser-name")).css("color","#666");
           main.find($(".js-website")).css("color","#666");
         }
         else{
          main.find($(".js-website")).css("color","#FFF");
         }

         if (agentData.IdWebsite == 533) {
        main.find($(".js-footer-information")).css("color","#FFFFFF");
        main.find($(".js-footer-information")).text("Warburg Realty Partnership LTD, as the Exclusive Agent, represents the seller of this property. All information in this document is from sources deemed reliable but is subject to errors, omissions, or changes without prior notice. No representation is made as to the accuracy of any information, including, without limitation, any description, amenities, floor plans, measurements or square footage. All information should be independently confirmed and any reliance is solely at buyer’s own risk. Real estate brokers and salespeople affiliated with Warburg Realty are independent contractors and are not employees of Warburg Realty. Equal Housing Opportunity");
        main.find($(".js-footer-information")).css("font-size","9px");
      }

    if (agentData.IdWebsite == 479) {
        html =  '<td class="js-font-bottom" valign="top" style="padding: 0; font-size:15px; text-align:center;">' +
                '<div style="padding: 10px 5px; background-color:#002349; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 11px;  width:100%; color:#FFF;">KAHALA OFFICE: 4211 Waialae Avenue, Suite 100 | Honolulu, HI 96816 | t 808.735.2411 | f 808.739.4411 | www.listsothebysrealty.com</div>' +
                '<div class="js-font-small" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 10px; background-color:#FFF; color: #000; text-align:center; padding: 10px 10px;"> Each Office is Independently Owned and Operated.The above information was gathered from sources deemed reliable but is not guaranteed by LIST Sotheby&#39;s International Realty or its agents. All square footage is approximate and may not match tax office records</div>' + 
              '</td>';
        el = main.find(".js-footer2");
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
                                '<td class="js-header-logo" style="border:none;margin: 0; padding: 10px; width:250px">' +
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
                                            '<div style="color:#001F50; font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; padding-top:5px; font-weight:bold;">' +
                                                '<a style="color:#001F50; text-decoration:none;" class="js-agent-name" target="_blank"></a>' +
                                            '</div>' +
                                            '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#001F50; display:none;" class="js-agent-title js-hidden-empty"></div>' +
                                            '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#001F50;" class="js-agent-phoneM"></div>' +
                                            '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#001F50;" class="js-website"><a target="_blank" style="color:#001F50; text-decoration:none;" href=""></a></div>' +
                                             '<div style="padding-top:2px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#001F50; text-decoration:none;" class="js-agent-email"></div>' +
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
                  '<td width="60%" valign="top" class="js-footer-information" style="padding: 5px 0">'+
                    '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:11px; color:#FFF;" class="js-advertiser-name"></div>' +
                    '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:11px;" class="js-website"><a target="_blank" style="text-decoration:none;" href=""></a></div>' +
                  '</td>' +
                  '<td width="40%" valign="top" class="js-footer-logo js-theme-modifier" modifier-type="text" style="color: #002B5E; text-align:right"></td>' +
                '</tr>' +
              '</table>'+
            '</div>' +
          '</td>' + 
        '</tr>'+

        '<tr>'+
        '<td valign="top" bgcolor="#002349">' +
            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFF" width="100%">' +  
                '<tr class="js-footer" valign="middle" >' +

                '</tr>' +
            '</table>' +
        '</td>' +
    '</tr>'+
    
     '</table> </div></td>'+
     '</tr>'+

    
'</table>'
}