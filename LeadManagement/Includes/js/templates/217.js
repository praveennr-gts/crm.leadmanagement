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
            "layouts":false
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
        var listingData = generateBrochure.listingData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;

        var reg1 = /<\/?[^>]+(>|$)/g ; //empty html tags
        main.find($(".js-property-description")).html(listingData.CommentsLong.replace(reg1, ""));

        el = main.find(".address");
        el.empty();
        (listingData.AddressDisplay != '' && listingData.AddressDisplay != null) ? el.text(listingData.AddressDisplay) : el.remove();

        el = main.find(".price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ?  el.text(listingData.Price.replace(/\s/g, '').trim() ): el.remove();
        
        el = main.find(".mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS#: " + listingData.IdMLS) : el.remove();
        
        el = main.find(".bedrooms");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text("Bedrooms: " + listingData.Bedroom) : el.remove();
        
        el = main.find(".baths");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text("Bathrooms: " + listingData.BathsCombined) : el.remove();
        
        el = main.find(".built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text("Year Built: " + listingData.BuiltYear) : el.remove(); 
        
        el = main.find(".sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay+" sq.ft"): el.remove(); 

        el = main.find(".js-agent-offcaddr");
        el.empty();
        (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null)? el.text(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, "")): el.remove(); 

        el = main.find(".js-agent-offcname");
        el.empty();
        (listingData.AdvertiserName != '' && listingData.AdvertiserName != null)? el.text(listingData.AdvertiserName): el.remove(); 
                        
         var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".js-agent-website");
        el.empty();
        (me.agentData.WebsiteURL != '' && el != undefined && me.agentData.WebsiteURL != null)? el.append(me.agentData.WebsiteURL).attr("href", 'http://' + me.agentData.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);


        //me.addAgentData(agentData);
        me.template.addAgentData(me, 0);
        me.companyLogo(me.agentData, ".js-header-logo", "black");
        main.find($(".js-header-logo img").attr("style", "width:155px"));
        
   },
  addAgentData : function (generateBrochure, layout) {
      var me = generateBrochure;
      var main = $(".js-main-table:visible");

      //TODO: rdumitrescu review and refactor
     // console.log(me.agentDataCustom.length+"kljvg"+layout);
      if (me.agentDataCustom.length > 1 && layout == 0){
       // console.log( JSON.stringify(me.agentDataCustom[0]));
       // console.log( JSON.stringify(me.agentDataCustom[1]));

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
        $($(".js-activate-suboption[element='agent']")[0]).parent().before('<li class="js-not-available" style="text-transform:lowercase">not available</li>');
      };

      function generateAgentData(mainEl, data){
        el = mainEl.find(".photo");
        (data.AgentPhoto != '' && data.AgentPhoto != null) ? el.empty().attr("width", 100).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find($(".js-agent-photo"));
        el.empty();
        if (data.AgentPhoto != '') {
            el.html("<img src='" + me.generateImage(100, 140, data.AgentPhoto) + "'/>");
        } else {
            el.remove();
        };
        el = mainEl.find(".js-agent-name");
        (data.AgentName != '' && data.AgentName != null) ? el.text(data.AgentName) : el.empty();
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

        el = main.find($(".js-agent-address"));
        el.empty();
        if (data.AgentAddressHTML != '' && el != undefined && data.AgentAddressHTML != null) {
            el.append(data.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };

        //add website
        // el = main.find(".js-agent-website");
        // el.empty();
        //   (data.AgentUrl != '' && el != undefined && data.AgentUrl != null)? el.append(data.AgentUrl).attr("href",data.AgentUrl): el.remove(); 
      };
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
   "html":'<table class="main-table js-main-table" cellpadding="0" cellspacing="0" border="0" width="600" align="center" bgcolor="#FFFFFF" style="background:#FFFFFF;font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;">'+
  '<tbody>'+
    '<tr>'+
      '<td>'+
        '<table cellpadding="0" cellspacing="0" border="0" width="600" bgcolor="#fffffff" style="background-color:#ffffff;">'+
          '<tbody>'+
            '<tr>'+
              '<td width="100%" bgcolor="#501e2f" style="background-color:#501e2f;padding: 10px 17px;">'+
                '<table cellpadding="0" cellspacing="0" border="0" width="100%">'+
                  '<tbody>'+
                  '<tr>'+
                  '<td>'+
                    '<span style="color:#fbecd6; font-size: 36px; font-family: Georgia, Times, serif;">Just Listed'+
                    '</span><br>'+
                    '<span style="color:#ffffff; font-size: 14px; font-family: Georgia, Times, serif;">Optional text here. If you don&#39;t wish to include additional text, just delete this.</span>'+
                    '</td>'+
                    '</tr>'+
                    '</tbody>'+
                    '</table>'+
                '</td>'+
            '</tr>'+
            '<tr>'+
              '<td style="padding:3px 0px">'+
                '<table width="600" cellpadding="0" cellspacing="0" border="0">'+
                  '<tbody>'+
                    '<tr>'+
                      '<td style="padding-right:3px" width="400">'+
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                          '<tbody>'+
                            '<tr>'+
                              '<td class="js-drop-zone js-big-image" width="100%" bgcolor="#DDD" height="278" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;height:278px;display: block;">Drop Image here</td>' +
                            '</tr>'+
                          '</tbody>'+
                        '</table>'+
                      '</td>'+
                      '<td width="200" bgcolor="#fbecd6" style="">'+
                      '<table width="100%"  cellpadding="0" cellspacing="0" border="0" >'+
                      '<tbody>'+
                        '<tr>'+
                      '<td class="js-header-logo" style="background-color:#fbecd6; text-align:center;" valign="middle" width="155" height="75"></td>'+
                      '</tr>'+
                      '</tbody>'+
                      '</table>'+
                      '</td>'+
                    '</tr>'+
                  '</tbody>'+
                '</table>'+
              '</td>'+
            '</tr>'+
            '<tr>'+
              '<td class="address" width="100%" valign="middle" style="background-color:#501e2f; vertical-align:middle;font-family: Georgia, Times, serif; padding:12px 20px 12px 20px;font-size: 16px;color: #fbecd6;">'+
              '</td>'+
            '</tr>'+
            '<tr>'+
              '<td style="padding-top:3px;">'+
                '<table width="600" cellpadding="0" cellspacing="0" border="0">'+
                  '<tbody>'+
                    '<tr>'+
                      '<td width="397" valign="top" style="background-color:#E7E7E7;vertical-align:top;">'+
                      '<table width="397" cellpadding="0" cellspacing="0" border="0" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;font-size:13px;">'+
                          '<tbody>'+
                            '<tr>'+
                              '<td style="line-height:20px;padding: 8px 8px 0px 13px;"><p class="js-property-description" style="font-size:13px;">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td class="bedrooms" style="font-weight:bold;padding-left: 13px;padding-top:13px;">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td class="baths"  style="font-weight:bold;padding-left: 13px;">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td class="sqft"  style="font-weight:bold;padding-left: 13px;">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td class="built"  style="font-weight:bold;padding-left: 13px;">'+
                            '</td>'+
                          '</tr>'+
                             '<tr>'+
                            '<td style="padding-left: 13px;padding-top:13px"><span style="font-size:10px;">OFFERED AT:</span><br /><br><span class="price" style="font-size:20px; color:#501e2f;"></span>'+
                          '</td>'+
                        '</tr>'+
                        '<tr>'+
                          '<td style="font-size:10px;padding-left: 13px;padding-top:6px" class="mls">'+
                          '</td>'+
                        '</tr>'+ 
                          '</tbody>'+
                      '</table>'+
                      '</td>'+
                      '<td width="3" height="10">'+
                        '<img style="display:block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" border="0" width="3" height="10">'+
                      '</td>'+
                      '<td valign="top" width="200">'+
                        '<table width="200" cellpadding="0" cellspacing="0" border="0">'+
                          '<tbody>'+
                            '<tr>'+
                              '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="150" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                            '</tr>'+                            
                        '<tr>'+
                          '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="150" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                        '</tr>'+
                        '<tr>'+
                        '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="150" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                      '</tr>'+
                      '</tbody>'+
                    '</table>'+
                  '</td>'+
                  '</tr>'+
              '</tbody>'+
          '</table>'+
      '</td>'+
      '</tr>'+
      '<tr>'+
    '<td width="100%" height="3" style="line-height:3px; font-size:3px;">&nbsp;'+
      '</td>'+
      '</tr>'+
      '<tr>'+
    '<td width="300" style="padding:15px 0 15px 20px;">'+
          '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
            '<tbody>'+
              '<tr>'+
                '<td valign="top" style="vertical-align:top;">'+
                  '<table class="js-left-agent" border="0" cellpadding="0" cellspacing="0">' +
                    '<tr>' +
                      '<td height="120" style="height:120px" valign="top" class="js-agent-photo"></td>' +
                      '<td width="100%" valign="top" style="vertical-align:top; padding-left:10px;">' +
                          '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="color:#ffffff">' +
                             '<tr>' +
                                '<td style="color:#501e2f; font-size: 12px; line-height: 1.25; font-family: Arial, Helvetica, sans-serif;" class="js-agent-name">' +

                                '</td>' +
                             '</tr>' +
                             '<tr>' +
                                '<td style="color:#000000; font-size: 10px; line-height: 1.3; font-family: Arial, Helvetica, sans-serif;">' +
                                   '<span class="js-agent-title"></span><br>' +
                                   '<span class="js-agent-phoneM"></span><br>' +
                                   '<span class="js-agent-phoneO"></span><br>' +
                                   '<span class="js-agent-offcname"></span><br>' +
                                   '<span class="js-agent-offcaddr"></span><br>' +
                                   '<span class="js-agent-email"></span><br>' +
                                   '<span class="js-agent-website"></span><br>' +
                                '</td>' +
                             '</tr>' +
                             '<tr>' +
                                  '<td style="color:#000000;padding-top: 5px;font-size: 10px;line-height: 1.3; font-family: Arial, Helvetica, sans-serif;">' +
                                    '<a href="#" class="fburl" target="_blank">'+
                                     '<img style="border: none; color: #000000;" src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" alt="Visit me on Facebook" width="20" height="20" border="0" />'+
                                     '</a>'+
                                     '<img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="6" height="1" />'+
                                     '<a href="#" class="twitterurl" target="_blank">'+
                                     '<img style="border: none; color: #000000;" src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" alt="Visit me on Twitter" width="20" height="20" border="0" />'+
                                     '</a>'+
                                     '<img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="6" height="1" />'+
                                     '<a href="#" class="instaurl" target="_blank">'+
                                     '<img style="border: none; color: #000000;" src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" alt="Visit me on Instagram" width="20" height="20" border="0" />'+
                                     '</a>'+
                                  '</td>' +
                               '</tr>' +
                          '</table>' +
                      '</td>' +

                    '</tr>'+
                  '</table>'+
                '</td>'+
                '<td width="300" valign="top" style="vertical-align:top; padding-left:10px;">'+
                  '<table class="js-right-agent" border="0" cellpadding="0" cellspacing="0">' +
                      '<tr>' +
                        '<td height="120" valign="top" class="js-agent-photo"></td>' +
                        '<td width="100%" valign="top" style="vertical-align:top; padding-left:10px;">' +
                            '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="color:#ffffff">' +
                               '<tr>' +
                                  '<td style="color:#501e2f; font-size: 12px; line-height: 1.25; font-family: Arial, Helvetica, sans-serif;" class="js-agent-name">' +

                                  '</td>' +
                               '</tr>' +
                               '<tr>' +
                                  '<td style="color:#000000; font-size: 10px; line-height: 1.3; font-family: Arial, Helvetica, sans-serif;">' +
                                     '<span class="js-agent-title"></span><br>' +
                                     '<span class="js-agent-phoneM"></span><br>' +
                                     '<span class="js-agent-phoneO"></span><br>' +
                                     '<span class="js-agent-offcname"></span><br>' +
                                     '<span class="js-agent-offcaddr"></span><br>' +
                                     '<span class="js-agent-email"></span><br>' +
                                     '<span class="js-agent-website"></span><br>' +
                                  '</td>' +
                               '</tr>' +
                               '<tr>' +
                                  '<td style="color:#000000;padding-top: 5px;font-size: 10px; line-height: 1.3; font-family: Arial, Helvetica, sans-serif;">' +
                                  '<span><a href="#"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;"></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Twitter" /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Instagram" /></a></span>' +
                                  '</td>' +
                               '</tr>' +
                            '</table>' +
                        '</td>' +
                      '</tr>'+
                  '</table>'+ 
                '</td>'+
              '</tr>'+
            '</tbody>'+
          '</table>'+
        '</td>'+
        '</tr>'+
        '<tr>'+
        '<td width="100%" height="15" bgcolor="#501e2f" style="background-color:#501e2f; line-height:15px; font-size:15px;">&nbsp;'+
        '</td>'+
       '</tr>'+
        '</tbody>'+
          '</table>'+
          '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
            '<tbody>'+
              '<tr>'+
                '<td width="100%" height="15" style="line-height:15px; font-size:15px;">&nbsp;'+
                '</td>'+
              '</tr>'+
              '<tr>'+
                '<td>'+
                  '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                    '<tbody>'+
                      '<tr>'+
                        '<td height="25" width="108"><img border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" style="display:block;" width="108" />'+
                        '</td>'+
                        '<td height="25" style="border-right:1px solid #cdcdcd;" width="95"><a  track-click="false" href="https://www.facebook.com/sharer/sharer.php?u={CampaignPublicAccessUrl}" style="color: #444444;" target="_blank"><img alt="Facebook Share" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[ed300ca2-8851-4ed1-9086-33288d231931]facebook.jpg" style="display:block;" width="95" /></a>'+
                        '</td>'+
                        '<td height="25" style="border-right:1px solid #cdcdcd;" width="91"><a  track-click="false" href="https://twitter.com/home?status={CampaignPublicAccessUrl}" style="color: #444444;" target="_blank"><img alt="Tweet" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[14933b21-0859-437f-8601-aea5c2091493]twitter.jpg" style="display:block;" width="91" /> </a>'+
                        '</td>'+
                        '<td height="25" style="border-right:1px solid #cdcdcd;" width="89"><a  track-click="false" href="https://www.linkedin.com/shareArticle?mini=true&url={CampaignPublicAccessUrl}" style="color: #444444;" target="_blank"><img alt="Linkedin Share" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[b52fa68c-2f2e-4559-8a91-fc88fb5cc972]linkedin.jpg" style="display:block;" width="89" /> </a>'+
                        '</td>'+
                        '<td height="25" width="105"><a track-click="false" href="mailto:?&subject=&body={CampaignPublicAccessUrl}" style="color: #444444;"><img alt="Forward" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[95a3a4f4-3e27-426f-8b51-b4ff42749083]mail.jpg" style="display:block;" width="105" /> </a>'+
                        '</td>'+
                        '<td height="25" width="109"><img border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" style="display:block;" width="109" />'+
                        '</td>'+
                      '</tr>'+
                    '</tbody>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
              '<tr>'+
                '<td width="100%" height="10" style="line-height:10px; font-size:10px;">&nbsp;'+
                '</td>'+
              '</tr>'+
            '</tbody>'+
          '</table>'+
      '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
        '<tbody>'+
          '<tr>'+
            '<td height="10"></td>'+
          '</tr>'+
          '<tr>'+
            '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align:center;" class="js-agent-address">'+
            '</td>'+
          '</tr>'+
        '<tr>'+
          '<td height="2"></td>'+
        '</tr>'+
        '<tr>'+
          '<td width="100%" style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif;"  class="js-footer2">'+
          '</td>'+
        '</tr>'+
        '<tr>'+
          '<td height="15"></td>'+
        '</tr>'+
      '</tbody>'+
    '</table>'+
    '</td>'+
     '</tr>'+
  '</tbody>'+
'</table>'
}