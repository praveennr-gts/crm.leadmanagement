var template = {
   "documenttype":"newsletter",
   "templayouts": { 
      "agent": 0,
      "text": 0 
   },
   "imageasbackground": false,
   "multipleagents": true,
    sections:[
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
              "layouts":false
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
              "layouts":false
           }
        ]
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
           main.find($(".js-property-description")).text(me.limitWords(data, me.template.wordsnumber));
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
        (listingData.BathsFull != '' && listingData.BathsFull != null) ? el.text( listingData.BathsFull) : el.empty();
        
        el = main.find(".js-property-built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text( listingData.BuiltYear) : el.empty(); 
        
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay): el.empty(); 
        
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

        
        el = main.find(".js-agent-website");
        el.empty();
        (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.empty(); 

        me.companyLogo(me.agentData, ".js-header-logo", "black");
            main.find($(".js-header-logo img").attr("style", "width:177px"));

      //    //me.template.addAgentData(me, 0);
         me.addAgentData(agentData);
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
                                            '<td>'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td bgcolor="#501e2f" style="vertical-align:bottom; background-color:#501e2f; color:#ffffff; font-size: 14px; font-family: Arial, Helvetica, sans-serif;padding:10px 10px 8px 30px;" valign="bottom" width="100%">'+
                                                                '<p><span style="font-family:Georgia, Geneva, serif; font-size:30px; color:#fbecd6;"><em>Just Listed!</em></span><br /><span style="font-size:12px;border:none;color:#FFFFFF;" class="js-property-addrdisp"></span> | <span style="font-size:12px;border:none;color:#FFFFFF;" class="js-property-addrcity"></span>, <span style="font-size:12px;border:none;color:#FFFFFF;" class="js-property-addrstateabbr"></span> <span style="font-size:12px;border:none;color:#FFFFFF;" class="js-property-addrzip"></span></p>'+
                                                            '</td>'+
                                                            '<td height="10" width="3"><img border="0" height="10" src="https://s3.amazonaws.com/gtsmedia/[2def1d0f-21dd-4b34-8ca9-66aac4c2416a]shim.gif" style="display:block;" width="3" />'+
                                                            '</td>'+
                                                            '<td class="js-header-logo" height="100" style="vertical-align:middle;background-color: #fbecd6;" valign="middle" width="177"></td>'+
                                                        '</tr>'+
                                                    '</tbody>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td>'+
                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                    '<tbody>'+
                                                        '<tr>'+
                                                            '<td style="vertical-align:top;" valign="top" width="420">'+
                                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                    '<tbody>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-big-image" width="420" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;height:279px;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td bgcolor="#fbecd6" style="background-color:#fbecd6; color:#501e2f; font-size: 14px; font-family: Arial, Helvetica, sans-serif; padding:12px 10px 7px 30px;" width="100%"><p><strong>Huge Rooms! &nbsp;Great neighborhood.</strong></p>'+
                                                                            '</td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td style="color:#666666; font-size: 13px; font-family: Arial, Helvetica, sans-serif; padding:15px 10px 0 30px;" width="100%"><p><span style="font-size:14px;font-family:georgia,serif">Good afternoon&nbsp;</span></p><p><span style="font-size:14px;font-family:georgia,serif">You are invited to stop by and preview this lovely home....</span></p><p style="font-size:14px;font-family:georgia,serif">Open House <span class="js-property-openhousetime"></span> <br><span class="js-property-openhousedate" style="font-size:20px"></span></p><p><span style="font-size:14px;line-height: 1.35em;"><strong style="background-color:rgb(255, 255, 255); font-family:arial; font-size:12px"><span class="js-property-description"></span></strong></span></p><p>Bedrooms: <span class="js-property-bedroom"></span> | Bathrooms: <span class="js-property-bathroom"></span> Full<br /> <span class="js-property-sqft"></span> Sq Ft | Year Built: <span class="js-property-built"></span></p><p><span style="font-size:16px"><strong><span class="js-property-price"></span></strong></span><span class="js-property-mls" style="font-size:9px"></span></p>'+
                                                                            '</td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td height="45" style="padding:24px 0 20px 0; text-align:center;" class="js-header-logo"></td>'+
                                                                        '</tr>'+
                                                                    '</tbody>'+
                                                                '</table>'+
                                                            '</td>'+
                                                            '<td height="10" width="3"><img border="0" height="10" src="https://s3.amazonaws.com/gtsmedia/[2def1d0f-21dd-4b34-8ca9-66aac4c2416a]shim.gif" style="display:block;" width="3" />'+
                                                            '</td>'+
                                                            '<td style="vertical-align:top;" valign="top" width-="">'+
                                                                '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                                    '<tbody>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-small-image" width="177" height="118" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                          '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-small-image" width="177" height="118" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                          '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-small-image" width="177" height="118" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                          '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-small-image" width="177" height="118" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;">Drop Image here</td>' +
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                          '<td height="3" style="line-height:3px; font-size:3px;" width="100%"></td>'+
                                                                        '</tr>'+
                                                                        '<tr>'+
                                                                            '<td class="js-drop-zone js-small-image" width="177" height="118" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;background:#DDDDDD;">Drop Image here</td>' +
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
                                            '<td style="padding:20px 30px 20px 30px;" width="540">'+
                                                '<table width="100%" cellpadding="0" cellspacing="0" border="0">' +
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
                                                                 '<span class="js-agent-email"></span></a><br>' +
                                                                 '<span class="js-agent-phoneM"></span><br>' +
                                                                 '<span class="js-agent-website"></span><br>' +
                                                                 '<span><a href="#"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg"></a></span>' +
                                                              '</td>' +
                                                           '</tr>' +
                                                        '</table>' +
                                                     '</td>' +
                                                  '</tr>' +
                                               '</table>' +
                                            '</td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td bgcolor="#501e2f" height="15" style="background-color:#501e2f; line-height:15px; font-size:15px;" width="100%"></td>'+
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
                                                            '<td height="25" width="108"><img border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[2def1d0f-21dd-4b34-8ca9-66aac4c2416a]shim.gif" style="display:block;" width="108" />'+
                                                            '</td>'+
                                                            '<td height="25" style="border-right:1px solid #cdcdcd;" width="95"><a href="#" style="color: #444444;" target="_blank"><img alt="Facebook Share" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[71b53874-728e-42a1-927e-d5c01b8b7652]facebook%20(1).jpg" style="display:block;" width="95" /></a>'+
                                                            '</td>'+
                                                            '<td height="25" style="border-right:1px solid #cdcdcd;" width="91"><a href="#" style="color: #444444;" target="_blank"><img alt="Tweet" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[303bb354-59b2-49cc-ab26-1c33c953918b]twitter%20(1).jpg" style="display:block;" width="91" /> </a>'+
                                                            '</td>'+
                                                            '<td height="25" style="border-right:1px solid #cdcdcd;" width="89"><a href="#" style="color: #444444;" target="_blank"><img alt="Linkedin Share" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[dc9723b7-3e1e-4677-a5a1-a8c1d51245e4]linkedin.jpg" style="display:block;" width="89" /> </a>'+
                                                            '</td>'+
                                                            '<td height="25" width="105"><a href="#" style="color: #444444;"><img alt="Forward" border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[9eeddf12-8e85-4dde-9ca2-98ec844f1afe]mail.jpg" style="display:block;" width="105" /> </a>'+
                                                            '</td>'+
                                                            '<td height="25" width="109"><img border="0" height="25" src="https://s3.amazonaws.com/gtsmedia/[2def1d0f-21dd-4b34-8ca9-66aac4c2416a]shim.gif" style="display:block;" width="109" />'+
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

                                '<table bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" style="background:#FFFFFF;" width="600">'+
                                    '<tbody>'+
                                        '<tr>'+
                                            '<td height="10"></td>'+
                                        '</tr>'+
                                        '<tr>'+
                                            '<td height="2"></td>'+
                                        '</tr>'+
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