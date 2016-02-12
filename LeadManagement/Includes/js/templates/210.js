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

        el = main.find(".address");
        el.empty();
        (listingData.AddressDisplay != '' && listingData.AddressDisplay != null) ? el.text(listingData.AddressDisplay) : el.remove();

        el = main.find(".price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text("Price: " + listingData.Price) : el.remove();
        
        el = main.find(".mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS#: " + listingData.IdMLS) : el.remove();
        
        el = main.find(".bedrooms");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text("Bedrooms: " + listingData.Bedroom) : el.remove();
        
        el = main.find(".baths");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text("Bathroom: " + listingData.BathsCombined) : el.remove();
        
        el = main.find(".built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text("Year Built: " + listingData.BuiltYear) : el.remove(); 
        
        el = main.find(".sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay+" sq.ft"): el.remove(); 
                        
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
            '<table style="background: #FFFFFF;" border="0" width="600" cellspacing="0" cellpadding="0" align="center" bgcolor="#FFFFFF">'+
               '<tbody>'+
                  '<tr>'+
                     '<td>'+
                        '<table border="0" width="600" cellspacing="0" cellpadding="0">'+
                           '<tbody>'+
                              '<tr>'+
                                 '<td style="padding: 0 122px 0 121px;" width="600" height="120"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[47554d2c-4992-4db1-8d49-5a5a0e0abcb9]bhhnj-lc-logo.jpg" alt="" width="357" height="120" border="0" /></td>'+
                              '</tr>'+
                              '<tr>'+
                                 '<td>'+
                                    '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                       '<tbody>'+
                                          '<tr>'+
                                             '<td style="vertical-align: top;" valign="top" width="357">'+
                                                '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                   '<tbody>'+
                                                      '<tr>'+
                                                          '<td class="js-drop-zone" width="100%" height="400" bgcolor="#DDD" align="center" style="color:#FFFFFF;">'+
								                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
								                              '<tr>'+
								                                  '<td class="js-big-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:14px;">Drop image here</td>'+
								                             '</tr>'+
								                           '</table>'+
								                         '</td>'+
                                                      '</tr>'+
                                                      '<tr>'+
                                                         '<td style="line-height: 3px; font-size: 3px;" width="100%" height="3"> </td>'+
                                                      '</tr>'+
                                                      '<tr>'+
                                                         '<td style="color:#FFF; background-color: #501e2f; padding: 10px 5px 7px 5px; text-align:center;font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;" bgcolor="#501e2f">'+
                                                            '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                               '<tbody>'+
                                                                  '<tr>'+
                                                                     '<td style="font-size: 22px;color: #ffffff; margin-bottom: .15em !important; line-height: 1.15 !important; text-align: center; margin-top: 0 !important;">'+
                                                                         'JUST LISTED!'+
                                                                     '</td>'+
                                                                  '</tr>'+
                                                                 '<tr>'+
                                                     					'<td class="address" style="font-size: 12px; text-transform: uppercase; color: #ffffff; text-align: center; margin-bottom: .35em !important; line-height: 1.2 !important; margin-top: 0 !important;"></td>'+
                                                     				  '</tr>'+
                                                                 '<tr>'+
   					                                                '<td class="price" style="font-size: 12px; text-transform: uppercase; color: #ffffff; text-align: center; margin-bottom: .35em !important; line-height: 1.2 !important; margin-top: 0 !important;">$0</td>'+
   					                                              '</tr>'+
   					                                              '<tr>'+
   					                                                '<td class="mls" style="font-size: 9px; text-transform: uppercase; color: #ffffff; text-align: center; margin-bottom: .35em !important; line-height: 1.2 !important;  margin-top: 0 !important;"></td>'+
   					                                              '</tr>'+
                                                               '</tbody>'+
                                                            '</table>'+
                                                         '</td>'+
                                                      '</tr>'+
                                                      '<tr>'+
                                                         '<td style="color:#000000; font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; line-height: 1.4 !important; vertical-align: top; padding: 15px 20px 0 30px;font-size: 12px;" valign="top">'+
                                                            '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                               '<tbody>'+
                                                                  '<tr>'+
                                                                     '<td class="js-property-title" style="font-weight:normal;font-size: 16px;">'+
                                                                     '</td>'+
                                                                  '</tr>'+
                                                                  '<tr>'+
                                                                     '<td class="js-property-description" style="font-weight:normal;font-size: 12px;  margin-top: 0 !important; margin-bottom: .5em !important;">'+
                                                                     '</td>'+
                                                                 '</tr>'+
                                                                 '<tr>'+
   				                                                   '<td class="bedrooms" style="color:#666666; font-weight:bold;"></td>'+
   				                                                  '</tr>'+
   				                                                  '<tr>'+
   				                                                   '<td class="baths" style="color:#666666; font-weight:bold;"></td>'+
   				                                                  '</tr>'+
   				                                                  '<tr>'+
   				                                                   '<td class="sqft" style="color:#666666; font-weight:bold;"></td>'+
   				                                                  '</tr>'+
   				                                                  '<tr>'+
   				                                                   '<td class="built" style="color:#666666; font-weight:bold;"></td>'+
   				                                                  '</tr>'+
                                                               '</tbody>'+
                                                            '</table>'+
                                                         '</td>'+
                                                      '</tr>'+
                                                   '</tbody>'+
                                                '</table>'+
                                             '</td>'+
                                             '<td width="3" height="15"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="3" height="15" border="0" /></td>'+
                                             '<td style="vertical-align: top;" valign="top" width="200">'+
                                                '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                   '<tbody>'+
                                                      '<tr>'+
                                                         '<td class="js-drop-zone" width="100%" height="200" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
         								                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
         								                              '<tr>'+
         								                                  '<td class="js-small-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here</td>'+
         								                             '</tr>'+
         								                           '</table>'+
      								                          '</td>'+
                                                      '</tr>'+
                                                      '<tr>'+
                                                         '<td style="line-height: 3px; font-size: 3px;" width="100%" height="3"> </td>'+
                                                      '</tr>'+
                                                      '<tr>'+
                                                       '<td class="js-drop-zone" width="100%" height="200" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
         								                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
         								                              '<tr>'+
         								                                  '<td class="js-small-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here</td>'+
         								                             '</tr>'+
         								                           '</table>'+
         								                         '</td>'+
                                                      '</tr>'+
                                                      '<tr>'+
                                                         '<td style="line-height: 3px; font-size: 3px;" width="100%" height="3"> </td>'+
                                                      '</tr>'+
                                                      '<tr>'+
                                                         '<td class="js-drop-zone" width="100%" height="200" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
         								                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
         								                              '<tr>'+
         								                                  '<td class="js-small-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here</td>'+
         								                             '</tr>'+
         								                           '</table>'+
         								                         '</td>'+
                                                      '</tr>'+
                                                      '<tr>'+
                                                         '<td style="line-height: 3px; font-size: 3px;" width="100%" height="3"> </td>'+
                                                      '</tr>'+
                                                      '<tr>'+
                                                         '<td class="js-drop-zone" width="100%" height="200" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
         								                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
         								                              '<tr>'+
         								                                  '<td class="js-small-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here</td>'+
         								                             '</tr>'+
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
                              '<tr>'+
                                 '<td style="padding: 10px 0 10px 30px;">'+
                                    '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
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
                                                                     '<td class="js-agent-photo" style="vertical-align: top;" valign="top" height="120"></td>'+
                                                                     '<td style="vertical-align: top; padding-left: 10px;" valign="top" width="100%">'+
                                                                       '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="font-size: 11px; color: #000000;font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;">'+
                                                                           '<tr>'+
                                                                            '<td class="js-agent-title" style=" font-size: 14px; color: #501e2f; margin-bottom: .25em !important; line-height: 1.15 !important; font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;margin-top: 0 !important;"> </td>'+
                                                                           '<tr>'+
                                                                           '<tr>'+
                                                                            '<td class="js-agent-email" style="text-decoration: underline;font-size: 11px; color: #000000; margin-bottom: .25em !important; line-height: 1.15 !important; font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;margin-top: 0 !important;"> </td>'+
                                                                           '<tr>'+
                                                                           '<tr>'+
                                                                            '<td class="js-agent-phoneM" style="font-size: 11px; color: #000000; margin-bottom: .25em !important; line-height: 1.15 !important; font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;margin-top: 0 !important;"> </td>'+
                                                                           '<tr>'+
                                                                           '<tr>'+
                                                                            '<td class="website" style="text-decoration: underline;font-size: 11px; color: #000000; margin-bottom: .25em !important; line-height: 1.15 !important; font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;margin-top: 0 !important;"> </td>'+
                                                                           '<tr>'+ 
                                                                              '<tr>'+
                                                                                 '<td style="padding-top: 6px;" height="20"><a href="#" target="_blank"><img style="border: none; color: #000000;" src="https://s3.amazonaws.com/gtsmedia/[81d0ffb6-e809-46d4-a4dc-ee674156e996]facebook.jpg" alt="Visit me on Facebook" width="20" height="20" border="0" /></a><img src="https://bhhsmarketingresource.com/assets/images/shim.gif" alt="" width="6" height="1" /><a href="#" target="_blank"><img style="border: none; color: #000000;" src="https://s3.amazonaws.com/gtsmedia/[2b561e75-37a4-4c0f-a3b8-68ef9c268c80]twitter.jpg" alt="Visit me on Twitter" width="20" height="20" border="0" /></a><img src="https://bhhsmarketingresource.com/assets/images/shim.gif" alt="" width="6" height="1" /><a href="#" target="_blank"><img style="border: none; color: #000000;" src="https://s3.amazonaws.com/gtsmedia/[728c731d-f6eb-4c6f-93aa-9b34d3856bfd]instagram.jpg" alt="Visit me on Instagram" width="20" height="20" border="0" /></a></td>'+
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
                                             '<td class="js-header-logo" style="padding: 5px 10px; text-align: center;" width="200"></td>'+
                                          '</tr>'+
                                       '</tbody>'+
                                    '</table>'+
                                 '</td>'+
                              '</tr>'+
                              '<tr>'+
                                 '<td style="background-color: #6d6e70; line-height: 30px; font-size: 30px;" bgcolor="#6d6e70" width="100%" height="30"> </td>'+
                              '</tr>'+
                           '</tbody>'+
                        '</table>'+
                     '</td>'+
                  '</tr>'+
               '</tbody>'+
            '</table>'+
            '<table style="background: #FFFFFF;" border="0" align="center" width="600" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
               '<tbody>'+
                  '<tr>'+
                     '<td style="line-height: 15px; font-size: 15px;" width="100%" height="15"> </td>'+
                  '</tr>'+
                  '<tr>'+
                     '<td>'+
                        '<table border="0" width="100%" cellspacing="0" cellpadding="0">'+
                           '<tbody>'+
                              '<tr>'+
                                 '<td width="108" height="25"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="108" height="25" border="0" /></td>'+
                                 '<td style="border-right: 1px solid #cdcdcd;" width="95" height="25"><a style="color: #444444;" href="#" target="_blank"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[71b53874-728e-42a1-927e-d5c01b8b7652]facebook (1).jpg" alt="Facebook Share" width="95" height="25" border="0" /></a></td>'+
                                 '<td style="border-right: 1px solid #cdcdcd;" width="91" height="25"><a style="color: #444444;" href="#" target="_blank"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[303bb354-59b2-49cc-ab26-1c33c953918b]twitter (1).jpg" alt="Tweet" width="91" height="25" border="0" /></a></td>'+
                                 '<td style="border-right: 1px solid #cdcdcd;" width="89" height="25"><a style="color: #444444;" href="#" target="_blank"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[dc9723b7-3e1e-4677-a5a1-a8c1d51245e4]linkedin.jpg" alt="Linkedin Share" width="89" height="25" border="0" /></a></td>'+
                                 '<td width="105" height="25"><a style="color: #444444;" href="#"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[9eeddf12-8e85-4dde-9ca2-98ec844f1afe]mail.jpg" alt="Forward" width="105" height="25" border="0" /></a></td>'+
                                 '<td width="109" height="25"><img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="109" height="25" border="0" /></td>'+
                              '</tr>'+
                           '</tbody>'+
                        '</table>'+
                     '</td>'+
                  '</tr>'+
                  '<tr>'+
                     '<td style="line-height: 10px; font-size: 10px;" width="100%" height="10"> </td>'+
                  '</tr>'+
               '</tbody>'+
            '</table>'+
            '<table style="background: #FFFFFF;" border="0" width="600" align="center" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
               '<tbody>'+
                  '<tr>'+
                     '<td height="10"> </td>'+
                  '</tr>'+
                  '<tr>'+
                     '<td class="address" style="color: #737373; font-size: 9px; line-height: 1.25em; font-family: Arial, Helvetica, sans-serif; text-align: center;" width="100%"></td>'+
                  '</tr>'+
                  '<tr>'+
                     '<td height="2"> </td>'+
                  '</tr>'+
                  '<tr>'+
                     '<td style="color: #737373; font-size: 8px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif;" width="100%">© 2015 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and the Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.® Information not verified or guaranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing Opportunity. <img style="height: 7px; vertical-align: top; display: inline;" src="https://mc.rltools.com/assets/client/bhhs/images/equalHousing.gif" alt="" height="7" /></td>'+
                  '</tr>'+
                  '<tr>'+
                     '<td height="15"> </td>'+
                  '</tr>'+
               '</tbody>'+
            '</table>'
         }