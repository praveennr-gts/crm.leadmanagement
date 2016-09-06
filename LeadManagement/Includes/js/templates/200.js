var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": false,
  "hasLayoutsInComponentsFolder": false,
  "sections":[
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
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"text", "name":"right"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"text", "name":"left"}
            ]
         }
      ]
   },
   {//agent
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"default"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"custom"}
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
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"footer", "name":"centered"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"footer", "name":"left aligned"}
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
  addData: function(generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;

        me.addAgentData(agentData);
        me.addCustomDetails(listingData);

        //adding header logo
        me.companyLogo(me.agentData, ".js-header-logo", "white");

        //adding listing data 
        el = main.find(".js-property-addrdisplay");
        (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.html(listingData.AddrDisplay): el.remove();
        el = main.find(".js-city");
        (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.html(listingData.AddrCity): el.remove();
        el = main.find(".js-property-price");
        (listingData.Price != '' && listingData.Price != null) ? el.html(listingData.Price): el.remove();
        el = main.find(".js-short-address");
        (listingData.Address != '' && listingData.Address != null) ? el.html(listingData.Address + ' - '): el.remove();
        el = main.find(".js-advertiser-name");
        (listingData.AdvertiserName != '' && listingData.AdvertiserName != null) ? el.text(listingData.AdvertiserName): el.remove();

        //adding agent data
        el = main.find(".js-website");
        el.empty();
        (agentData.AgentUrl != '' && el != undefined && agentData.AgentUrl != null)? el.append(agentData.AgentUrl).attr("href", agentData.AgentUrl): el.remove(); 

        var text = listingData.Price != '' ? 'Now Offered at ' + listingData.Price : '';
        main.find($(".js-address-price")).html(text);

        //add property description
         main.find($(".js-property-description")).html(listingData.CommentsLong);
        
        el = main.find(".js-property-description");
          if (agentData.IdWebsite == 242) {
            var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
                me.flyerContent.propertyDetail = data;
                el.html(data); } 

        //adding footer logo
         $(".js-footer:visible").html(listingData.AdvertiserName);
        
        me.companyLogo(me.agentData, ".js-footer-logo", "white");

        $(".js-agent-content").on('click', function () {
            var layout = $(this).attr("layout");
            var main = $(".js-main-table:visible");
            var name = $(".js-agent-name");
            var photo = main.find(".js-agent-photo");
            var title = main.find(".js-agent-title");
            var email = main.find(".js-agent-email");
            var phone = main.find(".js-agent-phoneM");
            var cell = main.find(".js-agent-phoneO");
            var url = main.find(".js-website")

            switch (layout) {
                case "0":
               if (me.currentTemplateId == "200"){ 
                    name.show().css('font-weight','bold');
                    name.show().css('color','#666');
                    photo.show().removeClass("js-hidden-empty");
                    cell.hide().addClass("js-hidden-empty");
                }
                    break;
                case "1":
                 if (me.currentTemplateId== "200"){ 
                    name.show().css('font-weight','bold');
                    name.show().css('color','#4AB4C4');
                    photo.hide().addClass("js-hidden-empty");
                    cell.show().removeClass("js-hidden-empty");                    
                }
                break;
            };

            me.modifySource($(this), $(".js-agent-content"), "active");
        });

        if (agentData.IdWebsite == 525) {
           main.find($(".js-header-title")).css("color","#666");
         }



   if (agentData.IdWebsite == 479) {
          html = '<td>'+
                '<table width="600" align="center" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D"><tr>'+
                '<td valign="center" style="padding:10px 0px;text-align:center"><img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/listsir.png" width="200">'+
                '</td>'+
                '</tr><tr>'+
                  '<td style="font-size: 9px;color: #ffffff;text-align:center">'+
                  '<div>KAHALA OFFICE:42&nbsp;|&nbsp;|&nbsp;Waialae Avenue Suite 100&nbsp;|&nbsp;Honolulu. HI 96816&nbsp;| t 808.735.2411&nbsp;| f808.739.4411&nbsp;|&nbsp;<a href="www.listsothebysrealty.com" style="style="color:#ffffff;text-decoration:none"">www.listsothebysrealty.com</a></div>'+
                  '</td></tr><tr><td align="center" style="font-size: 9px;color: #ffffff; padding: 5px 4px;word-break: break-word;">'+
                 '<div>Each Office is independently Owned and Operated.the above information was gathered from sources deemed releable but is not guaranted by LIST Sotheby&#39;s International Realty ot its agents. All square footage is approximate and may not match tax office records.</div></td></tr><tr><td>&nbsp;</td></tr></table></td>';

        el = main.find(".js-footer-list");
        el.replaceWith(html);
    };
   },
   "html": '<table class="js-main-table main-table" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' + 
    '<tr>' + 
        '<td>' +
            '<table align="center" border="0" cellpadding="0" cellspacing="0" width="600" bgcolor="#E6F0EF" style="background-color:#E6F0EF; margin:auto;">' +
                '<tr>' +
                    '<td>' +
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%" bgcolor="#002349" class="js-theme-modifier" modifier-type="background" style="background-color:#002349">' +
                            '<tr width="100%">' +
                                '<td class="js-header-logo" style="border:none;margin: 0; padding: 10px; width:280px">' +
                                '</td>' +
                                '<td class="js-header-title" align="center" style="border:none;margin:0; padding:10px; width:280px; font-family: times new roman,times,serif; font-size: 20px; color:#FFF;">' +
                                    'Debuting to the Market' +
                                '</td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                '</tr>' +
                '<tr>' +
                    '<td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">' +
                        'Drop image here' + 
                    '</td>' +
                '</tr>' +
                '<tr>' +
                    '<td>' +
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                            '<tr>' +
                                '<td style="padding:10px">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" style=" background-color: #FFF">' +
                                        '<tr>' +
                                            '<td class="js-small-image" width="160" style="padding: 10px;" valign="top">' +
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="120" width="160">' +
                                                    '<tr>' +
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                                    '</tr>' +
                                                '</table>' +
                                            '</td>' +
                                            '<td class="js-text-content" style="padding:5px 10px" width="420">' +
                                                '<table border="0" cellspacing="0" cellpadding="5">' +
                                                    '<tr>' +
                                                        '<td class="js-short-address" style="color:#4AB4C4; font-size:18px; font-weight:bold; font-family: times new roman,times,serif; padding:5px 0"></td>' +
                                                    '</tr>' +
                                                    '<tr>' +
                                                        '<td class="js-property-description" style="font-size:14px; color:#666; font-family: times new roman,times,serif; padding:0 10px 10px 0;"></td>' +
                                                    '</tr>' +
                                                    '<tr>' +
                                                        '<td>' +
                                                            '<table border="0" cellpadding="0" cellspacing="0" align="right">' +
                                                                '<tr>' +
                                                                    '<td align="right">' +
                                                                        '<table bgcolor="#4AB4C4" border="0" cellpadding="0" cellspacing="0" style="border-radius:5px; background-color: #4AB4C4 !important">' +
                                                                            '<tr>' + 
                                                                                '<td style="padding:5px 10px 5px 10px;">' +
                                                                                    '<a class="js-property-details" href="" style="color:#FFF; text-decoration:none; text-shadow:0px 2px 2px #3a5606; font-size:14px; margin-right:5px; font-family: times new roman,times,serif;">Complete Details</a>' +
                                                                                '</td>' +
                                                                            '</tr>' +
                                                                        '</table>' +
                                                                    '</td>' +
                                                                    '<td align="right" style="padding:0 0 0 3px">' +
                                                                        '<table bgcolor="#4AB4C4" border="0" cellpadding="0" cellspacing="0" style="border-radius:5px; background-color: #4AB4C4 !important">' +
                                                                            '<tr>' + 
                                                                                '<td style="padding:5px 10px 5px 10px;">' +
                                                                                    '<a href="#" style="color:#FFF; text-decoration:none; text-shadow:0px 2px 2px #3a5606; font-size:14px; font-family: times new roman,times,serif;">Search More Homes</a>' +
                                                                                '</td>' +
                                                                            '</tr>' +
                                                                        '</table>' +
                                                                    '</td>' +
                                                                '</tr>' +
                                                            '</table>' +
                                                        '</td>' +
                                                    '</tr>' +
                                                '</table>' +
                                            '</td>' +
                                        '</tr>' +
                                    '</table>' +
                                '</td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                '</tr>' +
                '<tr>' +
                    '<td style="padding:0 10px">' +
                        '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFF" width="100%" style="color:#FFF; color:#666; background-color: #FFF">' +
                            '<tr>' +
                                '<td class="js-agent-details" width="480" align="left" valign="top" style="padding:10px;">' +
                                    '<table style="font-family: times new roman,times,serif;" border="0" cellpadding="0" cellspacing="0">' +
                                        '<tr>' +
                                            '<td>' + 
                                                '<div style="color:#333; font-size:18px; padding:0 0 3px 0; border-bottom:1px solid #333;">' +
                                                    '<a style="color:#666; text-decoration:none;font-weight:bold;" class="js-agent-name" target="_blank"></a>' +
                                                '</div>' +
                                                '<div class="js-agent-title" style="padding-top:5px;font-size:13px; color:#666;"></div>' +
                                                '<div class="js-agent-phoneM" style="padding-top:2px; font-size:13px; color:#666;"></div>' +
                                                '<div class="js-agent-phoneO" style="font-size:13px;color:#666;"></div>' +
                                                '<div class="js-agent-email" style="padding-top:2px;font-size:13px; color:#666;"></div>' +
                                                '<div style="padding-top:2px;font-size:13px; color:#666;">'+
                                                '<a class="js-website" href="" style="text-decoration:none;color:#666;"></a>'+
                                                '</div>' +
                                                
                                            '</td>' +
                                        '</tr>' +
                                    '</table>' +
                                '</td>' +
                                '<td class="js-agent-photo" width="80" align="right" height="102" valign="top" style="padding:10px"></td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                    '</tr>' + 
               '<tr> <td style="padding: 10px 0 0" class="js-footer-list"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background:#002349;">'+
              '<tr>' + 
                '<td style="border:none; padding:10px 20px">' + 
                  '<div style="font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">'+
                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                      '<tr>' +
                        '<td width="100%" valign="top" align="center" class="js-footer-information js-footer" style="padding: 5px 0; text-align:center">'+
                          '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:11px; color:#FFF;"></div>' +
                        '</td>' +
                      '</tr>' +
                    '</table>'+
                  '</div>' +
                '</td>' + 
              '</tr>'+
            '</table>' +
        '</td>' +
    '</tr>' +
'</table>'
}