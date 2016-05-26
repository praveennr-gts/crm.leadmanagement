var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": true,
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
        
        el = main.find(".address");
        el.empty();
        (listingData.AddressDisplay != '' && listingData.AddressDisplay != null) ? el.text(listingData.AddressDisplay) : el.remove();

        el = main.find(".price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text("OFFERED AT " + listingData.Price) : el.remove();
        
        el = main.find(".mls");
        el.empty();
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text( listingData.IdMLS) : el.empty();
        
        el = main.find(".bedrooms");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text( listingData.Bedroom) : el.empty();
        
        el = main.find(".baths");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text(listingData.BathsCombined) : el.empty();
        
        el = main.find(".built");
        el.empty();
        (listingData.BuiltYear != '' && listingData.BuiltYear != null) ? el.text(listingData.BuiltYear) : el.empty(); 

        el = main.find(".lot");
        el.empty();
        (listingData.LotSizeDisplay != '' && listingData.LotSizeDisplay != null) ? el.text(listingData.LotSizeDisplay) : el.empty(); 
        
        el = main.find(".sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay+" sq.ft"): el.empty(); 
        
        var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".website");
        el.empty();
        (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname); 

        me.companyLogo(me.agentData, ".js-header-logo", "white");
        console.log(agentData);
        me.addAgentData(agentData);
   },
   "html":
          '<table class="main-table js-main-table" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; background-color:#FFF;" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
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
                                                            '<td style="font-size: 28px; font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; color: #FFF;line-height: 1 !important;text-align: center;text-transform: uppercase; padding-top: 15px;" valign="top" bgcolor="#501e2f" width="100%">NEW LISTING'+
                                                            '</td>'+
                                                         '</tr>'+
                                                         '<tr>'+
                                                            '<td style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 18px;color: #FFF;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1 !important;text-align: center;text-transform: uppercase; padding-bottom: 15px;">Incredible home on scenic Westbury Lake'+
                                                            '</td>'+
                                                         '</tr>'+
                                                      '</table>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td style="line-height: 6px; font-size: 6px;" width="100%" height="3">'+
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
                                                                        '<td class="js-small-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                               '<td width="6" height="10">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="6" height="10" border="0" />'+
                                                               '</td>'+
                                                               '<td class="js-drop-zone" width="196" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                                                  '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                                                                     '<tr>'+
                                                                        '<td class="js-small-image" align="center" bgcolor="#DDD" height="100%" width="100%" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:12px;">Drop image here'+
                                                                        '</td>'+
                                                                     '</tr>'+
                                                                  '</table>'+
                                                               '</td>'+
                                                               '<td width="6" height="10">'+
                                                                  '<img style="display: block;" src="https://s3.amazonaws.com/gtsmedia/[83ff1d13-fb3b-4bba-aabf-39c111d1ae1f]shim.gif" alt="" width="6" height="10" border="0" />'+
                                                               '</td>'+
                                                               '<td class="js-drop-zone" width="196" height="140" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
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
                                                   '<td class="address" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 13px;color: #501E2F;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1 !important;text-align: center;text-transform: uppercase;letter-spacing: 1.5px;vertical-align: middle;" valign="middle" width="100%" height="40">'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td>'+
                                                         '<table style="border-collapse: collapse;" border="0" width="100%" cellspacing="0" cellpadding="0">'+
                                                               '<tr  bgcolor="#58585A" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 11px;color: #FFF;margin-top: 0px !important; margin-bottom: 0px !important;line-height: 1 !important;text-align: center; vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;background-color: #58585A !important; height: 22px;">'+
                                                                  '<td>BEDROOMS'+
                                                                  '</td>'+
                                                                  '<th style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 11px;color: #FFF;margin-top: 0px !important; margin-bottom: 0px !important;line-height: 1 !important;text-align: center; vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;background-color: #58585A !important; height: 22px;">BATHROOMS'+
                                                                  '</th>'+
                                                                  '<th style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 11px;color: #FFF;margin-top: 0px !important; margin-bottom: 0px !important;line-height: 1 !important;text-align: center; vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;background-color: #58585A !important; height: 22px;">SQUARE FEET'+
                                                                  '</th>'+
                                                                  '<th style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 11px;color: #FFF;margin-top: 0px !important; margin-bottom: 0px !important;line-height: 1 !important;text-align: center; vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;background-color: #58585A !important; height: 22px;">LOT'+
                                                                  '</th>'+
                                                                  '<th style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 11px;color: #FFF;margin-top: 0px !important; margin-bottom: 0px !important;line-height: 1 !important;text-align: center; vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;background-color: #58585A !important; height: 22px;">MLS NUMBER'+
                                                                  '</th>'+
                                                               '</tr>'+
                                                            
                                                               '<tr bgcolor="#E5ECF1" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;font-size: 14px;color: #58585A;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1 !important;text-align: center;height: 28px;vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;font-weight: bold;background-color: #E5ECF1 !important;">'+
                                                                  '<td class="bedrooms" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;font-size: 14px;color: #58585A;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1 !important;text-align: center;height: 28px;vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;font-weight: bold;background-color: #E5ECF1 !important;">'+
                                                                  '</td>'+
                                                                  '<td class="baths" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;font-size: 14px;color: #58585A;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1 !important;text-align: center;height: 28px;vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;font-weight: bold;background-color: #E5ECF1 !important;">'+
                                                                  '</td>'+
                                                                  '<td class="sqft" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;font-size: 14px;color: #58585A;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1 !important;text-align: center;height: 28px;vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;font-weight: bold;background-color: #E5ECF1 !important;">'+
                                                                  '</td>'+
                                                                  '<td class="lot" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;font-size: 14px;color: #58585A;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1 !important;text-align: center;height: 28px;vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;font-weight: bold;background-color: #E5ECF1 !important;">'+
                                                                  '</td>'+
                                                                  '<td class="mls" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;font-size: 14px;color: #58585A;margin-top: 0px !important;margin-bottom: 0px !important;line-height: 1 !important;text-align: center;height: 28px;vertical-align: middle;border-right: 1px solid #FFF;border-left: 1px solid #FFF;font-weight: bold;background-color: #E5ECF1 !important;">'+
                                                                  '</td>'+
                                                               '</tr>'+
                                                         '</table>'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td class="price" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 15px;color: #501E2F;margin-top: 0px !important;margin-bottom: 0.35em !important;line-height: 1.15 !important;text-align: center; vertical-align: top; padding: 15px 20px 0.35em 20px;" valign="top" width="100%">'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td class="js-property-description" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 12px;color: #58585A; margin-top: 0px !important; margin-bottom: 0.35em !important; line-height: 1.5 !important; text-align: center; vertical-align: top; padding: 0 20px 15px 20px;" valign="top" width="100%">'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td style="background-color: #501e2f; padding: 10px 0 10px 30px;" bgcolor="#501e2f">'+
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
                                                                                       '<td class="js-agent-photo" style="vertical-align: top;" valign="top" height="120">'+
                                                                                       '</td>'+
                                                                                       '<td style="vertical-align: top; padding-left: 10px;" valign="top" width="100%">'+
                                                                                          '<table width="100%" cellpadding="0" cellspacing="0" border="0" style="font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; font-size: 11px;color: #FFF;margin-top: 0px !important;margin-bottom: 0.35em !important;line-height: 1.15 !important;">'+
                                                                                             '<tr>'+
                                                                                                '<td class="js-agent-name" style="font-size: 15px;color: #FBECD6;">'+
                                                                                                '</td>'+
                                                                                             '<tr>'+
                                                                                             '<tr>'+
                                                                                                '<td class="js-agent-title" style="text-decoration: none; ">'+
                                                                                                '</td>'+
                                                                                             '<tr>'+
                                                                                             '<tr>'+
                                                                                                '<td class="js-agent-phoneM" >'+
                                                                                                '</td>'+
                                                                                             '<tr>'+
                                                                                             '<tr>'+
                                                                                                '<td class="js-agent-phoneO" >'+
                                                                                                '</td>'+
                                                                                             '<tr>'+
                                                                                             '<tr>'+
                                                                                                '<td class="js-agent-email" style="text-decoration: none; ">'+
                                                                                                '</td>'+
                                                                                             '<tr>'+
                                                                                             
                                                                                             '<tr>'+
                                                                                                '<td class="website" style="text-decoration: underline;">'+
                                                                                                '</td>'+
                                                                                             '<tr>'+
                                                                                             '<tr>'+
                                                                                                '<td style="padding-top: 6px;" height="20">'+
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
                                                               '<td class="js-header-logo" style="padding: 10px 10px;vertical-align: middle;" valign="middle" width="180">'+
                                                               '</td>'+
                                                            '</tr>'+
                                                         '</tbody>'+
                                                      '</table>'+
                                                   '</td>'+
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
                                          '<table style="background: #FFFFFF;" border="0" width="600" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
                                             '<tbody>'+
                                                '<tr>'+
                                                   '<td height="10">'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td class="js-agent-address" style="color: #737373; font-size: 9px; line-height: 1.25em; font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;; text-align: center;" width="100%">'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td height="2">'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td style="color: #737373; font-size: 8px; line-height: 1.25em !important;font-family: &#39;Arial&#39;, &#39;Helvetica&#39;, &#39;sans-serif&#39;;" width="100%"  class="js-footer2">'+
                                                   '</td>'+
                                                '</tr>'+
                                                '<tr>'+
                                                   '<td height="15">'+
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

                '<td>'+
              '</tr>'+
           '</tbody>'+
        '</table>'
      }