var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": false,
  "multipleagents": false,
  "hasLayoutsInComponentsFolder": false,
  "sections":[
   {//header
      "active":true,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"logo left"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"logo right"}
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
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"footer", "name":"centered"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"footer", "name":"left aligned"}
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
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;

        var text = listingData.Price != '' ? 'Offered at ' + listingData.Price : '';
        main.find($(".js-address-price")).html(listingData.AddressDisplay + '<br>' + text);
        main.find($(".js-property-details")).attr('href', listingData.SeoURL);
        main.find($(".js-property-description")).html(listingData.CommentsLong);
        
        el = main.find(".js-property-description");
          if (agentData.IdWebsite == 242) {
            var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
                me.flyerContent.propertyDetail = data;
                el.html(data); } 
         if (agentData.IdWebsite == 525) {
          main.find($(".js-address-price")).html(listingData.AddressDisplay +", Belize"+ '<br>' + text);
         }

        //add agent photo
        el = main.find($(".js-agent-photo"));
        el.empty();
        if (agentData.AgentPhoto != '') {
            el.html("<img src='" + me.generateImage(100, 140, agentData.AgentPhoto) + "'/>");
        } else {
            el.remove();
        };

        //add agent name
        el = main.find($(".js-agent-name"));
        el.empty();
        if (agentData.AgentName != '' && el != undefined && agentData.AgentName != null) {
            var url = (agentData.AgentUrl != '') ? agentData.AgentUrl : '#';
            el.append(agentData.AgentName);
            el.attr("href", url);
        };

        el = main.find(".js-agent-title");
        (agentData.AgentTitle != '' && agentData.AgentTitle != null) ? el.text(agentData.AgentTitle) : el.empty();

        el = main.find($(".js-agent-email"));
        el.empty();
        if (agentData.AgentEmail != '' && el != undefined && agentData.AgentEmail != null) {
            el.append(agentData.AgentEmail).attr("href", 'mailto:' + agentData.AgentEmail);
        };

        el = main.find($(".js-agent-phoneM"));
        el.empty();
        if (agentData.AgentPhonePrimary != '' && el != undefined && agentData.AgentPhonePrimary != null) {
            el.append('M: ' + agentData.AgentPhonePrimary);
        };

        el = main.find($(".js-agent-phoneO"));
        el.empty();
        if (agentData.AgentPhoneOffice != '' && el != undefined && agentData.AgentPhoneOffice != null) {
            el.append('O: ' + agentData.AgentPhoneOffice);
        };


