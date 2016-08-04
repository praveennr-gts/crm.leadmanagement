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
            "title":"content",
            "layouts":false,
               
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

        //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
           // me.flyerContent.propertyDetail = data;
            //main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
           main.find($(".js-property-description")).html(me.limitWords(data, 80));
        };

        el = main.find(".js-property-addrdisp");
        el.empty();
        (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.text(listingData.AddrDisplay) : el.empty();
        
        el = main.find(".js-property-addrcity");
        el.empty();
        (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.text(listingData.AddrCity) : el.empty();

        el = main.find(".js-property-addrstateabbr");
        el.empty();
        (listingData.AddrStateAbbr != '' && listingData.AddrStateAbbr != null) ? el.text(listingData.AddrStateAbbr) : el.empty();       
        
        el = main.find($(".js-agent-title"));
        el.empty();
        if (agentData.AgentTitle != '' && el != undefined && agentData.AgentTitle != null) {
            el.append(agentData.AgentTitle);
        };

        el = main.find($(".js-agent-phoneM")); 
        el.empty();
        if (agentData.AgentPhonePrimary != '' && el != undefined && agentData.AgentPhonePrimary != null) {
            el.append('M:' + agentData.AgentPhonePrimary);
        };

        el = main.find($(".js-agent-phoneO"));
        el.empty();
        if (agentData.AgentPhoneOffice != '' && el != undefined && agentData.AgentPhoneOffice != null) {
            el.append('O:' + agentData.AgentPhoneOffice);
        };
                
         var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".website");
        el.empty();
        (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);


        el = main.find(".js-agent-offcaddr");
        el.empty();
        (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null)? el.text(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, "")): el.remove(); 
        
        el = main.find(".js-agent-offcname");
        el.empty();
        (listingData.AdvertiserName != '' && listingData.AdvertiserName != null)? el.text(listingData.AdvertiserName): el.remove(); 

        el = main.find($(".js-agent-address"));
        el.empty();
        if (agentData.AgentAddressHTML != '' && el != undefined && agentData.AgentAddressHTML != null) {
            el.append(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };
        el = main.find(".js-property-addrzip");
        el.empty();
        (listingData.AddrZip != '' && listingData.AddrZip != null) ? el.text(listingData.AddrZip) : el.empty();

        el = main.find(".js-property-price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text( listingData.Price) : el.empty();
        
        el = main.find(".js-property-mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text(' MLS '+ listingData.IdMLS) : el.empty();
        
        el = main.find(".js-property-bedroom");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text( listingData.Bedroom) : el.empty();
        
        el = main.find(".js-property-bathroom");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text( listingData.BathsCombined) : el.empty();
        
        el = main.find(".js-property-built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text( listingData.BuiltYear) : el.empty(); 
        
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay): el.text("0"); 
        
    
        el = main.find(".js-property-openhousetime");
        el.empty();
        var date1="",date2="",time1="";
       
        if(listingData.OpenHouseTime != '' && listingData.OpenHouseTime != null)
          {
            time1 = ""+listingData.OpenHouseTime;
          }
        if(time1 != '')   
        el.text(time1);

        el = main.find(".js-property-openhousedate");
        el.empty();
        var date1="",date2="",time1="";
        var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        if(listingData.OpenHouseDate != '' && listingData.OpenHouseDate != null)
          {
            date1 = listingData.OpenHouseDate;
            var date1_split = date1.split("/");
            date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1]+","+date1_split[2];
          }

        if(date1 != '')   
        el.text(date1);
        
         var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".js-agent-website");
        el.empty();
        (me.agentData.WebsiteURL != '' && el != undefined && me.agentData.WebsiteURL != null)? el.append(me.agentData.WebsiteURL).attr("href", 'http://' + me.agentData.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);

        me.companyLogo(me.agentData, ".js-header-logo", "black");
        main.find($(".js-header-logo img").attr("style", "width:200px"));

        me.template.addAgentData(me, 0);
        me.addAgentData(agentData);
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
       
        el = mainEl.find(".js-agent-email");
        el.empty();
         if (data.AgentEmail != '' && el != undefined && data.AgentEmail != null)    
        {
           el.append('email: ' + data.AgentEmail);
        }
        //add website
        
      };
      me.companyLogo(me.agentData, ".js-header-logo", "black","200");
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
  "html":'<table class="js-main-table main-table" align="center" bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="100%">' +
    '<tbody>'+
        '<tr>'+
            '<td>'+
                '<table class="js-main-container" align="center" bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="600">'+
                    '<tbody>'+
                        '<tr>'+
                            '<td>'+
                                '<table border="0" cellpadding="0" cellspacing="0" width="600">'+
                                    '<tbody>'+
                                        '<tr>'+
                                            '<td valign="top">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td bgcolor="#6d6e70" style="vertical-align:bottom; background-color:#6d6e70; color:#ffffff; font-size: 14px; font-family: Arial, Helvetica, sans-serif;padding:30px 10px 20px 10px;" valign="bottom" width="400">'+
                                                                '<p style="text-align:center;line-height: 1.25 !important;"><span style="font-size:28px;text-transform: uppercase;">Just Listed!</span><br /><span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrdisp"></span> | <span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrcity"></span>, <span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrstateabbr"></span> <span style="font-size:13px;text-transform: uppercase;border:none;color:#dfdfdf;" class="js-property-addrzip"></span><br /><span style="font-size:18px;line-height: 1.25 !important;"><strong><span class="js-property-price"></span></strong></span></p>'+
                                                            '</td>'+
                                                            '<td height="100" style="vertical-align:middle;" valign="middle" width="200"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[568a0a59-d09a-4a19-954c-b8f650a14949]lux-logo.jpg" alt="" width="200" border="0"></td>'+
                                                        '</tr>'+
                                                    '</tbody>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td valign="top">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td style="vertical-align:top;padding-top:4px;" valign="top" width="400">'+
                                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                    '<tbody>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-big-image" width="400" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; height:279px;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td style="color:#666666; font-size: 13px; font-family: Arial, Helvetica, sans-serif; padding:15px 10px 0 30px;" width="100%"><p><span style="font-size:14px;line-height: 1.35em;"><span style="background-color:rgb(255, 255, 255); font-family:arial; font-size:12px"><span class="js-property-description"></span></span></span></p><strong><p>Bedrooms: <span class="js-property-bedroom"></span><br />Bathrooms: <span class="js-property-bathroom"></span><br /> <span class="js-property-sqft"></span> Sq. Ft.<br />Year Built: <span class="js-property-built"></span></p></strong>'+
                                                                            '</td>'+
                                                                        '</tr>'+
                                                                    '</tbody>'+
                                                                '</table>'+
                                                            '</td>'+
                                                            '<td valign="top" width="3"><img border="0" height="10" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" style="display:block;" width="3" />'+
                                                            '</td>'+
                                                            '<td style="vertical-align:top;padding-top:4px;padding-left:1px">'+
                                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                    '<tbody>'+
                                                                        '<tr>'+
                                                                            '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:4px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                        '</tr>'+
                                                                       
                                                                        '<tr>'+
                                                                            '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:4px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                        '</tr>'+
                                                                        
                                                                        '<tr>'+
                                                                            '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:4px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                                                        '</tr>'+
                                                                       
                                                                        '<tr>'+
                                                                           '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:3px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="118" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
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
                                          '<td>'+
                                            '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                              '<tbody>'+
                                                  '<tr>'+
                                                    '<td style="padding:20px 30px 20px 30px;" width="400">'+
                                                        '<table width="100%" cellpadding="0" cellspacing="0" border="0">' +
                                                          '<tr>' +
                                                            '<td>'+
                                                              '<table class="js-left-agent" border="0" cellpadding="0" cellspacing="0">' +
                                                                '<tr>' +
                                                                  '<td height="120" style="height:120px" valign="top" class="js-agent-photo"></td>' +
                                                                  '<td width="100%" valign="top" style="vertical-align:top; padding-left:10px;">' +
                                                                      '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="color:#ffffff">' +
                                                                         '<tr>' +
                                                                            
                                                                            '<td style="color:#000000; font-size: 10px; line-height: 1.3; font-family: Arial, Helvetica, sans-serif;">' +
                                                                           
                                                                              '<span style="color:#501e2f; font-size: 12px; line-height: 1.25; font-family: Arial, Helvetica, sans-serif;padding-top:10px;" class="js-agent-name"></span><br>' +
                                                                             
                                                                               '<span class="js-agent-title"></span><br>' +
                                                                               '<span class="js-agent-phoneM"></span><br>' +
                                                                               '<span class="js-agent-phoneO"></span><br>' +
                                                                              '<span class="js-agent-offcname"></span><br>' +
                                                                              '<span class="js-agent-offcaddr"></span><br>' +
                                                                               '<span class="js-agent-email"></span><br>' +
                                                                               '<span class="js-agent-website"></span><br>' +
                                                                            '</p>' +
                                                                               '<p>' + 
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
                                                                               '</p>' +
                                                                            '</td>' +
                                                                         '</tr>' +
                                                                      '</table>' +
                                                                  '</td>' +

                                                                '</tr>'+
                                                              '</table>'+ 
                                                              '<table class="js-right-agent" border="0" cellpadding="0" cellspacing="0">' +
                                                                '<tr>' +
                                                                  '<td height="120" valign="top" class="js-agent-photo" style="padding-top:10px"></td>' +
                                                                  '<td width="100%" valign="top" style="vertical-align:top; padding-left:10px;">' +
                                                                      '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="color:#ffffff">' +
                                                                         '<tr>' +
                                                                            
                                                                            '<td style="color:#000000; font-size: 10px; line-height: 1.3; font-family: Arial, Helvetica, sans-serif;">' +
                                                                            '<p>' + 
                                                                              '<span style="color:#501e2f; font-size: 12px; line-height: 1.25; font-family: Arial, Helvetica, sans-serif;padding-top:10px class="js-agent-name"></span><br>' +
                                                                               '<span class="js-agent-title"></span><br>' +
                                                                               '<span class="js-agent-phoneM"></span><br>' +
                                                                               '<span class="js-agent-phoneO"></span><br>' +
                                                                              '<span class="js-agent-offcname"></span><br>' +
                                                                              '<span class="js-agent-offcaddr"></span><br>' +
                                                                               '<span class="js-agent-email"></span><br>' +
                                                                               '<span class="js-agent-website"></span><br>' +
                                                                            '</p>' +
                                                                               '<p>' + 
                                                                               '<span><a href="#" class="fburl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Facebook"  /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="twitterurl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Twitter" /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="instaurl"  target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Instagram" /></a></span>' +
                                                                               '</p>' +
                                                                            '</td>' +
                                                                         '</tr>' +
                                                                      '</table>' +
                                                                  '</td>' +
                                                                '</tr>'+
                                                              '</table>'+                                     
                                                            '</td>'               +
                                                            
                                                          '</tr>' +
                                                          '<tr>'+
                                                            '<td height="10" style="line-height:15px; font-size:15px;" width="100%"></td>'+
                                                          '</tr>'+
                                                       '</table>' +
                                                    '</td>'+
                                                    '<td style="padding:60px 10px 20px 10px; float:right;" width="200">'+
                                                      '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                        '<tbody>'+
                                                            '<tr>'+
                                                              '<td height="45" width="100%" class="js-header-logo"></td>'+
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
                                            '<td bgcolor="#6d6e70" height="20" style="background-color:#6d6e70; line-height:15px; font-size:15px;" width="100%"></td>'+
                                        '</tr>'+
                                    '</tbody>'+
                                '</table>'+

                                '<table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="600">'+
                                    '<tbody>'+
                                        '<tr>'+
                                            '<td height="15" style="line-height:15px; font-size:15px;" width="100%"></td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td>'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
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
                                            '<td height="10" style="line-height:10px; font-size:10px;" width="100%"></td>'+
                                        '</tr>'+
                                    '</tbody>'+
                                '</table>'+
                                '<table width="600" cellpadding="0" cellspacing="0" border="0" bgcolor="#FFFFFF" style="background:#FFFFFF;"><tbody>'+
                                            '<tr>'+
                                              '<td height="10"></td>'+
                                            '</tr> '+
                                            '<tr>'+
                                              '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align:center;" class="js-agent-address"></td>'+
                                            '</tr>'+
                                            '<tr>'+
                                              '<td height="2"></td>'+
                                            '</tr>'+
                                            '<tr>'+
                                              '<td width="100%" style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif;"  class="js-footer2"></td>'+
                                           ' </tr>'+
                                            '<tr>'+
                                              '<td height="15"></td>'+
                                            '</tr>'+
                                          '</tbody></table>'+
                                '<table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="600">'+
                                    '<tbody>'+                                       
                                        '<tr>'+
                                            '<td height="15"></td>'+
                                        '</tr>'+
                                    '</tbody>'+
                                '</table>'+
                                
                              '</td>'+
                        '</tr>'+
                    '</tbody>'+
                '</table>'+
            '</tr>'+
    '</tbody>'+
  '</table>'
}