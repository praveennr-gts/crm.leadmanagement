var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype": "newsletter",    //specify document type (value: flyer or newsletter)
  "templayouts": {
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": false,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": false,
  "sections":[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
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
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"theme", "name":"white"},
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
           // me.flyerContent.propertyDetail = data;
            //main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
          

        //adding footer logo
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
               if (me.currentTemplateId == "204"){ 
                    name.show().css('font-weight','bold');
                    name.show().css('color','#ffffff');
                    photo.show().removeClass("js-hidden-empty");
                    cell.hide().addClass("js-hidden-empty");
                }
                    break;
                case "1":
                 if (me.currentTemplateId== "204"){ 
                    name.show().css('font-weight','bold');
                    name.show().css('color','#ffffff');
                    photo.hide().addClass("js-hidden-empty");
                    cell.show().removeClass("js-hidden-empty");                     
                }
                break;
            };

            me.modifySource($(this), $(".js-agent-content"), "active");
        });

         if (agentData.IdWebsite == 525) {
           main.find($(".js-property-addrdisplay")).css("color","#001F50");
           main.find($(".js-address-price")).css("color","#001F50");
           main.find($(".js-agent-name")).css("color","#000");
           main.find($(".js-agent-title")).css("color","#000");
           main.find($(".js-agent-phoneM")).css("color","#000");
           main.find($(".js-agent-phoneO")).css("color","#000");
           main.find($(".js-agent-email")).css("color","#000");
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
    changeAgentLayout: function(layout, documentType) {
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
    changeFooterLayout: function(layout, documentType) {
        var info = $(".js-footer-information:visible");
        var logo = $(".js-footer-logo:visible");

        switch (layout) {
            case "0":
                logo.before(info);
                logo.css("text-align", "right");
                info.css("text-align", "left");
                break;
            case "1":
                info.before(logo);
                logo.css("text-align", "left");
                info.css("text-align", "right");
                break;
        }
    },
    "html": '<table align="center" class="js-main-table main-table" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' +
            '<tr>'+
                '<td>'+
                    '<div align="center">' +
                      '<table border="0" cellspacing="0" cellpadding="0" width="600">' +
                            '<tr>' +
                                '<td style="padding: 10px">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                        '<tr width="100%" >' +
                                            '<td style="padding:0;font-family:Arial,sans-serif;font-size:12pt;color:#003366;text-align:center"><b>Click any image below for more information and stunning photography!</b>' +
                                            '</td>' +
                                        '</tr>' +
                                    '</table>' +
                                '</td>' +
                            '</tr>' +
                        '</table>' +
                     '</div>'+
                '</td>'+
            '</tr>' +

            '<tr>'+
                '<td>'+
                    '<div align="center">'+
                         '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF"> ' +
                                '<tr>'+
                                    '<td class="js-drop-zone js-big-image" height="400" width="100%" bgcolor="#DDD" align="center" style="color:#FFF; font-size:12px; padding:0">Drop image here'+
                                    '</td>'+
                                '</tr>' +
                        '</table>'+
                    '</div>'+
                '</td>'+
            '</tr>' +

        '<tr>'+
            '<td> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background:#002349;">' +
                '<tr>' +
                    '<td style="border:none; padding:10px 15px">' +
                        '<div style="font-size:18px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">' +
                            '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                '<tr>' +   
                                  '<td class="js-left-agent" style="text-align:left; padding-right:5px;" width="290">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                       '<td align="left" class="js-property-addrdisplay" valign="middle" style="color: #FFF; padding: 5px 0;"></td>' +                                                 
                                       '</tr>' +
                                     '</table>' + 
                                   '</td>' +
                                    '<td width="40%" valign="middle" class="js-theme-modifier" modifier-type="text" style="color: #002B5E; text-align:right">'+
                                        '<div class="js-address-price" style="color: #FFFFFF; font-size: 18px; font-weight: 600; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>'+
                                    '</td>' +
                                '</tr>' +
                            '</table>' +
                        '</div>' +
                    '</td>' +
                '</tr>' +
            '</td>'+
        '</tr>' +

            '<tr style="border:0;background-color:#FFF">' +
                '<td style="border:0;padding: 10px 0 0;text-align: justify;bgcolor:#FFF;margin: 0 0 5px">' +
                    '<div align="center">' +
                        '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF">' +
                            '<td valign="top" width="99%">' +
                                '<div class="js-property-description" style="text-align: justify;color:#001F50; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:14px; margin:5px 10px 5px 5px; padding-top: 5px; padding-bottom: 5px;">'+
                                '</div>' +
                            '</td>' +
                        '</table>' +
                    '</div>' +
                '</td>' +
            '</tr>' +

        '<tr  style="border:0;background-color:#FFF">' +
            '<td style="border:0;margin: 0 0 5px;">' +
                '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFFFFF" style="background-color:#FFF">' +
                    '<tr>' +
                        '<td class="js-small-image" width="50" style="padding: 4px 2px 0 2px;">' +
                             '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                    '</td>' +
                                '</tr>' +
                              '</table>' +
                        '</td>' +
                       '<td class="js-small-image" width="50%" style="border:0;padding: 4px 3px 0 2px;">' +
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                     '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                     '</td>' +
                                '</tr>' +
                            '</table>' +
                        '</td>' +
                    '</tr>' +
                '</table>' +
            '</td>' +
        '</tr>' +

         '<tr style="border:0;background-color:#FFF">' +
            '<td style="border:0;margin: 0 0 5px;">' +
                '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFF" style="background-color:#FFF">' +
                    '<tr>' +
                        '<td class="js-small-image" width="50%" style="padding: 4px 2px 0 2px;">' +
                             '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                    '</td>' +
                                '</tr>' +
                             '</table>' +
                        '</td>' +
                         '<td class="js-small-image" width="50%" style="border:0;padding: 4px 3px 0 2px;">' +
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                '</tr>' +
                         '</table>' +
                        '</td>' +
                    '</tr>' +
                '</table>' +
            '</td>' +
        '</tr>' +

        '<tr style="border:0;background-color:#FFF">' +
            '<td style="border:0;margin: 0 0 5px;">' +
                 '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFF" style="background-color:#FFF">' +
                    '<tr>' +
                        '<td class="js-small-image" width="50%" style="padding: 4px 2px 0 2px;">' +
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                     '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                     '</td>' +
                                '</tr>' +
                            '</table>' +
                        '</td>' +
                        '<td class="js-small-image" width="50%" style="border:0;padding: 4px 3px 0 2px;">' +
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                     '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                     '</td>' +
                                '</tr>' +
                            '</table>' +
                        '</td>' +
                    '</tr>' +
                '</table>' +
             '</td>' +
        '</tr>' +

        '<tr style="padding-top: 2px;">'+
            '<td style="padding: 10px 0 0"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background-color:#002349;">' +
                '<tr>' +
                    '<td style="border:none; padding:10px 20px">' +
                        '<div style="font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">' +
                            '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                '<tr>' +   
                                  '<td class="js-left-agent" style="text-align:left; padding-right:5px" width="290">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                       '<td align="left" class="js-agent-photo" valign="middle" style=" padding: 5px 0;"></td>' +                             
                                        '<td align="left" valign="middle" width="auto" style="padding-left:6px;">' +
                                            '<div><a class="js-agent-name" target="_blank" style="font-size: 15px;text-decoration:none; font-weight: 600;color:#ffffff; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></a></div>'+

                                             '<div class="js-agent-title" style="font-size:14px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +

                                           
                                            '<div class="js-agent-phoneM" style="font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                            '<div class="js-agent-phoneO" style="font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +

                                             '<div class="js-agent-email" style=" font-size: 14px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                             '<div style="padding-top:2px;font-size:13px;">'+
                                             '<a class="js-website" href="" style="text-decoration:none;color:#FFFFFF;"></a>'+
                                             '</div>' +
                                        '</td>' +
                                       '</tr>' +
                                     '</table>' + 
                                   '</td>' +
                                    '<td width="40%" valign="middle" class="js-footer-logo js-theme-modifier" modifier-type="text" style="border:0;color: #002B5E; text-align:right">'+
                                    '</td>' +
                                '</tr>' +


                            '</table>' +
                        '</div>' +
                    '</td>' +
                '</tr>' +
            '</td>'+
        '</tr>' +


        '<tr>'+
            '<td valign="top">' +
                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFF" width="100%">' +  
                    '<tr class="js-footer2 js-footer-list" valign="middle" style="font-size:10px;text-align:center;color:#FFFFFF">' +

                    '</tr>' +
                '</table>' +
            '</td>' +
        '</tr>'+

    '</table>'
}