var template = {                   
  "version": 1.1,                  //version 1.1
  "documenttype":"newsletter",     //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": false,
  "wordsnumber": false,            //when set to false we do not limit the words number; this can be false or a number
  "sections":[
   {//header
      "active":true,
      "subsections":[
         {
            "title":"layouts",
            "layouts":[
               { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"Default Image"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Using Shape - #1"},
               { "id":2, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Using Shape - #2"},
               { "id":3, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Using Shape - #3"},
               { "id":4, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Ultra Clean - #1"},
               { "id":5, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Ultra Clean - #2"},
               { "id":6, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Solid Color - Gray"},
               { "id":7, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Solid Color - Cyan"},
               { "id":8, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Solid Color - Magenta"},
               { "id":9, "active":false, "class":"js-activate-suboption", "type":"header", "name":"Cutouts - Cyan"},
               { "id":10,"active":false, "class":"js-activate-suboption", "type":"header", "name":"Cutouts - Gray"}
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
            "layouts": false
         }
      ]
   },
   {//themes
      "active":false,
      "subsections":[
         {
            "title":"layouts",
            "layouts": false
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
    addData: function(generateBrochure, data) {
        var me = generateBrochure;
        var listingData = me.listingData;
        var agentData = (data != undefined) ? data : me.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;


        if (me.agentDataCustom.length > 1){
           main.find(".js-right-agent").css("background-color", "#D4D6D5");
        }else if(me.agentDataCustom.length == 1){
           main.find(".js-left-agent").css("background-color", "#D4D6D5");
        }
        
        //adding listing location 
        el = main.find(".js-property-address");
        var html = '';
        var data = [listingData.Address, listingData.AddrCity, listingData.AddrStateAbbr];
        for (i=0; i<data.length; i++){
          if (data[i] != '' && data[i] != null){
            html += (i == 0) ? data[i] : ', ' + data[i];
          }
        };
        el.html(html);

        //add property description
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
            me.flyerContent.propertyDetail = data;

            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">'+data+'</div>');

        //listing details
        el = main.find(".js-listing-info");
        var html = '';
        var x = ['MLS Number:', 'Bedrooms:', 'Bathroom:', 'Approx. SqFt:', 'Property Type:', 'Offered at:'];
        var y = [listingData.IdMLS, listingData.Bedroom, listingData.BathsCombined, listingData.SqFeetInteriorDisplay, listingData.DecodePropertyType, listingData.Price ];
        for (i=0; i < x.length; i++){
         if (y[i] != '' && y[i] != null){
            html += '<tr><td width="50%" style="font-size: 13px; color:#6F6F71; font-weight: 600; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; padding:5px 0;">' + x[i] + '</td>' +
                        '<td width="50%" style="font-size: 13px; color:#6F6F71; font-weight: 600; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;;">' + y[i] + '</tr></td>';
         }
        };
        el.empty().append(html);

        //add agent details
        //me.addAgentData(agentData);

        //adding footer logo
        me.companyLogo(me.agentData, ".js-footer-logo", "white");
    },
    
    changeHeaderLayout: function(layout, documentType){
        var img = $(".js-header-logo:visible img");

        var headerImgs = [
          "https://s3.amazonaws.com/gtsmedia/[6a4cfc66-6992-4a9e-9c43-c43e0050bc6d]justlisted.png",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Shape-1.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Shape-2.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Shape-3.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-UltraClean-1.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-UltraClean-2.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Color-Gray.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Color-Cyan.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Color-Magenta.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Solid-Cutout-1.jpg",
          "https://s3.amazonaws.com/xcelerate-us/assets/douglaselliman/DouglasElliman-JustListed-Solid-Cutout-2.jpg"
        ];

        var src = headerImgs[0];

        try
        {
          src = headerImgs[parseInt(layout)];
        }catch(ex)
        {
          console.log("headerImgs index - out of bound");
        }

        img.attr("src", src);        
    },
    addAgentData : function (generateBrochure, layout) {
      var me = generateBrochure;
      var main = $(".js-main-table:visible");

      //TODO: rdumitrescu review and refactor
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
        $($(".js-activate-suboption[element='agent']")[0]).parent().before('<li class="js-not-available" style="text-transform:lowercase">not available</li>');
      };

      function generateAgentData(mainEl, data){
        el = mainEl.find(".photo");
        (data.AgentPhoto != '' && data.AgentPhoneOffice != null) ? el.empty().attr("width", 100).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find(".js-agent-name");
        (data.AgentName != '' && data.AgentName != null) ? el.text(data.AgentName) : el.empty();
        el = mainEl.find(".js-agent-title");
        (data.AgentTitle != '' && data.AgentTitle != null) ? el.text(data.AgentTitle) : el.empty();
        el = mainEl.find(".js-agent-email");
        (data.AgentEmail != '' && data.AgentEmail != null) ? el.text(data.AgentEmail) : el.empty();
        el = mainEl.find(".js-agent-phoneM");
        (data.AgentPhonePrimary != '' && data.AgentPhonePrimary != null) ? el.text(data.AgentPhonePrimary) : el.empty();
      };

      //add website
      el = main.find($(".js-website"));
      if (me.agentData.WebsiteURL != '' && el != undefined && me.agentData.WebsiteURL != null) {
        el.find('a').attr("href", 'http://' + me.agentData.WebsiteURL).text(me.agentData.WebsiteURL);
      };

      me.companyLogo(me.agentData, ".js-header-logo", "white");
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
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
      '<tr>'+
        '<td>'+
            '<table bgcolor="#FFF" class="js-main-container" width="600" align="center" border="0" cellpadding="0" cellspacing="0">'+

                '<tr>'+
                    '<td valign="top" style="padding:20px 10px 10px;">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                          '<tr>' +
                            '<td valign="top">'+
                              '<table border="0" cellpadding="0" cellspacing="0" width="100%">'+
                                '<tbody>'+
                                  '<tr>'+
                                    '<td class="js-header-logo"><img src="https://s3.amazonaws.com/gtsmedia/[6a4cfc66-6992-4a9e-9c43-c43e0050bc6d]justlisted.png" width="100%" /></td>'+
                                  '</tr>'+
                                '</tbody>'+
                              '</table>'+
                              '</td>'+
                          '</tr>' +  
                          '<tr>' +
                            '<td class="js-property-address" style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; color:#4DB9D5; text-transform: uppercase; font-size: 18px;"></td>' +
                          '</tr>' + 
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr class="js-images">'+
                    '<td valign="top" style="padding:0 10px;">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                            '<tr>'+
                                '<td class="js-drop-zone js-big-image" height="350" width="580" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                    'Drop image here'+
                                '</td>'+
                            '</tr>'+
                            '<tr>'+
                                '<td valign="top">'+
                                    '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                        '<tr>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="130" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="130" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                            '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="130" width="100%">'+
                                                    '<tr>'+
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                    '</tr>'+
                                                '</table>'+
                                            '</td>'+
                                        '</tr>'+
                                    '</table>'+
                                '</td>'+
                            '</tr>'+
                        '</table>'+
                    '</td>'+
                '</tr>'+

                '<tr>'+ 
                    '<td valign="top" style="padding: 20px 10px 50px;">'+
                      '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                        '<tr>'+ 
                          '<td valign="top" width="47%" style="padding-right:3%;">' +
                            '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +
                              '<tr style=""><td style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; font-weight: 600; font-size: 13px; padding-bottom: 2px; color: #6F6F71;border-bottom: 1px solid #6F6F71;">DESCRIPTION</td></tr>' +
                              '<tr style="color: #6F6F71;"><td style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; padding-top: 2px; color: #6F6F71; line-height: 15px;" class="js-property-description"></td></tr>' +
                            '</table>' +
                          '</td>' +
                          '<td valign="top" width="47%" style="padding-left:3%;">' +
                            '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                              '<tr><td>' +
                                '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                                  '<tr>'+ 
                                  '<td>' +
                                '<table class="js-left-agent" width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                                  '<tr>'+ 
                                   '<td class="js-agent-photo" width="80" height="102" style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; padding:0 5px 0 0" valign="top"></td>' +
                                    '<td valign="top" style="padding-top:10px;padding-left:5px;">' +
                                      '<div class="js-agent-name" style="font-size: 14px; font-weight: bold; color:#6F6F71; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; text-transform: uppercase; padding-bottom: 5px;"></div>' +
                                      
                                      '<div class="js-agent-title js-hidden-empty" style="font-size:12px; color:#6F6F71; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; display: none;"></div>' +

                                      '<div class="js-agent-phone" style="font-size: 12px; color:#6F6F71; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;;"></div>' +
                                      '<div class="js-agent-email" style="font-size: 12px; color:#6F6F71; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                      '</tr>' +
                                    '</table>' +
                                    '</td>' +
                                  '</tr>' +
                                  '<tr>'+ 
                                  '<td>' +
                                '<table class="js-right-agent" width="100%" border="0" cellspacing="0" cellpadding="0">' +  
                                  '<tr>'+ 
                                   '<td class="js-agent-photo" width="80" height="102" style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; padding:0 5px 0 0" valign="top"></td>' +
                                    '<td valign="top" style="padding-top:10px;padding-left:5px;">' +
                                      '<div class="js-agent-name" style="font-size: 14px; font-weight: bold; color:#6F6F71; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; text-transform: uppercase; padding-bottom: 5px;"></div>' +
                                      
                                      '<div class="js-agent-title js-hidden-empty" style="font-size:12px; color:#6F6F71; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; display: none;"></div>' +

                                      '<div class="js-agent-phone" style="font-size: 12px; color:#6F6F71; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;;"></div>' +
                                      '<div class="js-agent-email" style="font-size: 12px; color:#6F6F71; font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                      '</tr>' +
                                    '</table>' +
                                    '</td>' +
                                  '</tr>' +
                                '</table>' +
                              '</td></tr>' +
                              '<tr>' +
                                '<td>' +
                                  '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +
                                    '<tr style=""><td style="font-weight: 600; font-size: 13px; padding-bottom: 2px; padding-top:10px; color: #6F6F71;border-bottom: 1px solid #6F6F71;">LISTING INFO</td></tr>' +
                                    '<tr><td>' +
                                      '<table class="js-listing-info" width="100%" border="0" cellspacing="0" cellpadding="0"></table>' +
                                    '</td></tr>' +
                                  '</table>' +
                                '</td>' +
                              '</tr>' +
                            '</table>' +
                          '</td>' +
                        '</tr>'+
                      '</table>' +
                    '</td>'+ 
                '</tr>'+

                '<tr>'+
                  '<td style="padding:0 10px 30px">' +
                    '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +
                      '<tr>' +
                        '<td width="60%"><span style="font-family:&#39;Segoe UI&#39;, Arial, &#39;sans-serif&#39;; color:#6F6F71; font-size: 22px; font-weight: bold;">ASK</span><span style="color:#4DB9D5; font-size: 22px; font-weight: bold;">ELLIMAN.COM</span></td>' +
                        '<td width="40%" class="js-footer-logo"></td>' +
                      '</tr>' +
                    '</table>' +
                '</tr>'+
            '</table>'+
        '</td>'+ 
      '</tr>'+
    '</table>'
}