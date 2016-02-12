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
              "title":"layouts",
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
                        
        el = main.find(".website");
        el.empty();
        (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.remove(); 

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
                                                   '<td class="js-drop-zone" width="600" height="400" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                      '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                         '<tr>'+
                                                            '<td class="js-big-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:14px;">Drop image here</td>'+
                                                         '</tr>'+
                                                      '</table>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td>'+
                                                      '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#501e2f" width="100%" style="background-color: #501e2f; vertical-align: top; ">'+
                                                         '<tr>'+
                                                            '<td style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 16px;color: #FFF;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1.15 !important;text-align: center;padding: 10px 30px 10px 30px;" class="address-Display">'+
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
                                                               '<td class="js-drop-zone" width="200" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td class="js-small-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                               '<td width="3" height="10">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="3" height="10" border="0" />'+
                                                               '</td>'+
                                                               '<td class="js-drop-zone" width="200" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td class="js-small-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                               '<td width="3" height="10">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="3" height="10" border="0" />'+
                                                               '</td>'+
                                                               '<td class="js-drop-zone" width="200" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td class="js-small-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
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
                                                  '<td  style="vertical-align:bottom;font-family: Arial, Helvetica, sans-serif;padding:10px 10px 0 10px;" valign="bottom" width="400">'+
                                                    '<p style="text-align:center;line-height: 1.25 !important;"><strong><span style="font-size:14px;border:none;color:#666666;" class="address-Display"></span> | <span style="font-size:14px;border:none;color:#666666;" class="js-property-addrcity"></span>, <span style="font-size:14px;border:none;color:#666666;" class="js-property-addrstateabbr"></span> <span style="font-size:14px;border:none;color:#666666;" class="js-property-addrzip"></span></strong></p>'+
                                                  '</td>'+
                                                '</tr>'+
                                                
                                                '<tr>'+
                                                   '<td style="text-align:center;vertical-align:bottom;font-family: Arial, Helvetica, sans-serif;color:#666666;"><strong><p>Bedrooms: <span class="js-property-bedroom"></span> | Bathrooms: <span class="js-property-bathroom"></span> Full<br /> <span class="js-property-sqft"></span> | Year Built: <span class="js-property-built"></span></p></strong>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 12px;color: #58585A; margin-top: 0px !important; margin-bottom: 0.35em !important; line-height: 1.3 !important; text-align: justify; vertical-align: top; padding: 0 30px 10px 30px;" valign="top" width="100%"><span class="js-property-description"></span><strong> <span class="js-property-price"></span></strong>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td height="45" style="padding:0 0 20px;text-align:center;" class="js-header-logo"></td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                  '<td>'+
                                                    '<table width="100%">'+
                                                      '<tr>'+
                                                        '<td width="30" height="1"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="30" height="1" border="0" /></td>'+
                                                        '<td width="540" height="1" bgcolor="#cbcbcb" style="background-color:#cbcbcb; line-height:1px; font-size:1px;">&nbsp;</td>'+
                                                        '<td width="30" height="1"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="30" height="1" border="0" /></td>'+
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
                                                                                             '<tr>'+
                                                                                              '<tr>'+
                                                                                                '<td class="js-agent-title" style="font-size: 15px;color: #FBECD6;">Sales Professional number'+
                                                                                                '</td>'+
                                                                                              '<tr>'+
                                                                                              '<tr>'+
                                                                                                '<td class="js-agent-email" style="text-decoration: underline; ">'+
                                                                                                '</td>'+
                                                                                             '<tr>'+
                                                                                             '<tr>'+
                                                                                                '<td class="js-agent-phoneM" >'+
                                                                                                '</td>'+
                                                                                             '<tr>'+
                                                                                             '<tr>'+
                                                                                                '<td class="website" style="text-decoration: underline;">'+
                                                                                                '</td>'+
                                                                                              '<tr>'+
                                                                                              '<tr>'+
                                                                                                '<td style="padding-top: 6px;float:right;" height="20">'+
                                                                                                   '<a href="#" target="_blank">'+
                                                                                                   '<img style="border: none; color: #000000;" src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" alt="Visit me on Facebook" width="20" height="20" border="0" />'+
                                                                                                   '</a>'+
                                                                                                   '<img src="https://bhhsmarketingresource.com/assets/images/shim.gif" alt="" width="6" height="1" />'+
                                                                                                   '<a href="#" target="_blank">'+
                                                                                                   '<img style="border: none; color: #000000;" src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" alt="Visit me on Twitter" width="20" height="20" border="0" />'+
                                                                                                   '</a>'+
                                                                                                   '<img src="https://bhhsmarketingresource.com/assets/images/shim.gif" alt="" width="6" height="1" />'+
                                                                                                   '<a href="#" target="_blank">'+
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
                                                               '<td width="108" height="25">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="108" height="25" border="0" />'+
                                                               '</td>'+
                                                               '<td style="border-right: 1px solid #cdcdcd;" width="95" height="25">'+
                                                                  '<a style="color: #444444;" href="#" target="_blank">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[71b53874-728e-42a1-927e-d5c01b8b7652]facebook (1).jpg" alt="Facebook Share" width="95" height="25" border="0" />'+
                                                                  '</a>'+
                                                               '</td>'+
                                                               '<td style="border-right: 1px solid #cdcdcd;" width="91" height="25">'+
                                                                  '<a style="color: #444444;" href="#" target="_blank">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[303bb354-59b2-49cc-ab26-1c33c953918b]twitter (1).jpg" alt="Tweet" width="91" height="25" border="0" />'+
                                                                  '</a>'+
                                                               '</td>'+
                                                               '<td style="border-right: 1px solid #cdcdcd;" width="89" height="25">'+
                                                                  '<a style="color: #444444;" href="#" target="_blank">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[dc9723b7-3e1e-4677-a5a1-a8c1d51245e4]linkedin.jpg" alt="Linkedin Share" width="89" height="25" border="0" />'+
                                                                  '</a>'+
                                                               '</td>'+
                                                               '<td width="105" height="25">'+
                                                                  '<a style="color: #444444;" href="#">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[9eeddf12-8e85-4dde-9ca2-98ec844f1afe]mail.jpg" alt="Forward" width="105" height="25" border="0" />'+
                                                                  '</a>'+
                                                               '</td>'+
                                                               '<td width="109" height="25">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="109" height="25" border="0" />'+
                                                               '</td>'+
                                                            '</tr>'+
                                                         '</tbody>'+
                                                      '</table>'+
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
                                              '<td width="100%" style="color:#737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align:center;">18500 Von Karman Ave. Irvine CA 92612</td>'+
                                            '</tr>'+
                                            '<tr>'+
                                              '<td height="2"></td>'+
                                            '</tr>'+
                                            '<tr>'+
                                              '<td width="100%" style="color:#737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif;"><span class="footer-notice"></span>© 2015 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and the Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.® Information not verified or guaranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing Opportunity. <img style="height:7px; vertical-align:top; display:inline;" src="https://mc.rltools.com/assets/client/bhhs/images/equalHousing.gif" height="7"></td>'+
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