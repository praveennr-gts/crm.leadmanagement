var template = {
    "documenttype": "flyer", //specify document type (value: flyer or newsletter)
    "templayouts": {
        "agent": 0, // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
        "text": 0 // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
    },
    "imageasbackground": false,
    "multipleagents": true, // for layouts with multiple agents (value: true or false)
    "pdfsettings": {
        "page-height": "14.13in", //1124px
        "page-width": "8.63in", // 1840px --> 130.2 Pixels/Inch
        "page-count": 1
    },
    "wordsnumber": 200,
    "layouts": [{
        "name": "header",
        "layouts": [{
            "id": 0,
            "name": "logo left"
        }, {
            "id": 1,
            "name": "logo center"
        }, {
            "id": 2,
            "name": "logo right"
        }]
    }, {
        "name": "image",
        "layouts": ''
    }, {
        "name": "text",
        "layouts": ''
    },{
         "name":"agent",
         "layouts":[
            {
               "id":0,
               "name":"two agents"
            },
            {
               "id":1,
               "name":"one agent"
            }
         ],
         "content":[
            {
               "id":0,
               "name":"standard a"
            },
            {
               "id":1,
               "name":"standard b"
            }
         ]
      }, {
        "name": "footer",
        "layouts": ''
    }, {
        "name": "theme",
        "layouts":[
            {
               "id":0,
               "name":"marine blue"
            },
            {
               "id":1,
               "name":"burgundy"
            },
            {
               "id":2,
               "name":"wine berry"
            }
         ]
    }],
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
        
        el = main.find(".js-property-addressdisp");
        if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) el.text(listingData.AddrDisplay);
        el = main.find(".js-property-address");
        if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
        el = main.find(".js-property-city");
        if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity);
        el = main.find(".js-property-price");
        if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);
        el = main.find(".js-property-bath");
        if (listingData.BathsCombined != '' && listingData.BathsCombined != null) el.text(listingData.BathsCombined + ' Bath');
        el = main.find(".js-property-bed");
        if (listingData.Bedroom != '' && listingData.Bedroom != null) el.text(listingData.Bedroom + ' Bed');
        el = main.find(".js-property-bedbath");
        if (listingData.Bedroom != '' || listingData.Bedroom != null || listingData.BathsCombined != '' || listingData.BathsCombined != null) el.text(listingData.BathsCombined + ' Bath / ' + listingData.Bedroom + ' Bed');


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
    generateTemplateContent: function(me) {
        //for "Save as template" case
        var mainTable = $(".js-main-table:visible");
        var flyer = false;

        mainTable.after('<div class="js-final-template js-remove-main final-template">' + mainTable.parent().clone().html() + '</div>');
        var source = $(".js-final-template");

        /* if (source.find($(".photo")).html() == ''){
            source.find($(".photo")).remove();
        };*/

        this.handleLogo(source.find($(".js-header-logo img").attr("height", "130px")));

        //change image dimensions and main containers size
        source.find(".js-content-section").attr("height", "auto");
        source.find(".js-main-container").attr("width", "640");
        source.find(".js-big-image").attr("height", "200");
        source.find(".js-big-image img").attr({
            "width": "390",
            "height": "200"
        });
      


        //change font size
        source.find(".js-property-bathbed, .js-property-bath , .js-property-bed").css("font-size", "22px");
        source.find(".js-property-address, .js-property-price").css("font-size", "22px");
         source.find(".js-font-bottom span, .js-font-bottom div").css("font-size", "11px");
        source.find(".js-font-small").css("font-size", "8px");

        me.resizeAgentImage();
        me.templateContent = source.html();
    },
    textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = '';

        content = el.find(".js-empty-this").html()/*.replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "")*/;

        var html = '' +
            '<div class="js-edit-box edit-box small" style="min-height: 120px;"">' +
                '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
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

        //button events
        $('.js-cancel-editing').on('click', function () {
            $(".js-edit-box").remove();
        });

        $('.js-done-editing').on('click', function () {
            var text = $(".js-editing-textarea").val().replace(/\r\n|\r|\n/g , "<br/>");
            $('.js-empty-this').empty().append(text);
            $(".js-edit-box").remove();
        });
    },
    handleLogo: function(el) {
        //change svg to png, compatibility reasons
        if (el.attr("src")) {
            el.attr("src", el.attr("src").substr(0, el.attr("src").lastIndexOf(".")) + ".png");
        }
        //change logo width and height
        el.attr({
            "height": "auto",
            "width": "280px"
        });
        el.parent().parent().attr("height", "auto");
    },
    "html": '<table class="main-table js-main-table" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' +
        '<tr>' +
         '<td>' +
            '<table bgcolor="#FFF" class="js-main-container" width="1124" align="center" border="0" cellpadding="0" cellspacing="0">' +

                '<tr class="js-content-section js-theme-modifier" height="135" modifier-type="background">' +
                    '<td valign="middle" style="padding: 30px 55px 5px;">' +
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                            '<tr>' +
                                '<td class="js-header-logo" valign="middle" align="center" style="border:none;color:#FFFFFF;"></td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                '</tr>' +

        '<tr class="js-content-section js-content-body" height="1205">' +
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
                                                    '<td width="22%" style="padding:10px 20px 10px 0; font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; text-align: right; border-right:2px solid #000" valign="top">' +
                                                        '<table width="100%" border="0" cellpadding="0" cellspacing="0"> ' +
                                                            '<tr> ' +
                                                                '<td align="right" style="font-size: 20px; color: #000;">' +
                                                                    //edit zone #1
                                                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; text-align: right; font-size: 22px;">'+
                                                                        '<tr>' +
                                                                            '<td class="js-edit-text edit-text" type="custom">' +
                                                                                '<div class="js-empty-this" style="text-align: right;">' +
                                                                                    '<div class="js-text-box js-property-city" style="text-align: right; font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 26px; color: #000; padding:7px 0px; "></div>' +
                                                                                    '<br><br>' +
                                                                                    '<div class="js-text-box js-property-addressdisp" style="text-align: right; font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 26px; color: #000;padding:7px 0px; "></div>' +
                                                                                    '<br><br>' +
                                                                                    '<div class="js-text-box js-property-bedbath" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; text-align: right; font-size: 26px;color: #000;padding:7px 0px; "></div>' +
                                                                                    '<br><br>' +
                                                                                    '<div class="js-text-box" style="color: #FF0000; font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 40px; text-align:right;padding:10px 0px;">ACTIVE</div>' +
                                                                                    '<br><br>' +
                                                                                    '<div class="js-text-box js-property-price" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 45px; color: #000; padding:7px 0px;"></div>'+
                                                                                    '<br>' +
                                                                                    '<div class="js-text-box" style="text-align: right; font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 17px; font-weight: 600; font-style: italic;color: #1D1B25; padding:7px 0px; ">Local Expertise. Global Exposure.</div>' +
                                                                                 '</div>' +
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
                                                                '<td valign="top" style="padding:0 0 0 10px;">' +
                                                                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                                        '<tr><br></tr>' +
                                                                        '<tr><td class="js-property-description" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; text-align:left; font-size: 22px; line-height: 1.1; color: #000; padding:10px 0;"></td></tr>' +
                                                                    '</table>' +
                                                                '</td> ' +
                                                            '</tr>' +
                                                            //agent details
                                                            '<tr>' +
                                                                '<td width="100%" style="padding:20px 0px 20px 15px; word-break: break-all;">' +
                                                                    '<table class="js-left-agent" align="left" width="50%" border="0" cellpadding="0" cellspacing="0">' +
                                                                        '<tr>' +
                                                                            '<td align="left" valign="middle">' +
                                                                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                                                    '<tr>' +
                                                                                        '<td class="photo" align="left" valign="middle" style="padding:0;"></td>' +
                                                                                    '</tr>' +
                                                                                '</table>' +
                                                                            '</td>' +
                                                                            '<td class="js-font" align="left" style="text-align:left;" valign="middle">' +
                                                                                '<div class="js-agent-name" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-weight:bold; font-size: 18px; color:#000;"></div>' +
                                                                                '<div class="js-agent-phoneM" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 18px; color: #000;"></div>' +
                                                                                '<div class="js-agent-email" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 16px; color: #000; word-break: break-word;"></div>' +
                                                                            '</td>' +
                                                                        '</tr>' +
                                                                    '</table>' +

                                                                    '<table class="js-right-agent" style="padding-left:5px;" align="left" width="50%" border="0" cellpadding="0" cellspacing="0">' +
                                                                        '<tr>' +
                                                                            '<td align="left" valign="middle">' +
                                                                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                                                                                    '<tr>' +
                                                                                        '<td class="photo" align="left" valign="middle" style="padding:0;"></td>' +
                                                                                    '</tr>' +
                                                                                '</table>' +
                                                                            '</td>' +
                                                                            '<td class="js-font" align="left" style="text-align:left;" valign="middle">' +
                                                                                '<div class="js-agent-name" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-weight:bold; font-size: 18px; color:#000;"></div>' +
                                                                                '<div class="js-agent-phoneM" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 18px; color: #000;"></div>' +
                                                                                '<div class="js-agent-email" style="font-family:&#39;Palatino Linotype&#39;,&#39;Book Antiqua&#39;,Palatino, serif; font-size: 16px; color: #000; word-break: break-word;"></div>' +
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