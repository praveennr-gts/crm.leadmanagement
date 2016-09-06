var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": false,
  "sections":[
   {//header
      "active":true,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"logo right"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"logo left"}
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
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"two agents"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"one agent"}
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
            "layouts": false,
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
        var me = generateBrochure;
        var listingData = generateBrochure.listingData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var agentData = (data != undefined) ? data : me.agentData;

        var reg1 = /<\/?[^>]+(>|$)/g ; //remove html tags
        main.find($(".js-property-description")).html(listingData.CommentsLong.replace(reg1, ""));
        
        // me.addAgentData(agentData);
        me.template.addAgentData(me, 0);

        //add logo
        me.companyLogo(me.agentData, ".js-header-logo", "white", "200",null);

        var details = main.find(".js-property-details");
        el = details.find(".address");
        (listingData.AddressDisplay != '' && listingData.AddressDisplay != null) ? el.text(listingData.AddressDisplay) : el.remove();
        el = details.find(".price");
        (listingData.Price != '' && listingData.Price != null) ? el.text("Price: " + listingData.Price) : el.remove();
        el = details.find(".mls");
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS#: " + listingData.IdMLS) : el.remove();
        el = details.find(".bedrooms");
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text("Bedrooms: " + listingData.Bedroom) : el.remove();
        el = details.find(".baths");
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text("Baths: " + listingData.BathsCombined) : el.remove();
        el = details.find(".exterior");
        (listingData.LotSizeDisplay != '' && listingData.LotSizeDisplay != null) ? el.text("Land Area: " + listingData.LotSizeDisplay + " Acres") : el.remove();
        el = details.find(".interior");
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null) ? el.text("Living Area: " + listingData.SqFeetInteriorDisplay + ' Sq Ft.') : el.remove();
        el = details.find(".built");
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text("Year Built: " + listingData.BuiltYear) : el.remove(); 
        el = main.find(".js-more");
        (listingData.SeoURL != '' && listingData.SeoURL != null) ? el.find('a').attr("href", listingData.SeoURL) : el.remove();
        
     
        if (agentData.IdWebsite == 525) {
           main.find($(".js-header-title")).css("color","#888");
           main.find($(".js-theme-modifier")).css("color","#000");
           main.find($(".js-website")).css("color","#000");
         }
         else{
          main.find($(".js-theme-modifier")).css("color","#FFF");
         }


        if (agentData.IdWebsite == 479) {
        html = '<td>'+
                '<table width="600" align="center" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D"><tr>'+
                '<td valign="center" style="padding:10px 0px;text-align:center"><img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/listsir.png" width="200">'+
                '</td>'+
                '</tr><tr>'+
                  '<td style="font-size: 9px;color: #ffffff;text-align:center">'+
                  '<div>KAHALA OFFICE:42&nbsp;|&nbsp;|&nbsp;Waialae Avenue Suite 100&nbsp;|&nbsp;Honolulu. HI 96816&nbsp;| t 808.735.2411&nbsp;| f808.739.4411&nbsp;|&nbsp; <a href="www.listsothebysrealty.com" style="color:#ffffff;text-decoration:none">www.listsothebysrealty.com</a></div>'+
                  '</td></tr><tr><td align="center" style="font-size: 9px;color: #ffffff; padding: 5px 4px;word-break: break-word;">'+
                 '<div>Each Office is independently Owned and Operated.the above information was gathered from sources deemed releable but is not guaranted by LIST Sotheby&#39;s International Realty ot its agents. All square footage is approximate and may not match tax office records.</div></td></tr><tr><td>&nbsp;</td></tr></table></td>';

        el = main.find(".js-footer-list");
        el.replaceWith(html);
    };

   },
   addAgentData : function (generateBrochure, layout) {
      var me = generateBrochure;
      var main = $(".js-main-table:visible");

      //TODO: rdumitrescu review and refactor
      console.log(me.agentDataCustom.length+"kljvg"+layout);
      if (me.agentDataCustom.length > 1 && layout == 0){
     
        generateAgentData(main.find(".js-left-agent"), me.agentDataCustom[0]);
        generateAgentData(main.find(".js-right-agent"), me.agentDataCustom[1]);
        if ($(".js-activate-suboption[layout='0'][element='agent']").attr("active") != undefined){
          main.find(".js-right-agent").css("visibility", "visible").removeClass("js-hidden-empty");
        };
        $(".js-activate-suboption[element='agent']").parent().show();
        $(".js-not-available").remove();
      } else {
        var agentData = (me.agentDataCustom != '' && layout == 0) ? me.agentDataCustom[0] : me.agentData;
        generateAgentData(main.find($(".js-left-agent")), agentData);
        main.find(".js-right-agent").css("visibility", "hidden").addClass("js-hidden-empty");
        $(".js-activate-suboption[element='agent']").parent().hide();
        $(".js-not-available").remove();
        $($(".js-activate-suboption[element='agent']")[0]).parent().before('<li class="js-not-available" style="text-transform:lowercase">not available</li>');
      };

      function generateAgentData(mainEl, data){
        // el = mainEl.find(".photo");
        // (data.AgentPhoto != '' && data.AgentPhoto != null) ? el.empty().attr("width", 100).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find($(".js-agent-photo"));
        el.empty();
        if (data.AgentPhoto != '') {
            el.html("<img src='" + me.generateImage(60, 90, data.AgentPhoto) + "'/>");
        } 
        el = mainEl.find(".js-agent-name");
       el.empty();
        if (data.AgentName != '' && el != undefined && data.AgentName != null) {
            var url = (data.AgentUrl != '') ? data.AgentUrl : '#';
            el.append(data.AgentName);
            el.attr("href", url);
        };

        el = mainEl.find(".js-agent-title");
        (data.AgentTitle != '' && data.AgentTitle != null) ? el.text(data.AgentTitle) : el.empty();
        el = mainEl.find(".js-agent-email");
        (data.AgentEmail != '' && data.AgentEmail != null) ? el.text(data.AgentEmail) : el.empty();

        el = mainEl.find($(".js-agent-phoneM"));
        el.empty();
        if (data.AgentPhonePrimary != '' && el != undefined && data.AgentPhonePrimary != null) {
            el.append('M: ' + data.AgentPhonePrimary);
        };

        el = mainEl.find($(".js-agent-phoneO"));
        el.empty();
        if (data.AgentPhoneOffice != '' && el != undefined && data.AgentPhoneOffice != null) {
            el.append('O: ' + data.AgentPhoneOffice);
        };

      

      //add website
     el = mainEl.find(".js-website");
        el.empty();
        (data.AgentUrl != '' && el != undefined && data.AgentUrl != null)? el.append(data.AgentUrl).attr("href",data.AgentUrl): el.remove(); 


      };

      

      // me.companyLogo(me.agentData, ".js-header-logo", "white");
   },
   changeHeaderLayout : function (layout, documentType) {
        var title = $(".js-header-title:visible"),
            logo = $(".js-header-logo:visible");
          console.clear();
          console.log('layout',layout);
        switch (layout) {
            case "0":
                logo.before(title);
                logo.attr("align", "right");
                title.attr("align", "left");
                break;
            case "1":
                title.before(logo);
                logo.attr("align", "left");
                title.attr("align", "right");
                break;
        }
   },
   changeAgentLayout : function (layout, documentType) {
        var photo = $(".js-agent-photo:visible");
        var details = $(".js-agent-details:visible");
        var right = $(".js-right-agent");
        var left = $(".js-left-agent");

        switch (layout) {
            case "0":
                photo.before(details);
                right.css("visibility", "visible").removeClass("js-hidden-empty");
                break;
            case "1":
                details.before(photo);
                right.css("visibility", "hidden").addClass("js-hidden-empty");
                break;
        }
   },
   "html": '<table class="js-main-table main-table" align="center" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' + 
      '<tr>'+
        '<td>'+ 
          '<table class="js-main-container js-theme-modifier" align="center" bgcolor="#FFFFFF" border="0" cellspacing="0" cellpadding="0" width="600" style="background-color:#FFFFFF">'+
              '<tr >'+
                '<td valign="top">' +
                    '<table class="js-theme-modifier" modifier-type="background" border="0" cellpadding="0" cellspacing="0" width="100%" style="background-color:#002349">' +
                      '<tr>' +
                        '<td width="50%" class="js-header-title" align="left" style="border:none;margin:0; padding:10px; font-family: times new roman,times,serif; font-size: 20px; color:#FFF;">' +
                            '<div style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:22px;">PRICE REDUCTION</div>' +
                            '<div style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #888; font-size: 15px;">Shown by Appointment Only</div>' +
                        '</td>' + 
                        '<td width="50%" class="js-header-logo" style="border:none;margin: 0; padding: 10px;" align="right">' +
                        '</td>' +
                      '</tr>' +
                    '</table>' +
                '</td>' +
              '</tr>' +
              '<tr class="js-images">'+
                '<td width="100%" valign="top">'+
                  '<table border="0" cellpadding="0" cellspacing="0" width="100%"> '+
                    '<tr>'+
                      '<td class="js-drop-zone js-big-image" height="400" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; padding:0">Drop image here</td>'+
                    '</tr>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
              '<tr>'+ //text
                '<td align="center" valign="top">'+
                  '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%"> '+
                    '<tr>'+
                      '<td valign="top" style="border: 1px solid #EEE;">'+
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%"> '+
                          '<tr>'+
                            '<td valign="top" style="padding:10px 10px 5px;color: #000;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" width="100%" class="js-property-details"> '+
                                '<tr>'+
                                  '<td style="padding-bottom:5px">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                        '<td align="left" class="address" width="60%" valign="top" style="font-weight: 600; font-size: 15px; color: #002349; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></td>' +
                                        '<td align="right" class="price" width="40%" valign="top" style="font-weight: 600; font-size: 15px; color: #002349; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></td>' +
                                      '</tr>'+
                                    '</table>'+
                                  '</td>'+
                                '</tr>'+
                                '<tr>'+
                                  '<td style="padding-bottom:5px">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                        '<td align="left" width="50%" valign="top">' +
                                          '<div class="mls" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="bedrooms" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="baths" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                        '<td align="right" width="50%" valign="top">' +
                                          '<div class="exterior" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="interior" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                          '<div class="built" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                      '</tr>'+
                                    '</table>'+
                                  '</td>'+
                                '</tr>'+
                              '</table>'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td  align="center" class="js-property-description" style="padding:10px 10px 5px; text-align: justify; color: #000; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></td>' +
                          '</tr>'+
                          '<tr class="js-more">'+
                            '<td align="center" style="padding:5px 0 15px">' + 
                              '<table class="js-theme-modifier" modifier-type="background" bgcolor="#002349" border="0" cellspacing="0" cellspacing="0" style="background-color: #002349">' +
                                '<tr>'+
                                  '<td style="padding:5px 10px 5px 10px;"><a target="_blank" style="text-decoration:none; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#FFF;">View more info</a></td>'+
                                '</tr>' + 
                              '</table>' +
                            '</td>'+
                          '</tr>' +
                        '</table>'+
                      '</td>'+
                    '</tr>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
              '<tr>' + //agents
                '<td align="center" valign="top" style="padding: 10px;">' +
                  '<table align="center" border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                    '<tr>' +
                      '<td class="js-left-agent"  width="45%" valign="top">' +
                        '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                          '<tr>' +
                            '<td align="left" class="js-agent-photo" valign="top" width="80"></td>' +
                            '<td  align="left" valign="top" style="font-size: 11px;padding-left: 5px;">' +
                                '<div><a class="js-agent-name" target="_blank" style="font-size: 17px; font-weight: 600; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;text-decoration:none;"></a></div>' +
                                '<div class="js-agent-title" style=" font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;"></div>' +
                                '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;"></div>' +
                                '<div class="js-agent-phoneO" style="font-family:&#39;Arial&#39;,&#39;sans-serif&#39;;color: #000;"></div>'+
                                '<div class="js-agent-email" style="text-decoration:none;word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;"></div>' +
                                '<div>'+
                                '<a class="js-website" href="" style="text-decoration:none;color:#000;word-break: break-all;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                '</a>'+
                                '</div>' +                                
                            '</td>' +
                          '</tr>' +
                        '</table>' + 
                      '</td>' + 
                      '<td class="js-right-agent" width="45%" valign="top">'+
                        '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                          '<tr>' +
                            '<td align="right" valign="top" style="font-size: 11px;padding-right: 5px;">' +
                                '<div><a class="js-agent-name" target="_blank" style="font-size: 17px; font-weight: 600; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;text-decoration:none;"></a></div>' +
                                '<div class="js-agent-title" style=" font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;"></div>' +
                                '<div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;"></div>' +
                                '<div class="js-agent-phoneO" style="font-family:&#39;Arial&#39;,&#39;sans-serif&#39;;color: #000;"></div>'+
                                '<div class="js-agent-email" style="text-decoration:none;word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color: #000;"></div>' +
                                '<div>'+
                                '<a class="js-website" href="" style="text-decoration:none;color:#000;word-break: break-all;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                '</a>'+
                                '</div>' +
                            '</td>' +
                            '<td align="right" class="js-agent-photo" valign="top" width="80"></td>' +
                          '</tr>' +
                        '</table>' + 
                      '</td>' +
                    '</tr>' +
                  '</table>' +
                '</td>' +
              '</tr>' +
              '<tr>'+
                '<td align="center" class="js-footer-list" style="padding: 10px 0 0" valign="top">'+
                  '<table align="center" class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600">'+
                    '<tr>' + 
                      '<td style="border:none; padding:10px 0px">' + 
                        '<div style="font-size:15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">'+
                          '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                            '<tr>' +
                              '<td valign="top" class="js-footer" style="padding: 5px 0; text-align:center">'+
                                '<div style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:11px; color:#FFF;"></div>' +
                              '</td>' +
                            '</tr>' +
                          '</table>'+
                        '</div>' +
                      '</td>' + 
                    '</tr>'+
                 '</table>'+
                '</td>'+
              '</tr>'+
          '</table>' +
        '</td>'+
      '</tr>'+
    '</table>'
}