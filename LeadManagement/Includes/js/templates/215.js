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

        el = main.find(".js-property-address2");
          if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity+","+listingData.AddrStateAbbr+" "+listingData.AddrZip);

        el = main.find(".address");
        el.empty();
        (listingData.Address != '' && listingData.Address != null) ? el.text(listingData.Address) : el.remove();

        el = main.find(".price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text(listingData.Price.replace(/\s/g, '').trim() ) : el.remove();
        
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
        el = main.find(".js-website");
        el.empty();
        (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname); 

        me.companyLogo(me.agentData, ".js-header-logo", "black");

        me.addAgentData(agentData);
   },
   "html":'<table cellpadding="0"  class="main-table js-main-table" cellspacing="0" border="0" width="600" align="center" bgcolor="#FFFFFF" style="background:#FFFFFF;">'+
  '<tbody>'+
    '<tr>'+
      '<td>'+
      '<table cellpadding="0" cellspacing="0" border="0" width="600" bkcolor="#ffffff" style="background-color:#ffffff;">'+
      '<tbody>'+
        '<tr>'+
          '<td>'+
        '<table cellpadding="0" cellspacing="0" border="0" width="600" bkcolor="#ffffff" style="background-color:#ffffff;">'+
          '<tbody>'+
            '<tr>'+
              '<td bgcolor="#fbecd6" style="background-color:#fbecd6;" height="100">'+
                '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                  '<tbody>'+
                    '<tr>'+
                      '<td style="background:#fbecd6;" valign="middle" width="100%" height="100"><table border="0" cellpadding="0" cellspacing="0" width="100%"><tr><td width="10"></td><td valign="middle" width="154" class="js-header-logo" style="background-color: #fbecd6;"></td><td width="10"></td></tr></table></td>'+
                    '</tr>'+
                  '</tbody>'+
                '</table>'+
              '</td>'+
            '</tr>'+
            '<tr>'+
              '<td width="100%" style="padding-top: 5px;">'+
                '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                  '<tr>'+
                    '<td width="200" valign="top" style="vertical-align:top;word-break: break-all;padding-right: 5px;">'+
                      '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="text-align:center;color:#ffffff">'+
                        '<tr>'+
                          '<td width="100%" height="300" valign="middle" bgcolor="#501e2f" style="background-color:#501e2f; vertical-align:middle;word-break: break-all;">'+
                            '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="word-break: break-word;font-size: 10px;text-align:center;color:#ffffff">'+
                                '<tr>'+
                                  '<td height="89" class="js-agent-photo"  valign="top" style="vertical-align:top; text-align:center;"></td>'+
                                '</tr>'+
                                '<tr>'+
                                  '<td class="js-agent-name" style="padding-top:4px;color:#fbecd6;font-size:14px;"></td>'+
                                '</tr>'+
                                '<tr>'+
                                  '<td class="js-agent-title"></td>'+
                                '</tr>'+
                               '<tr>'+
                                '<td class="js-agent-offcname"></td>'+
                               '</tr>'+
                               '<tr>'+
                                '<td class="js-agent-offcaddr"></td>'+
                               '</tr>'+
                                '<tr>'+
                                  '<td class="js-agent-email" style="word-break: break-all;"></td>'+
                                '</tr>'+
                                '<tr>'+
                                  '<td class="js-agent-phoneM"></td>'+
                                '</tr>'+
                                '<tr>'+
                                  '<td><a class="js-website" href="" style="text-decoration:none;color:#ffffff"></a></td>'+
                                '</tr>'+
                                '<tr>'+
                                  '<td height="20" style="padding-top:6px; text-align:center;"><a href="#" class="fburl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Facebook"  /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="twitterurl" target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Twitter" /></a><img src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" width="6" height="1" /><a href="#" class="instaurl"  target="_blank"><img src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" width="20" height="20" border="0" style="border:none;color:#ffffff;" alt="Visit me on Instagram" /></a></td>'+
                                '</tr>'+
                            '</table>'+
                          '</td>'+ 
                        '</tr>'+
                      '</table>'+
                    '</td>'+            
                    '<td width="400" align="center" style="color:#FFFFFF;">'+
                      '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                        '<tr>'+
                          '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-big-image js-drop-zone" bgcolor="#DDD" width="100%" height="300" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                        '</tr>'+
                      '</table>'+
                    '</td>'+
                  '</tr>'+
                '</table>'+ 
              '</td>' +
            '</tr>'+
          '</tbody>'+
        '</table>'+
      '</td>'+
    '</tr>'+
    '<tr>'+
      '<td width="100%" style="padding-top:5px;padding-bottom:5px;">'+
        '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
          '<tbody>'+
            '<tr>'+
              '<td width="100%">'+
                '<table cellpadding="0" cellspacing="0" border="0" width="600" bkcolor="#ffffff" style="background-color:#ffffff;">'+
                  '<tr>'+
                    '<td width="200" valign="top" style="vertical-align:top;padding-right: 6px;">'+
                      '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                        '<tbody>'+
                          '<tr>'+
                            '<td style="vertical-align: top;" valign="top" width="100%">'+
                              '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                '<tbody>'+
                                  '<tr>'+
                                    '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:5px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="150" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                  '</tr>'+
                                  '<tr>'+
                                    '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:5px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="150" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
                                  '</tr>'+
                                  '<tr>'+
                                    '<td width="100%" align="center" style="color:#FFFFFF; font-size:12px;padding-bottom:5px"><table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0"><tr><td class="js-small-image js-drop-zone" bgcolor="#DDD" width="100%" height="150" align="center" style="background:#DDDDDD;display:block;">Drop Image here</td></tr></table></td>' +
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
                    '<td width="400" valign="top" style="vertical-align:top;">'+
                      '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;">'+
                        '<tbody>'+
                          '<tr>'+
                            '<td>'+
                              '<span></span>'+
                              '<img src="https://s3.amazonaws.com/gtsmedia/[c94f12c8-73e8-46f3-8309-f13d8009d0a0]just-listed.jpg" width="395"  />'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td width="100%" valign="top" style="vertical-align:top; padding:20px 20px 0 20px;font-family:Georgia, Times, serif; color:#501e2f; font-size:16px;"><p><span class="address"></span><br>'+
                            '<span class="js-property-address2"></span></p>'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td  class="js-property-description" width="100%" valign="top" style="vertical-align:top; padding:10px 20px 5px 20px;font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; color:#666666;line-height:20px">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td class="bedrooms" style="color:#666666;font-weight:bold;padding-left: 20px;font-size:14px;padding-top:5px">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td class="baths" style="color:#666666;font-weight:bold;padding-left: 20px;font-size:14px;">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td class="sqft" style="color:#666666;font-weight:bold;padding-left: 20px;font-size:14px;">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                            '<td class="built" style="color:#666666;font-weight:bold;padding-left: 20px;font-size:14px;">'+
                            '</td>'+
                          '</tr>'+
                          '<tr>'+
                          '<td style="padding-left: 20px;padding-top:15px;"><span style="font-size:11px;">OFFERED AT:</span><br /> <span class="price" style="font-size:20px; color:#501e2f;"></span>'+
                        '</td>'+
                      '</tr>'+
                      '<tr>'+
                        '<td style="font-size:10px;padding-left: 20px;padding-top:7px;" class="mls">'+
                        '</td>'+
                      '</tr>'+ 
                        '</tbody>'+
                      '</table>'+
                    '</td>'+
                  '</tr>'+
                '</table>'+ 
              '</td>' +
            '</tr>'+
          '</tbody>'+
        '</table>'+
      '</td>'+
    '</tr>'+
        '<tr>'+
        '<td bgcolor="#501e2f" style="background-color:#501e2f;">'+
            '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
              '<tbody>'+
                  '<tr>'+
                    '<td width="195" style="background-color: #501e2f; line-height: 30px; font-size: 30px;" bgcolor="#6d6e70" width="100%" height="30"></td>'+
                     '<td width="5" style="background-color: #FFFFFF; line-height: 30px; font-size: 30px;" bgcolor="#FFFFFF" width="100%" height="30"></td>'+
                      '<td width="395" style="background-color: #501e2f; line-height: 30px; font-size: 30px;" bgcolor="#6d6e70" width="100%" height="30"></td>'+
                    '</tr>'+
                  '</tbody>'+
            '</table>'+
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
            '<td height="10">'+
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