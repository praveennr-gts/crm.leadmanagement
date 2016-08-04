var template = {
  "version": 1.1,                   //version 1.1
  "documenttype": "flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": {
      "agent": 0,                   //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
      "text": 0                     //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,           //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
      "page-height": "14.13in",     //1840px --> 130.2 Pixels/Inch
      "page-width": "8.63in",       //1124px
      "page-count": 1
  },
  "hasLayoutsInComponentsFolder": false,
  "wordsnumber": 160,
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
                me.companyLogo(me.agentData, ".js-header-logo", "white",'550px'); 
              //main.find($(".js-header-logo img").attr("height", "550px"));
                break;
            //burgundy
            case "1":
                backgroundModifier.attr("bgcolor", burgundy).css("background-color", burgundy);
                textModifier.css("color", burgundy);
                borderModifier.css("border-color", burgundy);
                me.companyLogo(me.agentData, ".js-header-logo", "white",'550px'); 
                break;
            //wine berry
            case "2":
                backgroundModifier.attr("bgcolor", wineberry).css("background-color", wineberry);
                textModifier.css("color", wineberry);
                borderModifier.css("border-color", wineberry);
                me.companyLogo(me.agentData, ".js-header-logo", "white",'550px'); 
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
        me.companyLogo(me.agentData, ".js-header-logo", "black", "550px");
        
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
 
        el = main.find(".js-property-address");
        if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
        el = main.find(".js-property-price");
        if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);
        el = main.find(".js-property-bath");
        if (listingData.BathsCombined != '' && listingData.BathsCombined != null) el.text(listingData.BathsCombined + ' Bath');
        el = main.find(".js-property-bed");
        if (listingData.Bedroom != '' && listingData.Bedroom != null) el.text(listingData.Bedroom + ' Bed');

        //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
            me.flyerContent.propertyDetail = data;
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
        };

        //me.flyerContent.propertyDetail = "Active";
        //main.find($(".js-property-type")).html('<div class="js-edit-text edit-text small" data-type="text">Active</div>');

        //add agent details
       // me.addAgentData(agentData);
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
    "html": '<table class="main-table js-main-table" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' +
        '<tr>' +
         '<td>' +
            '<table bgcolor="#FFF" class="js-main-container" width="1124" height="1840" align="center" border="0" cellpadding="0" cellspacing="0">' +

                '<tr class="js-content-section js-theme-modifier" height="135" modifier-type="background">' +
                    '<td valign="middle" style="padding: 30px 55px 5px;">' +
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                            '<tr>' +
                                '<td class="js-header-logo" valign="middle" align="center" style="border:none;color:#FFFFFF;"></td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                '</tr>' +

        '<tr class="js-content-section js-content-body">' +
            '<td style="padding: 20px 1%; vertical-align: top;">' +
                '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                 '<tr>' +
                //Image column
                '<td width="100%" style="vertical-align:top;">' +
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                        '<tr>' +
                            '<td class="js-drop-zone js-big-image" height="800" bgcolor="#DDD" align="center" style="color:#FFFFFF;">' +'Drop image here' +
                            '</td>' +
                        '</tr>' +

                        //agent details
                        '<tr>' +
                            '<td style="padding:60px 0;"> ' +
                                '<table width="100%" border="0" cellpadding="0" cellspacing="0"> ' +
                                    '<tr><td width="100%" class="js-property-address" style="padding-bottom: 20px; font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 40px; color: #000; text-align: center;"></td></tr>' +
                                    '<tr>' +
                                        '<td>' +
                                            '<table width="100%" border="0" cellpadding="0" cellspacing="0"> ' +
                                                '<tr>' +
                                                    '<td width="25%" style="padding:10px 20px 10px 0; font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; text-align: right; border-right:2px solid #000" valign="top">' +
                                                        '<table width="100%" border="0" cellpadding="0" cellspacing="0"> ' +
                                                            '<tr> ' +
                                                                '<td align="right" style="font-size: 20px; color: #000;">' +
                                                                    //edit zone #1
                                                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; text-align: right; font-size: 26px; color: #000;">'+
                                                                        '<tr>' +
                                                                            '<td class="js-edit-text edit-text" type="custom">' +
                                                                                '<div class="js-empty-this" style="text-align: right; width:100%"></div>' +
                                                                            '</td>' +
                                                                        '</tr>' +
                                                                        '<tr>' +
                                                                            '<td>' +
                                                                                '<br><br>' +
                                                                                '<div class="js-type-selector" option="0" style="color: #FF0000; font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 40px; text-align:right;">In Contract</div>' +
                                                                                '<br><br>' +
                                                                                '<div class="js-property-price" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 45px; color: #000; "></div>'+
                                                                                '<br>' +
                                                                                '<div style="text-align: right; font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 17px; font-weight: 600; font-style: italic;color: #1D1B25;">Local Expertise. Global Exposure.</div>' +
                                                                            '</td>' +
                                                                        '</tr>' +
                                                                    '</table> ' +
                                                                '</td> ' +
                                                            '</tr>' +
                                                        '</table> ' +
                                                    '</td> ' +
                                                    '<td width="64%" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 23px; color: #000;" valign="top"> ' +
                                                        '<table valign="top" width="100%" border="0" cellpadding="0" cellspacing="0" style="color: #000;"> ' +
                                                            '<tr> ' +
                                                                '<td valign="top" height="520" style="padding:0 0 0 10px;">' +
                                                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                                        '<tr><br></tr>' +
                                                                        '<tr><td class="js-property-description" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; text-align:left; font-size: 22px; line-height: 1.1; color: #000; padding:10px 0;"></td></tr>' +
                                                                    '</table>' +
                                                                '</td> ' +
                                                            '</tr>' +
                                                            //agent details
                                                            '<tr>' +
                                                                '<td width="100%" style="padding:0px 0px 0 10px; word-break: break-all;">' +
                                                                '<table cellspacing="0" cellpadding="0">' +
                                                                '<tr>' +
                                                                '<td>' +
                                                                    '<table class="js-left-agent" align="left" width="50%" border="0" cellpadding="0" cellspacing="0">' +
                                                                        '<tr>' +
                                                                            '<td align="left" valign="middle">' +
                                                                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                                                    '<tr>' +
                                                                                        '<td class="photo" align="left" valign="middle" style="padding:0 0 0 0;"></td>' +
                                                                                    '</tr>' +
                                                                                '</table>' +
                                                                            '</td>' +
                                                                            '<td class="js-font" align="left" style="text-align:left; padding:0 10px;" valign="middle">' +
                                                                                '<div class="js-agent-name" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 20px; color:#000;"></div>' +

                                                                                 '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color:#000; display: none;"></div>' +

                                                                                '<div class="js-agent-phoneM" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color: #000;"></div>' +
                                                                                '<div class="js-agent-email" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 18px; color: #000; word-break: normal;"></div>' +
                                                                            '</td>' +
                                                                        '</tr>' +
                                                                    '</table>' +
                                                                    '</td>' +
                                                                    '<td>' +
                                                                    '<table align="right" cellspacing="0" cellpadding="0">' +
                                                                    '<tr>' +
                                                                    '<td valign="middle">' +
                                                                    '<table class="js-right-agent" align="left" width="50%" border="0" cellpadding="0" cellspacing="0">' +
                                                                        '<tr>' +
                                                                            '<td align="left" valign="middle" style="padding-left:150px">' +
                                                                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                                                    '<tr>' +
                                                                                        '<td class="photo" align="left" valign="middle" style="padding:0;"></td>' +
                                                                                    '</tr>' +
                                                                                '</table>' +
                                                                            '</td>' +
                                                                            '<td class="js-font" align="left" style="text-align:left; padding:0 10px;" valign="middle">' +
                                                                                '<div class="js-agent-name" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 20px; color:#000;"></div>' +

                                                                                 '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color:#000; display: none;"></div>' +
                                                                                 
                                                                                '<div class="js-agent-phoneM" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 22px; color: #000;"></div>' +
                                                                                '<div class="js-agent-email" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 18px; color: #000; word-break: normal;"></div>' +
                                                                            '</td>' +
                                                                        '</tr>' +
                                                                    '</table>' +
                                                                       '</td>' +
                                                                        '</tr>' +
                                                                    '</table>' +
                                                                    '</td>' +
                                                                    '</tr>' +
                                                                    '</table>' +
                                                                '</td>' +
                                                            '</tr>' +
                                                        '</table> ' +
                                                    '</td>' +
                                                '</tr>' +
                                            '</table>' +
                                        '</td>' +
                                    '</tr> ' +
                                '</table>' +
                            '</td> ' +
                        '</tr> ' +
                    '</table>' +
                '</td>' +

                '</tr>' +
            '</table>' +
        '</td>' +
    '</tr>' +
'</table>'
}