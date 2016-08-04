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
            "layouts":false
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
        
        el = main.find(".js-property-addrcity");
        el.empty();
        (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.text(listingData.AddrCity) : el.empty();

        el = main.find(".js-property-addrstateabbr");
        el.empty();
        (listingData.AddrStateAbbr != '' && listingData.AddrStateAbbr != null) ? el.text(listingData.AddrStateAbbr) : el.empty();       

        el = main.find(".js-property-addrzip");
        el.empty();
        (listingData.AddrZip != '' && listingData.AddrZip != null) ? el.text(listingData.AddrZip) : el.empty();

        el = main.find(".address-Display");
        el.empty();
        (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.text(listingData.AddrDisplay) : el.remove();

        el = main.find($(".js-agent-title"));
        el.empty();
        if (agentData.AgentTitle != '' && el != undefined && agentData.AgentTitle != null) {
            el.append(agentData.AgentTitle);
        };

        el = main.find($(".js-agent-phoneM"));
        el.empty();
        if (agentData.AgentPhonePrimary != '' && el != undefined && agentData.AgentPhonePrimary != null) {
            el.append('Cell:' + agentData.AgentPhonePrimary);
        };

        el = main.find($(".js-agent-phoneO"));
        el.empty();
        if (agentData.AgentPhoneOffice != '' && el != undefined && agentData.AgentPhoneOffice != null) {
            el.append('Office:' + agentData.AgentPhoneOffice);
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
             
        el = main.find(".mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text( listingData.IdMLS) : el.empty();
        
        el = main.find(".js-property-bedroom");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text( listingData.Bedroom) : el.empty();
        
        el = main.find(".js-property-bathroom");
        el.empty();
        (listingData.BathsFull != '' && listingData.BathsFull != null) ? el.text( listingData.BathsFull) : el.empty();
        
        el = main.find(".js-property-built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text( listingData.BuiltYear) : el.empty();

        el = main.find(".js-property-price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text( listingData.Price) : el.empty();             
        el = main.find(".lot");
        el.empty();
        (listingData.LotSizeDisplay != '' && listingData.LotSizeDisplay != null) ? el.text(listingData.LotSizeDisplay) : el.empty(); 
         
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay+" sq.ft"): el.empty(); 
         
        

       var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".website");
        el.empty();
        (data.WebsiteURL != '' && el != undefined && data.WebsiteURL != null)? el.append(data.WebsiteURL).attr("href", 'http://' + data.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);

        me.companyLogo(me.agentData, ".js-header-logo", "black");

        me.addAgentData(agentData);
   },
        
  

   "html":'<table class="main-table js-main-table" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; background-color:#FFF;" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
           '<tbody>'+
              '<tr>'+
                 '<td>'+
           
                    '<table style="background: #FFFFFF;" border="0" width="100%" cellspacing="0" cellpadding="0" align="center" bgcolor="#FFFFFF">'+
                      '<tbody>'+
                        '<tr>'+
                           '<td>'+
                              '<table style="background: #FFFFFF;" border="0" width="600" cellspacing="0" cellpadding="0" align="center" bgcolor="#FFFFFF">'+
                                 '<tbody>'+
                                    '<tr>'+
                                       '<td>'+
                                          '<table style="background-color: #ffffff;" border="0" width="600" cellspacing="0" cellpadding="0" bgcolor="#ffffff">'+
                                             '<tbody>'+
                                                '<tr>'+
                                                   '<td width="600" height="100%" align="center" style="color:#FFFFFF; font-size:12px;vertical-align:middle">'+
                                                      '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                                         '<tr>'+
                                                            '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:0px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-big-image js-drop-zone" bgcolor="#DDD" width="100%" align="center" height="400" style="background:#DDDDDD;display:block;">Drop Image here</td></tr>' +                                                  
                                                         '<tr>'+
                                                            '<td style="background-color: #501e2f; vertical-align: top; font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 16px;color: #FFF;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1.15 !important;text-align: center;padding: 10px 30px 10px 30px;" class="address-Display">'+
                                                            '</td>'+
                                                         '</tr>'+
                                                      '</table>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td>'+
                                                      '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                         '<tbody>'+
                                                            '<tr>'+
                                                               '<td class="js-drop-zone" width="196" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td valign="top" class="js-small-image" align="middle" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                               '<td width="6" height="10">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="3" height="10" border="0" />'+
                                                               '</td>'+
                                                               '<td class="js-drop-zone" width="196" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td valign="top" class="js-small-image" align="middle" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                               '<td width="6" height="10">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="3" height="10" border="0" />'+
                                                               '</td>'+
                                                               '<td class="js-drop-zone" width="196" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td valign="top" class="js-small-image" align="middle" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                            '</tr>'+
                                                         '</tbody>'+
                                                      '</table>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td style="vertical-align:bottom;font-family: Arial, Helvetica, sans-serif;padding:10px 10px 0 10px;" valign="bottom" width="400">'+
                                                    '<strong><div style="text-align:center;line-height: 1.25 !important;margin-bottom:10px"><span style="font-size:14px;border:none;color:#666666;" class="address-Display"></span> <span style="color:#666666;font-weight:bold;font-size:14px">|</span> <span style="font-size:14px;border:none;color:#666666;" class="js-property-addrcity"></span><span style="color:#666666;font-weight:bold;font-size:14px">,</span> <span style="font-size:14px;border:none;color:#666666;" class="js-property-addrstateabbr"></span> <span style="font-size:14px;border:none;color:#666666;" class="js-property-addrzip"></span></div></strong>'+
                                                  '</td>'+
                                                '</tr>'+
                                                
                                                '<tr>'+
                                                   '<td style="text-align:center;vertical-align:bottom;font-family: Arial, Helvetica, sans-serif;color:#666666;"><strong><div style="margin-bottom:10px">Bedrooms: <span class="js-property-bedroom"></span> | Bathrooms: <span class="js-property-bathroom"></span> Full<br /> <span class="js-property-sqft"></span> | Year Built: <span class="js-property-built"></span></div></strong>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 12px;color: #58585A; margin-top: 0px !important; margin-bottom: 0.35em !important; line-height: 1.3 !important; text-align: justify; vertical-align: top; padding: 0 30px 10px 30px;" valign="top" width="100%"><span class="js-property-description"></span><strong> <span class="js-property-price"></span></strong>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                              
                                                  '<td height="45" style="text-align:center;" class="js-header-logo"></td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td style="padding-left:30px;padding-right:30px;padding-top:15px;">'+
                                                    '<table cellpadding="0" cellspacing="0" width="100%">'+
                                                      '<tr>'+
                                                        '<td width="540" align="left" style="border-bottom:1px solid #cbcbcb;"></td>'+
                                                      '</tr>'+
                                                    '</table>'+
                                                  '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td style="padding: 10px 30px 0px;">'+
                                                      '<table border="0" width="100%" cellspacing="0" cellpadding="0" height="120">'+
                                                         '<tbody>'+
                                                            '<tr>'+
                                                               '<td style="vertical-align: top;" valign="top">'+
                                                                  '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                                     '<tbody>'+
                                                                        '<tr>'+
                                                                           '<td>'+
                                                                              '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                                                 '<tbody>'+
                                                                                    '<tr>'+
                                                                                       '<td class="js-agent-photo" style="vertical-align: top;" valign="top" height="120">'+
                                                                                       '</td>'+
                                                                                       '<td style="vertical-align: top; padding-left: 10px;" valign="top" width="100%">'+
                                                                                          '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 11px;color: #000000;margin-top: 0px !important;margin-bottom: 0.35em !important;line-height: 1.15 !important;">'+
                                                                                              '<tr>'+
                                                                                                '<td style="color:#501e2f; font-size: 13px; line-height: 1.25; font-family: Arial, Helvetica, sans-serif;">' +
                                                                                                '<strong><span class="js-agent-name"></span></strong>'+
                                                                                                '</td>' +
                                                                                             '</tr>'+
                                                                                              '<tr>'+
                                                                                                '<td style="font-size: 10px;">'+
                                                                                                '<span class="js-agent-title"></span><br>' +
                                                                                                '<span class="js-agent-phoneM"></span><br>' +
                                                                                                
                                                                                                '<span class="js-agent-phoneO"></span><br>' +

                                                                                                '<span class="js-agent-offcname"></span><br>' +
                                                                         
                                                                                                '<span class="js-agent-offcaddr"></span><br>' +
                                                                                              
                                                                                                 '<span class="js-agent-email"></span><br>' +

                                                                                                 '<span class="website"></span><br>' +
                                                                                               
                                                                                                '</td>'+
                                                                                              '</tr>'+
                                                                                              '<tr>'+
                                                                                                '<td align="right" style="padding-top: 6px;padding-bottom:5px" height="20">'+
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
                                                                                                '</td>'+
                                                                                             '</tr>'+
                                                                                             '</tbody>'+
                                                                                          '</table>'+
                                                                                       '</td>'+
                                                                                    '</tr>'+
                                                                                 '</tbody>'+
                                                                              '</table>'+
                                                                           '</td>'+
                                                                        '</tr>'+
                                                                     '</tbody>'+
                                                                  '</table>'+
                                                               '</td>'+

                                                            '</tr>'+
                                                         '</tbody>'+
                                                      '</table>'+
                                                   '</td>'+
                                                '</tr>'+
                                             '</tbody>'+
                                          '</table>'+
                                          '<table style="background: #501e2f;" border="0" width="600" cellspacing="0" cellpadding="0" bgcolor="#501e2f">'+
                                             '<tbody>'+
                                                '<tr>'+
                                                   '<td style="line-height: 15px; font-size: 15px;" width="100%" height="15"></td>'+
                                                '</tr>'+
                                             '</tbody>'+
                                          '</table>'+
                                          '<table style="background: #FFFFFF;" border="0" width="600" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
                                             '<tbody>'+
                                                '<tr>'+
                                                   '<td style="line-height: 15px; font-size: 15px;" width="100%" height="15">'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td>'+
                                                      '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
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
                                                '<tr>'+
                                                   '<td style="line-height: 10px; font-size: 10px;" width="100%" height="10">'+
                                                   '</td>'+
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
                                       '</td>'+
                                    '</tr>'+
                                 '</tbody>'+
                              '</table>'+
                           '</td>'+
                        '</tr>'+
                     '</tbody>'+
                  '</table>'+

                '<td>'+
              '</tr>'+
           '</tbody>'+
        '</table>'
      }