el = main.find(".js-website");
        el.empty();
        (agentData.AgentUrl != '' && el != undefined && agentData.AgentUrl != null)? el.append(agentData.AgentUrl).attr("href", agentData.AgentUrl): el.remove(); 

        //    var parser = document.createElement('a');
        // parser.href = listingData.SeoURL;           
        // el = main.find(".js-website");
        // el.empty();
        // (agentData.WebsiteURL != '' && el != undefined && agentData.WebsiteURL != null)? el.append(agentData.WebsiteURL).attr("href", 'http://' + agentData.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);

        $(".js-footer:visible").html(listingData.AdvertiserName);

        me.companyLogo(me.agentData, ".js-header-logo", "white");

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
               if (me.currentTemplateId == "201"){ 
                    name.show().css('font-weight','bold');
                    name.show().css('color','#666');
                    photo.show().removeClass("js-hidden-empty");
                    cell.hide().addClass("js-hidden-empty");
                }
                    break;
                case "1":
                 if (me.currentTemplateId== "201"){ 
                    name.show().css('font-weight','bold');
                    name.show().css('color','#666666');
                    photo.hide().addClass("js-hidden-empty");
                    cell.show().removeClass("js-hidden-empty");                     
                }
                break;
            };

            me.modifySource($(this), $(".js-agent-content"), "active");
        });

        if (agentData.IdWebsite == 525) {
           main.find($(".js-header-title")).css("color","#666666");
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
    changeAgentLayout : function (layout, documentType) {
      var photo = $(".js-agent-photo:visible");
      var details = $(".js-agent-details:visible");
      var right = $(".js-right-agent");
      var left = $(".js-left-agent");
      var agentphoto = $(".js-agent-photo");

      switch (layout) {
          case "0":
              photo.before(details);
              agentphoto.css("visibility", "visible").removeClass("js-agent-photo");
              break;
          case "1":
              details.before(photo);
              agentphoto.css("visibility", "hidden").addClass("js-hidden-empty");
              break;
      }
    },
   "html": '<table class="js-main-table main-table" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' + 
      '<tr>' +
        '<td>' +
          '<table bgcolor="#FFFFFF" class="js-main-container" width="600" align="center" border="0" cellpadding="0" cellspacing="0">' +
            '<tr>'+
            '<td bgcolor="#E9E9E9">'+
            '<div align="center">'+
            '<table class="js-header js-theme-modifier" modifier-type="background" bgcolor="#002349" border="0" cellspacing="0" cellpadding="0" width="600" style="background-color:#002349">'+
            '<tr>' +
            '<td>' +
              '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                  '<tr width="100%">' +
                      '<td  class="js-header-logo" width="300" style="border:none;margin: 0; padding: 10px;">' +
                          '<a href="#" target="_blank"></a>' +
                      '</td>' +
                      '<td class="js-header-title" width="300" align="center" style="margin:0; padding:10px;font-family: times new roman,times,serif; font-size: 18px; color:#FFF;">' +
                          'NEW REALESTATE LISTING' +
                      '</td>' +
                  '</tr>' +
              '</table>' +
            '</td>' +
            '</tr>' +

            '</table>' +
            '</div>'+
            '</td>'+
            '</tr>'+

            '<tr bgcolor="#E9E9E9"> <td style="padding: 0 0 10px">'+
            ' <div align="center">'+
            '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF"> '+

            '<tr>'+
            '<td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; padding:0">Drop image here</td>'+
            '</tr>'+

            '<tr>'+
            '<td style="padding:25px 25px 20px">'+
            '<p style="line-height:27.0pt">'+
            '<span class="js-address-price" style="font-size:20.5pt; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; color:#666666">'+
            '</span>'+
            '</p>'+
            '</td>'+
            '</tr>'+

            '<tr>'+
            '<td style="padding: 0 25px 15px">' + 
            '<p style="line-height:15.0pt">' + 
            '<span class="js-property-description" style="font-size:9.0pt; font-family:&#39;Arial&#39;,&#39;sans-serif&#39;; color:#777777"></span>' + 
            '<br><br>' + 
            '<div><a class="js-property-details" href="" style="font-size:9.0pt; text-decoration:underline; font-family:&#39;Arial&#39;,&#39;sans-serif&#39;; color:#195D93;">To view the property website please click here!</a>'+
            '</div>'+
            '</p>' + 
            '</td>'+
            '</tr>'+

            '</table>'+
            '</div>'+
            '</td>'+
            '</tr>'+

            '<tr bgcolor="#E9E9E9">'+
            '<td style="margin: 0 0 10px">'+
            '<div align="center">'+
            '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF"> <tr> <td valign="top" style="border:none; border-top:dotted #DDDDDD 1px; padding:0"> <table border="0" cellspacing="0" cellspacing="0" width="100%">'+
            '<tr>'+
            '<td style="padding:20px">'+
            '<table border="0" cellspacing="0" cellspacing="0">'+
            '<tr>'+
            '<td class="js-agent-photo" width="80" height="140" valign="top" style="padding-right:10px;"></td>'+
            '<td class="js-agent-details" style="padding:1px; vertical-align: top">'+
              '<h2 style="margin:0 0 0px;">' + 
                '<span><a class="js-agent-name" target="_blank" style="font-size:20px;text-decoration:none; line-height:120%; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:normal"></a>'+
                '</span>'+
              '</h2>'+
               
               '<span style="font-size:9.0pt; font-family:&#39;Arial&#39;,&#39;sans-serif&#39;;">'+
                  '<span>' +
                    '<div class="js-agent-title" style="font-family:&#39;Arial&#39;,&#39;sans-serif&#39;;"></div>' + 
                     '<div class="js-agent-phoneM" style="font-family:&#39;Arial&#39;,&#39;sans-serif&#39;;"></div>'+
                     '<div class="js-agent-phoneO" style="font-family:&#39;Arial&#39;,&#39;sans-serif&#39;;"></div>'+
                    '<div><a class="js-agent-email" href="" style="text-decoration:none; font-family:&#39;Arial&#39;,&#39;sans-serif&#39;;"></a></div>'+
                   
                  '</span>' +
               '</span>' + 

               '<div style="font-size:9.0pt; margin-top:5px; font-family:&#39;Arial&#39;,&#39;sans-serif&#39;;">'+
                 '<a class="js-website" href="" style="text-decoration:none;">'+
                '</a>'+
               '</div>'+
               '<br>'+
            '</td>'+
            '</tr>'+
            '</table>'+
            '</td>'+
            '</tr>'+
            '</table>'+
            '</td>'+
            '</tr>'+
            '</table>'+
            '</div>'+
            '</td>'+
            '</tr>'+
            '<tr bgcolor="#E9E9E9">'+
            '<td style="padding: 10px 0 0" class="js-footer-list">'+
            '<div align="center">'+
            '<table border="0" cellspacing="0" cellspacing="0" width="600" style="background:#F4F4F4;">'+
            '<tr>'+
            '<td colspan="2" style="border:none; padding:15px 20px">'+
            '<div class="js-footer " style="font-size:15px; font-family:&#39;Arial&#39;,&#39;sans-serif&#39;; color:#195D93; text-align:center">'+
            '</div>'+
            '</td>'+
            '</tr>'+

            '<tr>'+
            '<td valign="top" bgcolor="#002349">' +
            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFF"  width="600">' +  
              '<tr class="js-footer2" valign="middle" >' +

              '</tr>' +
            '</table>' +
            '</td>' +
            '</tr>'+
                 '</table>'+
               '</div>'+
             '</td>'+
           '</tr>'+
         '</table>'+
       '</td>'+
     '</tr>'+
'</table>'
}