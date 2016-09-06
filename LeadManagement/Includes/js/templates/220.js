var template = {
  "version": 1.2,
   "documenttype":"newsletter",
   "templayouts": { 
      "agent": 0,
      "text": 0 
   },
    "imageasbackground": false,
    "multipleagents": true, // for layouts with multiple agents (value: true or false)
    "hasLayoutsInComponentsFolder": false,
    // "pdfsettings": {
    //     "page-height": "14.13in", // 1840px --> 130.2 Pixels/Inch
    //     "page-width": "8.63in",  //1124px
    //     "page-count": 1
    // },
    "wordsnumber": 200,
    "sections":[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"header", "name":"logo left"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"logo center"},
                 { "id":2, "active":false, "class":"js-activate-suboption", "type":"header", "name":"logo right"},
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
    changeHeaderLayout: function(layout, documentType) {
        var logo = $(".js-header-logo:visible");

        switch (layout) {
            case "0":
                logo.attr("align", "left");
                break;
            case "1":
                logo.attr("align", "center");
                break;
            case "2":
                logo.attr("align", "right");
                break;
        }
    },
    changeThemeLayout: function (layout,me) {
       
        var main = $(".js-main-table:visible");
        var backgroundModifier = main.find(".js-theme-modifier[modifier-type='background']"),
            textModifier = main.find(".js-theme-modifier[modifier-type='text']"),
            borderModifier = main.find(".js-theme-modifier[modifier-type='border']"),
            blue      = '#002B5E',
            burgundy  = '#791029',
            wineberry = '#4F1E42';

        switch (layout) {
            //marine blue
            case "0":
                backgroundModifier.attr("bgcolor", blue).css("background-color", blue);
                textModifier.css("color", blue);
                borderModifier.css("border-color", blue);
                me.companyLogo(me.agentData, ".js-header-logo", "white",'400px'); 
              //main.find($(".js-header-logo img").attr("height", "400px"));
                break;
            //burgundy
            case "1":
                backgroundModifier.attr("bgcolor", burgundy).css("background-color", burgundy);
                textModifier.css("color", burgundy);
                borderModifier.css("border-color", burgundy);
                me.companyLogo(me.agentData, ".js-header-logo", "white",'400px'); 
                break;
            //wine berry
            case "2":
                backgroundModifier.attr("bgcolor", wineberry).css("background-color", wineberry);
                textModifier.css("color", wineberry);
                borderModifier.css("border-color", wineberry);
                me.companyLogo(me.agentData, ".js-header-logo", "white",'400px'); 
                break;

        }
    },
    addData: function(generateBrochure, data) {
        var me = generateBrochure;

        var listingData = me.listingData;
        var agentData = (data != undefined) ? data : me.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;

        //add logo
        me.companyLogo(me.agentData, ".js-header-logo", "white", "400px");
        
        //add title
        el = main.find(".js-empty-this");
        var html = '';
        var br = '<br><br><br>';
        var x = [listingData.AddrCity, listingData.AddrDisplay, listingData.BathsCombined, listingData.Bedroom];
        for (i=0; i<x.length; i++){
            if (x[i]!= '' && x[i]!= null){
                if (i < 2) html += x[i] + br;
                if (i == 2) html += x[i+1] + ' Bed / ' + x[i] + ' Bath';
            }
        }
        el.append(html);

       
 
        // el = main.find(".js-property-address"); 
        // if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
        el = main.find(".address");
        (listingData.Address != '' && listingData.Address != null) ? el.text(listingData.Address) : el.remove();

        el = main.find(".Neighborhood");
        (listingData.Neighborhood != '' && listingData.Neighborhood != null) ? el.text(listingData.Neighborhood) : el.remove();

        el = main.find(".city");
        (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.text(listingData.AddrCity) : el.remove();

        el = main.find(".state");
        (listingData.AddrState != '' && listingData.AddrState != null) ? el.text(listingData.AddrState) : el.remove();


        el = main.find(".js-property-price");
        if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price + 'FS').css('font-size','24px');

        el = main.find(".mls");
        (listingData.IdMLS != '' && listingData.IdMLS != null) ? el.text("MLS#: " + listingData.IdMLS).css('font-size','18px') : el.remove();

        el = main.find(".js-property-bath");
        if (listingData.BathsCombined != '' && listingData.BathsCombined != null) el.html(listingData.BathsCombined + '<br><span style="font-size:18px"> BATHS</span>');

        el = main.find(".js-property-bed");
        if (listingData.Bedroom != '' && listingData.Bedroom != null) el.html(listingData.Bedroom + '<br><span style="font-size:18px"> BEDS</span>');

        el = main.find(".sqft");
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.html(listingData.SqFeetInteriorDisplay+' <br><span style="font-size:18px"> LIVING SQ FT</span>'): el.remove(); 

          el = main.find(".js-land-sqft");
          if (listingData.LotSizeDisplay < 1){

          el.html(listingData.LotSizeDisplay * 43560+ '<br><span style="font-size:18px">  LAND SQ FT</span>' );

          }else{

          (listingData.LotSizeDisplay != '' && listingData.LotSizeDisplay != null)? el.html(listingData.LotSizeDisplay+ '<br><span style="font-size:28px">  LAND SQ FT</span>'): el.remove(); 
        }

        //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
            me.flyerContent.propertyDetail = data;
            main.find($(".js-property-description")).html('<div>' + me.limitWords(data, me.template.wordsnumber) + '</div>');
        };

        //me.flyerContent.propertyDetail = "Active";
        //main.find($(".js-property-type")).html('<div class="js-edit-text edit-text small" data-type="text">Active</div>');

        //add agent details
        //me.addAgentData(agentData);

        if (agentData.IdWebsite == 533) {
        main.find($(".js-footer-disclaimer")).css("color","#FFFFFF");
        main.find($(".js-footer-disclaimer")).css("text-align","center");
        main.find($(".js-footer-disclaimer")).text("Warburg Realty Partnership LTD, as the Exclusive Agent, represents the seller of this property. All information in this document is from sources deemed reliable but is subject to errors, omissions, or changes without prior notice. No representation is made as to the accuracy of any information, including, without limitation, any description, amenities, floor plans, measurements or square footage. All information should be independently confirmed and any reliance is solely at buyer’s own risk. Real estate brokers and salespeople affiliated with Warburg Realty are independent contractors and are not employees of Warburg Realty. Equal Housing Opportunity");
        main.find($(".js-footer-disclaimer")).css("font-size","9px");
      }

       me.template.addAgentData(me, 0);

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
        (data.AgentPhoto != '' && data.AgentPhoneOffice != null) ? el.empty().attr("width", 90).html("<img src='" + me.generateImage(100, 130, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find(".js-agent-name");
        (data.AgentName != '' && data.AgentName != null) ? el.text(data.AgentName) : el.empty();
        el = mainEl.find(".js-agent-email");
        (data.AgentEmail != '' && data.AgentEmail != null) ? el.text(data.AgentEmail) : el.empty();
        el = mainEl.find(".js-agent-phoneM");
        (data.AgentPhonePrimary != '' && data.AgentPhonePrimary != null) ? el.text(data.AgentPhonePrimary) : el.empty();
        el = mainEl.find(".js-agent-title");
        (data.AgentTitle != '' && data.AgentTitle != null) ? el.text(data.AgentTitle) : el.empty();
      };

      
   },
    textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = '';

        content = el.find(".js-empty-this").html().replace(/<br\s*[\/]?>/gi, "\n");

        var html = '' +
            '<div class="js-edit-box edit-box small" style="min-height: 120px;"">' +
                '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
                '<div style="margin:4px 0">' + 
                    '<input class="js-radio-select" type="radio" name="option" option="0" value="In Contract"><label style="margin: 0 4px; vertical-align: text-bottom;">In Contract</label>' +
                    '<input class="js-radio-select" type="radio" name="option" option="1" value="Active"><label style="margin: 0 4px; vertical-align: text-bottom;">Active</label>' +
                    '<input class="js-radio-select" type="radio" name="option" option="2" value="Pending"><label style="margin: 0 4px; vertical-align: text-bottom;">Pending</label>' +
                    '<input class="js-radio-select" type="radio" name="option" option="3" value="Sold"><label style="margin: 0 4px; vertical-align: text-bottom;">Sold</label>' +
                '</div>' +
                '<div class="wrap-btn">' +
                    '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
                    '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
                '</div>' +
            '</div>';

        //avoid having multiple boxes opened
        if (typeof $(".js-edit-box") != undefined) {
            $(".js-edit-box").remove();
        };

        //generate box content
        $(".js-preview-area:visible").append(html);

        var val = $(".js-type-selector").attr("option");
        $($(".js-radio-select")[val]).prop('checked', true);

        //button events
        $('.js-cancel-editing').on('click', function () {
            $(".js-edit-box").remove();
        });

        $('.js-done-editing').on('click', function () {
            var text = $(".js-editing-textarea").val().replace(/\r\n|\r|\n/g , "<br>");
            var input = $("input[type=radio]:checked").val();
            var inputNo = $("input[type=radio]:checked").attr("option");
            $('.js-empty-this').empty().append(text);
            $('.js-type-selector').empty().attr("option", inputNo).text(input);
            $(".js-edit-box").remove();
        });
    },
