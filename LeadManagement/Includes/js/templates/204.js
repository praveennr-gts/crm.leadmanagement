var template = {
    "documenttype": "newsletter", //specify document type (value: flyer or newsletter)
    "templayouts": {
        "agent": 0, // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
        "text": 0 // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
    },
    "imageasbackground": false,
    "multipleagents": false, // for layouts with multiple agents (value: true or false)
    "layouts": [{
        "name": "header", // name of the option and the available layouts
        "layouts": ''
    }, {
        "name": "image",
        "layouts": ''
    }, {
        "name": "text",
        "layouts": ''
    }, {
        "name": "agent",
        "layouts": ''
    }, {
        "name": "footer",
        "layouts": [{
            "id": 0,
            "name": "logo right"
        }, {
            "id": 1,
            "name": "logo left"
        }]
    }, {
        "name": "theme",
        "layouts": [{
            "id": 0,
            "name": "marine blue"
        }, {
            "id": 1,
            "name": "burgundy"
        }, {
            "id": 2,
            "name": "wine berry"
        }]
    }],
    addData: function(generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        var main = $(".js-main-table:visible");
        var el = undefined;
        var me = generateBrochure;

        me.addAgentData(agentData);
        me.addCustomDetails(listingData);

        //adding header logo
        me.companyLogo(me.agentData, ".js-header-logo", "white");

        //adding listing data 
      
        el = main.find(".js-property-addrdisplay");
        (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.html(listingData.AddrDisplay): el.remove();
        el = main.find(".js-city");
        (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.html(listingData.AddrCity): el.remove();
        el = main.find(".js-property-price");
        (listingData.Price != '' && listingData.Price != null) ? el.html(listingData.Price): el.remove();
        el = main.find(".js-short-address");
        (listingData.Address != '' && listingData.Address != null) ? el.html(listingData.Address + ' - '): el.remove();
        el = main.find(".js-advertiser-name");
        (listingData.AdvertiserName != '' && listingData.AdvertiserName != null) ? el.text(listingData.AdvertiserName): el.remove();


        //adding agent data

        el = main.find(".js-website");
        (agentData.WebsiteURL != '' && agentData.WebsiteURL != null) ? el.find('a').attr("href", 'http://' + agentData.WebsiteURL).text(agentData.WebsiteURL): el.empty();

        var text = listingData.Price != '' ? 'Now Offered at ' + listingData.Price : '';
        main.find($(".js-address-price")).html(text);

        //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
           // me.flyerContent.propertyDetail = data;
            //main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
            main.find($(".js-property-description")).text(me.limitWords(data, me.template.wordsnumber));
        };




        //adding footer logo
        me.companyLogo(me.agentData, ".js-footer-logo", "white");
    },
    changeAgentLayout: function(layout, documentType) {
        var photo = $(".js-agent-photo:visible");
        var details = $(".js-agent-details:visible");

        switch (layout) {
            case "0":
                photo.before(details);
                break;
            case "1":
                details.before(photo);
                break;
        }
    },
    changeFooterLayout: function(layout, documentType) {
        var info = $(".js-footer-information:visible");
        var logo = $(".js-footer-logo:visible");

        switch (layout) {
            case "0":
                logo.before(info);
                logo.css("text-align", "right");
                info.css("text-align", "left");
                break;
            case "1":
                info.before(logo);
                logo.css("text-align", "left");
                info.css("text-align", "right");
                break;
        }
    },
    "html": '<table class="js-main-table main-table" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' +
            '<tr>'+
                '<td>'+
                    '<div align="center">' +
                      ' <table border="0" cellspacing="0" cellpadding="0" width="600" >' +
                            '<tr>' +
                                '<td style="padding: 10px">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                        '<tr width="100%" >' +
                                            '<td style="padding:0;font-family:Arial,sans-serif;font-size:12pt;color:#003366;text-align:center"><b>Click any image below for more information and stunning photography!</b>' +
                                            '</td>' +
                                        '</tr>' +
                                    '</table>' +
                                '</td>' +
                            '</tr>' +
                        '</table>' +
                     '</div>'+
                '</td>'+
            '</tr>' +

            '<tr>'+
                '<td>'+
                    '<div align="center">'+
                         '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF"> ' +
                                '<tr>'+
                                    '<td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px; padding:0">Drop image here'+
                                    '</td>'+
                                '</tr>' +
                        '</table>'+
                    '</div>'+
                '</td>'+
            '</tr>' +



        '<tr>'+
            '<td > <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background:#002349;">' +
                '<tr>' +
                    '<td style="border:none; padding:10px 20px">' +
                        '<div style="font-size:18px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">' +
                            '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                '<tr>' +   
                                  '<td class="js-left-agent" style="text-align:left; padding-right:5px" width="290">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                       '<td align="left" class="js-property-addrdisplay" valign="middle" style=" padding: 5px 0;"></td>' +                                                                     
                                       '</tr>' +
                                     '</table>' + 
                                   '</td>' +
                                    '<td width="40%" valign="middle" class="js-theme-modifier" modifier-type="text" style="color: #002B5E; text-align:right">'+
                                        '<div class="js-address-price" style="color: #FFFFFF; font-size: 18px; font-weight: 600; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>'+
                                    '</td>' +
                                '</tr>' +
                            '</table>' +
                        '</div>' +
                    '</td>' +
                '</tr>' +
            '</td>'+
        '</tr>' +

            '<tr>' +
                '<td style="padding: 10px 0 0;text-align: justify;bgcolor:#FFF;margin: 0 0 5px">' +
                    '<div align="center">' +
                        '<table border="0" cellspacing="0" cellspacing="0" width="600" bgcolor="#FFF" style="background-color:#FFF">' +
                            '<td valign="top" width="99%">' +
                                '<div class="js-property-description" style="text-align: justify;color:#001F50; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:14px; margin:5px 10px 5px 5px; padding-top: 5px; padding-bottom: 5px;">'+
                                '</div>' +
                            '</td>' +
                        '</table>' +
                    '</div>' +
                '</td>' +
            '</tr>' +

        '<tr  style="bgcolor:#FFF;">' +
            '<td style="margin: 0 0 5px;">' +
                '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFFFFF" style="background-color:#FFF">' +
                    '<tr>' +
                        '<td class="js-small-image" width="50" style="padding: 4px 2px 0 2px;">' +
                             '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                    '</td>' +
                                '</tr>' +
                              '</table>' +
                        '</td>' +
                       '<td class="js-small-image" width="50%" style="padding: 4px 3px 0 2px;">' +
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                     '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                     '</td>' +
                                '</tr>' +
                            '</table>' +
                        '</td>' +
                    '</tr>' +
                '</table>' +
            '</td>' +
        '</tr>' +

         '<tr  style="bgcolor:#FFF;">' +
            '<td style="margin: 0 0 5px;">' +
                '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFF" style="background-color:#FFF">' +
                    '<tr>' +
                        '<td class="js-small-image" width="50%" style="padding: 4px 2px 0 2px;">' +
                             '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                    '</td>' +
                                '</tr>' +
                             '</table>' +
                        '</td>' +
                         '<td class="js-small-image" width="50%" style="padding: 4px 3px 0 2px;">' +
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                '</tr>' +
                         '</table>' +
                        '</td>' +
                    '</tr>' +
                '</table>' +
            '</td>' +
        '</tr>' +

        '<tr>' +
            '<td style="margin: 0 0 5px;">' +
                 '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFF" style="background-color:#FFF">' +
                    '<tr>' +
                        '<td class="js-small-image" width="50%" style="padding: 4px 2px 0 2px;">' +
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                     '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                     '</td>' +
                                '</tr>' +
                            '</table>' +
                        '</td>' +
                        '<td class="js-small-image" width="50%" style="padding: 4px 3px 0 2px;">' +
                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                                '<tr>' +
                                     '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                     '</td>' +
                                '</tr>' +
                            '</table>' +
                        '</td>' +
                    '</tr>' +
                '</table>' +
             '</td>' +
        '</tr>' +

        '<tr>'+
            '<td style="padding: 10px 0 0"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background:#002349;">' +
                '<tr>' +
                    '<td style="border:none; padding:10px 20px">' +
                        '<div style="font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">' +
                            '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                '<tr>' +   
                                  '<td class="js-left-agent" style="text-align:left; padding-right:5px" width="290">'+
                                    '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                      '<tr>' +
                                       '<td align="left" class="js-agent-photo" valign="middle" style=" padding: 5px 0;"></td>' +                             
                                        '<td align="left" valign="middle" width="auto" style="padding-left:6px;">' +
                                            '<div class="js-agent-name" style="color: #FFFFFF; font-size: 15px; font-weight: 600; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>'+
                                            '<div class="js-agent-email" style="color: #FFFFFF; font-size: 15px; word-break: break-all; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                            '<div class="js-agent-phoneM" style="color: #FFFFFF; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                            '<div class="js-agent-phoneO" style="color: #FFFFFF; font-size: 15px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>' +
                                        '</td>' +
                                       '</tr>' +
                                     '</table>' + 
                                   '</td>' +
                                    '<td width="40%" valign="middle" class="js-footer-logo js-theme-modifier" modifier-type="text" style="color: #002B5E; text-align:right">'+
                                    '</td>' +
                                '</tr>' +
                            '</table>' +
                        '</div>' +
                    '</td>' +
                '</tr>' +
            '</td>'+
        '</tr>' +
    '</table>'
}