"html":'<table class="js-main-table main-table" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif; background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">'+
   '<tr>'+
      '<td>'+
         '<table bgcolor="#FFF" class="js-main-container" width="650" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;" align="center" border="0" cellpadding="0" cellspacing="0">'+
            '<tr>'+
              '<td>'+
                '<table bgcolor="#FFF" width="650" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;" align="center" border="0" cellpadding="0" cellspacing="0">'+
                    '<tr class="js-content-section js-theme-modifier" modifier-type="background" style="background:#012B5D">'+
               '<td style="padding:14px">'+
                  '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D">'+
                     '<tr>'+
                        '<td width="50%" align="left" style="font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;padding-left: 21px;">'+
                           '<div style="font-size:13px;color:#ffffff"><span style="font-size:25px;">Featured Property</span><br>Portlock Classic</div>'+
                        '</td>'+
                        '<td class="js-header-logo" align="left" align="center" width="270" height="50" style="border:none;color:#FFFFFF;display:block"></td>'+
                     '</tr>'+
                  '</table>'+
               '</td>'+
                    '</tr>'+
                    '<tr>'+
               '<td>'+
                  '<table  width="100%" border="0" cellpadding="0" cellspacing="0" style="ffont-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;">'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="color:#A2ABB2;font-size:16px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;">'+
                              '<tr>'+
                                 '<td width="10%">&nbsp;</td>'+
                                 '<td>'+
                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="color:#A2ABB2;font-size:15px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;">'+
                                       '<tr>'+
                                          '<td width="25%" align="center" class="address" style="border-right:2px solid #A2ABB2;color:#A2ABB2;padding:5px 0px"></td>'+
                                          '<td width="25%" align="center" class="Neighborhood" style="border-right:2px solid #A2ABB2;color:#A2ABB2;padding:5px 0px"></td>'+
                                          '<td width="25%" align="center" class="city" style="border-right:2px solid #A2ABB2;color:#A2ABB2;padding:5px 0px"></td>'+
                                          '<td width="25%" align="center" class="state" style="border-right:2px solid #A2ABB2;color:#A2ABB2;padding:5px 0px"></td>'+
                                       '</tr>'+
                                    '</table>'+
                                 '</td>'+
                                 '<td width="10%">&nbsp;</td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                              '<tr>'+
                                 '<td align="center" class="js-drop-zone js-big-image" height="400" width="100%" style="background:#DDD;font-size:13px;color:#ffffff;display:block">Drop image here</td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                              '<tr>'+
                                 '<td><div><span>&nbsp;</span></div></td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                              '<tr>'+
                                 '<td width="15%">&nbsp;</td>'+
                                 '<td>'+
                                    '<table  width="100%" border="0" cellpadding="0" cellspacing="0" style="text-align:center;font-size:18px">'+
                                       '<tr>'+
                                          '<td align="center" class="js-property-bed" style="border-right:2px solid #A2ABB2;padding:0px 20px;color:#A2ABB2;"></td>'+
                                          '<td align="center" class="js-property-bath" style="border-right:2px solid #A2ABB2;padding:0px 20px;color:#A2ABB2;"></td>'+
                                          '<td align="center" class="sqft" style="border-right:2px solid #A2ABB2;padding:0px 20px;color:#A2ABB2;"></td>'+
                                          '<td align="center" class="js-land-sqft" style="border-right:2px solid #A2ABB2;padding:0px 20px;color:#A2ABB2;"></td>'+
                                       '</tr>'+
                                    '</table>'+
                                 '</td>'+
                                 '<td width="15%">&nbsp;</td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                              '<tr>'+
                                 '<td><div><span>&nbsp;</span></div></td>'+
                              '</tr>'+
                              '<tr>'+
                                 '<td><div><span>&nbsp;</span></div></td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="font-size:19px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;color:#A2ABB2;">'+
                              '<tr>'+
                                 '<td align="center" class="js-property-price"></td>'+
                              '</tr>'+
                              '<tr>'+
                                 '<td align="center" class="mls"></td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                              '<tr>'+
                                 '<td><div><span>&nbsp;</span></div></td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="text-align:center">'+
                              '<tr>'+
                                 '<td align="center" class="js-property-description" style="font-size:13px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;"></td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                              '<tr>'+
                                 '<td><div><span>&nbsp;</span></div></td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="background:#ffffff;">'+
                              '<tr>'+
                                '<td height="200" width="50%" style="padding-right:2px">'+
                                  '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                    '<tr>'+
                                      '<td align="center" class="js-drop-zone js-small-image" height="200" width="100%" style="background:#DDD;font-size:13px;color:#ffffff;display:block">Drop image here</td>'+
                                    '</tr>'+
                                  '</table>'+
                                  '</td>'+                                
                                '<td height="200" width="50%" style="padding-left:2px">'+
                                  '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                    '<tr>'+
                                      '<td align="center" class="js-drop-zone js-small-image" height="200" width="100%" style="background:#DDD;font-size:13px;color:#ffffff;display:block">Drop image here</td>'+
                                    '</tr>'+
                                  '</table>'+
                                  '</td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                              '<tr>'+
                                 '<td><div><span>&nbsp;</span></div></td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                              '<tr>'+
                                 '<td align="center" style="font-size:13px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;">'+
                                    '<div style="font-size:20px"><b>Explore Communities:Hawaii Kai</b></div>'+
                                    '<div style="text-align:center;font-size:13px">Hawaii Kai is Consistently one of Honolulu&#39;s most preferref address. It is home to designer estates, marina and excutive residences, and luxury high-rise condominiums and townhouse.</div>'+
                                    '<div style="text-align:center">Located on that island of Oahu, Hawaii Kai is the largest of several communities at the eastern end of the island the are was largely developed in the 1950s by Henry J.Kaiser who dreamt of crating a community where quality of life was reflected in every home and open space. Upscale and vibrant, Hawaii Kai includes the notable neighbothoods of mariners Ridge, Kalama valley,Queens Gate , Hahaione Valley, and the renowned Portlock.</div>'+
                                    '<div style="text-align:center">Hawaii Kai&#39;s residents enjoy a peaceful quiet, yet energetic place, with wide waterways and gently curving roads the lead to awe-inspiring vistas. Homes are built around a series of lagoons and canals lined with rock walls, and the community also ectends back into the several valleys and up their majestic riders.</div>'+
                                    '<div style="text-align:center">With its location on serene Maunalua Bay, activities such ad jet and water-skiling,boating, parasailing kayaking and fishing are plentiful. Some of Hawaii&#39;s most famous water spots are nearby: Hanauma Bay Nature Preserve, Halona Blowhole Lookout, Makapu&#39;s and Sandy Beach. There are also two golf courses. The valleys above Hawaii Kai invite hiking or a leisurely trek to the Koko Head Botanical Garden. Koko Head Crater offers magnificient views of surf breaks and the coastline  from its 646-foot summit as well as glimpses of the neighboring islands of Molokai and Lanai.</div>'+
                                    '<div style="text-align:center">The Koko Marina Center, Hawaii Kai Shopping Center and Hawaii Kai Towne Center provide the Hawaii Kai community with unique eateries, entertainment, waterfront dining, quaint boutique, gifr shops, national chain stores, financial institution, and convenience stores.</div>'+
                                 '</td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr">'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                              '<tr>'+
                                 '<td><div><span>&nbsp;</span></div></td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td valign="top" width="100%" style="word-break: break-all;background:#ffffff;">'+
                        '<table width="100%" cellpadding="0" cellspacing="0">'+
                          '<tr>'+
                          '<td width="50%" valign="top">'+
                           '<table valign="top" class="js-left-agent" align="left" width="100%" border="0" cellpadding="0" cellspacing="0">'+
                              '<tr>'+
                                 '<td align="left" valign="top" width="20%">'+
                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                       '<tr>'+
                                          '<td class="photo" align="left" valign="top" style="padding:0px 10px;"></td>'+
                                       '</tr>'+
                                    '</table>'+
                                 '</td>'+
                                 '<td class="js-font" align="left" style="text-align:left;color:#000000;font-size:12px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;" valign="bottom">'+
                                    '<div class="js-agent-name" ></div>'+
                                    '<div class="js-agent-title js-hidden-empty" style="display:none"></div>'+
                                    '<div class="js-agent-phoneM"></div>'+
                                    '<div class="js-agent-email" style="text-decoration:none;font-size:11px"></div>'+
                                 '</td>'+
                              '</tr>'+
                           '</table>'+
                           '</td>'+
                           '<td width="50%" valign="top">'+
                           '<table valign="top" class="js-right-agent" style="padding-left:5px;" align="right" width="100%" border="0" cellpadding="0" cellspacing="0">'+
                              '<tr>'+
                                 '<td class="js-font" align="right" style="padding:0 10px;color:#000000;font-size:12px;font-family: &#39;Lucida Sans Unicode&#39;,&#39;Lucida Grande&#39;,sans-serif;" valign="bottom">'+
                                    '<div class="js-agent-name"></div>'+
                                    '<div class="js-agent-title js-hidden-empty" style="display:none"></div>'+
                                    '<div class="js-agent-phoneM"></div>'+
                                    '<div class="js-agent-email" style="color:#000000;text-decoration:none;font-size:11px"></div>'+
                                 '</td>'+
                                 '<td align="left" valign="top">'+
                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                       '<tr>'+
                                          '<td class="photo" align="right" valign="top" style="padding:0px 10px;"></td>'+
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
                     '<tr style="background:#ffffff;">'+
                        '<td>'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                              '<tr>'+
                                 '<td><div><span>&nbsp;</span></div></td>'+
                              '</tr>'+
                           '</table>'+
                        '</td>'+
                     '</tr>'+
                     '<tr>'+
                        '<td class="js-footer-disclaimer">'+
                           '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="background:#012B5D">'+
                              '<tr>'+
                                 '<td valign="center" class="js-header-logo" width="200" height="43" style="text-align:center;padding-top:10px"></td>'+
                              '</tr>'+
                        '<tr>'+
                           '<td>'+
                              '<table width="100%"  border="0" cellpadding="0" cellspacing="0">'+
                              '<tr>'+
                                 '<td>'+
                                    '<table width="100%"  border="0" cellpadding="0" cellspacing="0">'+
                                       '<tr>'+
                                          '<td width="30%">&nbsp;</td>'+
                                          '<td width="40%">'+
                                             '<table width="100%"  border="0" cellpadding="0" cellspacing="0" style="text-align:center">'+
                                                '<tr>'+
                                                   '<td width="13%" align="right"><img src="https://s3.amazonaws.com/gtsmedia/[00d02f99-ce62-4750-a0e4-71a5c7edfc88]fb.png" ></td>'+
                                                   '<td width="13%%" valign="center"><img src="https://s3.amazonaws.com/gtsmedia/[cd92716c-f8f3-46c4-a559-6c0d6fd4ad81]printer.png"></td>'+
                                                   '<td width="13%" align="left"><img src="https://s3.amazonaws.com/gtsmedia/[71af8781-76e2-49e0-87d9-764132817fd0]201518723_r9_c2.jpg"></td>'+
                                                '</tr>'+
                                             '</table>'+
                                          '</td>'+
                                          '<td width="30%">&nbsp;</td>'+
                                       '</tr>'+
                                    '</table>'+
                                 '</td>'+
                              '</tr>'+
                              '<tr>'+
                                 '<td style="font-size: 9px;color: #ffffff;text-align:center">'+
                                    '<div>KAHALA OFFICE:42&nbsp;|&nbsp;|&nbsp;Waialae Avenue Suite 100&nbsp;|&nbsp;Honolulu. HI 96816&nbsp;| t 808.735.2411&nbsp;| f808.739.4411&nbsp;|&nbsp;<a href="www.listsothebysrealty.com" style="color:#ffffff;text-decoration:none">www.listsothebysrealty.com</a></div>'+
                                 '</td>'+
                              '</tr>'+
                              '<tr>'+
                                 '<td align="center" style="font-size: 9px;color: #ffffff;">'+
                                    '<div>Each Office is independently Owned and Operated.the above information was gathered from sources deemed releable but is not guaranted by LIST Sotheby&#39;s International Realty ot its agents. All square footage is approximate and may not match tax office records.</div>'+
                                 '</td>'+
                              '</tr>'+
                              '<tr>'+
                                 '<td><div><span>&nbsp;</span></div></td>'+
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
                '</table>'+
              '</td>'+
            '</tr>'+
          '</table>'+
      '</td>'+
   '</tr>'+
'</table>'
}