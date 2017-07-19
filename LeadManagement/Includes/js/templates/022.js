var template = {
  "version": 1.2, //version 1.2; 
  "documenttype": "flyer", //specify document type (value: flyer or newsletter)
  "templayouts": {
    "agent": 0, //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0 //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true, //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height": "17.13in", //height per page 1031px - 4 pages //after refactoring 1)1027px, 2)1028px 3)1027px 4)1028px
    "page-width": "11.13in",
    "page-count": 2
  },
  "compatibleWithPM2": true, 
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{
    name: 'BentonSans-Book',
    file: 'BentonSans-Book.otf'
  }],
  "menu": {
    "header": false,
    "image": false,
    "text": false,
    "agent": {
      "active": true,
      "layout": {
        "options": [{
            "id": 0,
            "active": true,
            "name": "1 agent"
          },
          {
            "id": 1,
            "active": false,
            "name": "2 agents"
          }
        ]
      }
    },
    "footer": false,
    "theme": false,
    "page": false
  },
  addData: function(me, data, selector) {
    var listingData = me.listingData;
    var agentData = (data != undefined) ? data : me.agentData;
    var main = selector;
    var parser = document.createElement('a');
    parser.href = listingData.SeoURL;


    if (agentData.IdWebsite == 346) {
      main.find("#address-detail").html('<td valign="middle" width="50%" align="left"><table width="100%"><tr><td class="js-edit-text edit-text" type="custom" style="border:none; color: rgba(255, 255, 255, 0.8); line-height: 10pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 25pt; height: 45px;"><div class="js-property-addressnew"></div></td></tr><tr><td class="js-edit-text edit-text" type="custom" style="border:none; color: rgba(255, 255, 255, 0.8); line-height: 10pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20pt; height: 45px;"><div class="js-property-address1"></div></td></tr></table></td> <td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;"></td>');
    } else {
      main.find("#address-detail").html('<td class="js-edit-text edit-text disclaimer1"  type="custom" valign="middle" width="50%" align="left" style="border:none; color: rgba(255, 255, 255, 0.8); line-height: 10pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;;"><div class="js-property-address1 js-disclaimer"></div></td><td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;"></td>');
    };
    if (agentData.IdWebsite == 514) {
      main.find(".js-disclaimer").html('<div style="margin:0;padding:0;width:100%!important;line-height:100%!important; "><table border="0" cellspacing="0" cellpadding="0" align="center" width="100%"><tbody><tr><td style="color:#ffffff; font-size: 10px; line-height: 1.25em !important; font-family: Arial, Helvetica, sans-serif; padding: 20px;text-align:justify;word-spacing:1px;">&copy;2016 BHH Affiliates, LLC. Real Estate Brokerage Services are offered through the network member franchisees of BHH Affiliates, LLC. Most franchisees are independently owned and operated. Berkshire Hathaway HomeServices and the Berkshire Hathaway HomeServices symbol are registered service marks of HomeServices of America, Inc.&reg; Information not verified or guaranteed. If your property is currently listed with a Broker, this is not intended as a solicitation. Equal Housing Opportunity.<img style="height:7px; vertical-align:top; display:inline;padding-right: 5px;" idfile="4191" src="https://s3.amazonaws.com/gtsmedia/[31843626-3004-406e-afae-277afa95752c]equalHousing.gif" title="equalHousing.gif" height="7"/><img style="height:7px; vertical-align:top; display:inline;" idfile="4192" src="https://s3.amazonaws.com/gtsmedia/[686de13a-6cd1-47ff-a8ae-4a5048d3f972]Realtor_logo.png" title="Realtor_logo.png" height="7"/></td></tr></tbody></table></div>');
      main.find(".disclaimer1").removeClass("js-edit-text edit-text");
    } else if(agentData.IdWebsite == 346) {
      main.find("#js-footer").html('<td valign="middle" width="50%" align="left" style="border:none; color: rgba(255, 255, 255, 0.8); line-height: 10pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 10pt;"><div>T© MMXI Sotheby`s International Realty Affiliates LLC. A Realogy Complany. Al Rights Reserved. Sotheby`s International Realty® is a registered trademark licensed to Sotheby`s International Realt Affiliates LLC. An Equal Opportunity Company. Equal Housing Oppotunity. If your property is listed with a real estated broker, please disregard. It is not our intention to solicit the oferings of other real estate brokers. we are happy to work with them and cooperate fully.</div></td><td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;"></td>');
    } else {
      main.find("#js-footer").html('<td class="js-edit-text edit-text disclaimer1"  type="custom" valign="middle" width="50%" align="left" style="border:none; color: rgba(255, 255, 255, 0.8); line-height: 10pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;;"><div class="js-property-address1 js-disclaimer"></div></td><td class="js-header-logo" valign="middle" width="50%" height="100" align="right" style="border:none;color:#FFFFFF;"></td>');
    }

    el = main.find(".js-property-addressnew");
    el.text(listingData.Address);
    //Todo this for CLM-2036
    el = main.find(".js-property-address1");
    el.text(listingData.Address + ', ' + listingData.AddrCity + ', ' + listingData.AddrStateAbbr + ' ' + listingData.AddrZip);

    el = main.find(".js-property-url");
    el.append(parser.hostname);

    if (agentData.IdWebsite == 552) {
      main.find("#js-theme-color-change").css("background-color", "rgb(22, 115, 120) !important");
      main.find(".js-theme-color-change").css("background-color", "rgb(22, 115, 120) !important");
    }

    me.template.addAgentData(me, undefined, selector);
    me.addCustomDetails(listingData);
    me.companyLogo(me.agentData, ".js-header-logo", "white", "400", "90px");
  },
  addAgentData: function(me, undefined, selector) {
    var section = selector.find(".js-agents:visible");
    //use as default the listing agent data (if that is available)
    //we should add options to let the user choose which agent info to select
    var d = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData];
    var n = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? d.length * 2 : d.length,
      i;

    var options = {
      sections: {
        right: {
          name: '',
          phone: '',
          title: '',
          email: '',
          url: '',
          image: '',
          width: "50%"
        },
        left: {
          name: d[0].AgentName,
          phone: d[0].AgentPhonePrimary.replace(/\+1/g, ""),
          title: d[0].AgentTitle,
          email: d[0].AgentEmail,
          offc: d[0].AgentPhoneOffice.replace(/\+1/g, ""),
          url: "www.bvisir.com",
          image: (d[0].AgentPhoto == undefined || d[0].AgentPhoto == '') ? false : me.generateImage(120, 145, d[0].AgentPhoto, true),
          width: "50%"
        }
      }
    };
    var agentLayoutOption = (me.agentData.IdWebsite == 437) ? "#agentlayout2" : "#agentlayout1";
    me.renderSection(section, agentLayoutOption, options, "agent");

  },
  textEditor: function(e, generateBrochure) {
    var me = generateBrochure,
      el = $(e.currentTarget),
      content = el.html();

    content = el.html().replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "");
    var html = '<div class="js-edit-box edit-box">' + '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
      '<div class="wrap-btn">' +
      '<button type="button" class="js-cancel-editing btn btn-default">Close</button>' +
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
    $('.js-cancel-editing').on('click', function() {
      $(".js-edit-box").remove();
    });

    $('.js-done-editing').on('click', function() {
      var content = $(".js-editing-textarea").val().replace(/\r\n|\r|\n/g, "<br/>");

      // if(main.find(".js-message"))
      //   content = me.limitWords(content, me.template.wordsnumber);

      el.empty().html(content + me.editTextButton);
      $(".js-edit-box").remove();
    });
  },
  changeAgentLayout: function(layout, documentType, me, selector) {
    var section = selector.find(".js-agents:visible");
    var d = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;
    var agentLayoutOption = "";
    
    switch (layout) {
      case "0":
        var options = {
          sections: {
            right: {
              name: '',
              phone: '',
              offc: '',
              title: '',
              email: '',
              url: '',
              image: '',
              width: "50%"
            },
            left: {
              name: d[0].AgentName,
              phone: d[0].AgentPhonePrimary.replace(/\+1/g, ""),
              offc: d[0].AgentPhoneOffice.replace(/\+1/g, ""),
              title: d[0].AgentTitle,
              email: d[0].AgentEmail,
              url: "www.bvisir.com",
              image: (d[0].AgentPhoto == undefined || d[0].AgentPhoto == '') ? false : me.generateImage(120, 145, d[0].AgentPhoto, true),
              width: "50%"
            }
          }
        };
        agentLayoutOption = (me.agentData.IdWebsite == 437) ? "#agentlayout2" : "#agentlayout1";
        me.renderSection(section, agentLayoutOption, options, "agent");
        break;
      case "1":
        var options = {
          sections: {
            left: {
              name: d[0].AgentName,
              phone: d[0].AgentPhonePrimary.replace(/\+1/g, ""),
              offc: d[0].AgentPhoneOffice.replace(/\+1/g, ""),
              title: d[0].AgentTitle,
              email: d[0].AgentEmail,
              url: "www.bvisir.com",
              image: me.generateImage(120, 145, d[0].AgentPhoto, true),
              width: 532,
              container: 120
            },
            right: {
              name: d[1].AgentName,
              phone: d[1].AgentPhonePrimary.replace(/\+1/g, ""),
              offc: d[1].AgentPhoneOffice.replace(/\+1/g, ""),
              title: d[1].AgentTitle,
              email: d[1].AgentEmail,
              url: "www.bvisir.com",
              image: me.generateImage(120, 145, d[1].AgentPhoto, true),
              width: 532,
              container: 120
            }
          }
        };
        agentLayoutOption = (me.agentData.IdWebsite == 437) ? "#agentlayout2" : "#agentlayout1";
        me.renderSection(section, agentLayoutOption, options, "agent");
        break;
    }
  },
"html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
  '<tr>' +
    '<td>' +
      '<table bgcolor="#FFF" class="js-main-container" align="center" width="1335" border="0" cellpadding="0" cellspacing="0">'+
        '<tr>'+
          '<td valign="top">' +
            // #page 1
            '<table class="js-multiple-page js-rotate-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" align="center" bgcolor="#FFF" width="1335" border="0" cellpadding="0" cellspacing="0">' + 
              '<tr>' +
                '<td valign="top">' +

                  '<table style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF;display:block;" align="center" bgcolor="#FFF" width="1335" border="0" cellpadding="0" cellspacing="0">' + 
                    '<tr class="js-images">' +
                      '<td valign="top">' +

                        '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                          '<tr>'+
                            '<td class="js-small-image" width="449" style="padding: 24px 12px 24px 24px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="300" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                            '</td>'+
                            '<td class="js-small-image" width="437" style="padding: 24px 12px 24px 12px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="300" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                            '</td>'+
                            '<td class="js-small-image" width="449" style="padding: 24px 24px 24px 12px;">'+
                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="300" width="100%">'+
                                  '<tr>'+
                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                  '</tr>'+
                              '</table>'+
                            '</td>'+
                          '</tr>'+
                        '</table>'+

                        '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                          '<tr>'+
                            '<td width="50%" valign="top" style="padding:0 12px 9px 24px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                                '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                    '<tr>'+
                                        '<td class="js-big-image js-drop-zone" height="475" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                            'Drop image here'+
                                        '</td>'+
                                    '</tr>'+
                                    '<tr class="js-keep-section" data-id="0" style="color: #002B5F;">'+
                                      '<td width="100%" height="30" valign="top" style="padding:18px 5px 15px 5px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;" class="js-theme-modifier" modifier-type="text">'+   
                                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                          '<tr >'+
                                            '<td class="js-edit-text edit-text" type="custom" valign="middle" width="70%" style="color: #002B5F;font-size: 19pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;;overflow: hidden; text-overflow: ellipsis; white-space: nowrap;" align="left">' +
                                              '<div class="js-property-url"></div>' + 
                                            '</td>' +
                                            '<td class="js-edit-text edit-text" type="custom" valign="middle" width="30%" style="color: #002B5F;font-size: 19pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;;" align="right">' + 
                                              '<div class="js-property-price"></div>' +
                                            '</td>'+
                                          '</tr>'+
                                        '</table>'+
                                      '</td>'+
                                    '</tr>'+  
                                '</table>'+
                            '</td>'+

                            //this section should be kept when changing image layouts
                            '<td class="js-keep-section" data-id="1" width="50%" valign="top" style="padding:0 24px 17px 12px; color: #002B5F;">'+
                                '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                '<tr  class="js-theme-modifier" modifier-type="text">' +
                                  '<td width="100%">' +
                                    '<table border="0" cellpadding="0" cellspacing="0">' +
                                      '<tr>'+ 
                                        '<td width="100%" valign="top" height="290" style="color: #002B5F;line-height: 18pt; font-size: 14pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; text-align:left;">' + 
                                          '<div data-id="7" type="property-description" words="120" wpl="20" class="js-new-edit"></div>' + 
                                        '</td>'+
                                      '</tr>' + 
                                    '</table>' +
                                  '</td>' +
                                '</tr>' +
                                '<tr class="js-agents"></tr>'+
                                '</table>'+ 
                            '</td>'+

                          '</tr>'+ 
                        '</table>'+

                      '</td>' +
                    '</tr>' +
                    //footer: nothing to do here
                    '<tr>' +
                      '<td valign="top">' +
                        '<table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                          '<tr class="js-theme-modifier" id="js-theme-color-change" modifier-type="background" bgcolor="#002B5E">'+
                              '<td valign="top" style="padding: 15px 30px 15px;">'+
                                  '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                      '<tr style="font-size:18px;" id="address-detail"></tr>'+
                                  '</table>'+
                              '</td>'+
                            '</tr>'+
                        '</table>'+
                      '</td>'+
                    '</tr>'+
                  '</table>'+

                '<td>'+
              '</tr>'+
            '</table>'+
            // /page 1

            // #page 2
            '<table class="js-multiple-page multiple-page" active="true" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" align="center" bgcolor="#FFF" width="1335" border="0" cellpadding="0" cellspacing="0">' + 
              '<tr>'+
                '<td>'+
                  '<table bgcolor="#FFF" width="1335" align="center" border="0" cellpadding="0" cellspacing="0">'+
                    '<tr>'+
                      '<td valign="top">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                          '<tr>'+
                            '<td class="js-big-image js-drop-zone" height="893" width="1335" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                              'Drop image here'+
                            '</td>'+
                          '</tr>'+
                        '</table>'+
                      '</td>'+
                    '</tr>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
              '<tr>' +
                '<td valign="top">' +
                  '<table height="134" align="center" border="0" cellpadding="0" cellspacing="0" width="100%">' +
                    '<tr class="js-theme-modifier js-theme-color-change" modifier-type="background" bgcolor="#002B5E">'+
                        '<td valign="middle" style="padding: 15px 30px 15px;">'+
                            '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                                '<tr style="font-size:18px;" id="js-footer"></tr>'+
                            '</table>'+
                        '</td>'+
                      '</tr>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
            '</table>'+
            // /page 2

            // #page 3
            '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFFFFF" page-number="1" active="false" align="center" bgcolor="#FFFFFF" width="100%" border="0" cellpadding="0" cellspacing="0">' + 
              '<tr>' +
                '<td valign="top">' +
                  '<table border="0" cellpadding="0" cellspacing="0" width="1335" >' +

                    '<tr>' +
                      '<td valign="top">' +
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%" >' +

                          '<tr style="border:0;">' +
                            '<td style="border:0; margin: 5px 0;">' +
                              '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                '<tr>' +
                                  '<td width="50%" style="padding: 24px 12px 12px 24px;">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="478" width="100%">' +
                                      '<tr>' +
                                        '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                      '</tr>' +
                                    '</table>' +
                                  '</td>' +

                                  '<td width="50%" style="border:0; padding: 24px 24px 12px 12px;">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="478" width="100%">' +
                                      '<tr>' +
                                        '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                      '</tr>' +
                                    '</table>' +
                                  '</td>' +
                                '</tr>' +
                              '</table>' +
                            '</td>' +
                          '</tr>' +

                          '<tr style="border:0;">' +
                            '<td style="border:0; margin: 5px 0;">' +
                              '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                                '<tr>' +
                                  '<td width="50%" style="padding: 12px 12px 24px 24px;">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="478" width="100%">' +
                                      '<tr>' +
                                        '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                      '</tr>' +
                                    '</table>' +
                                  '</td>' +

                                  '<td width="50%" style="border:0;padding: 12px 24px 24px 12px;">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="478" width="100%">' +
                                      '<tr>' +
                                        '<td class="js-big-image js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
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

                  '</table>' +
                '</td>' +
              '</tr>' +  
            '</table>'+
            // /page 3

            // #page 4
            '<table class="js-multiple-page multiple-page" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; background-color:#FFF" active="false" align="center" bgcolor="#FFF" width="100%" border="0" cellpadding="0" cellspacing="0">' +
              '<tr>'+ 
                '<td valign="top" style="color: #002B5E; ">'+
                  '<table width="100%" height="234" border="0" cellspacing="0" cellpadding="0">'+ 
                    '<tr class="js-theme-modifier" modifier-type="text">'+ 
                      '<td valign="top"  width="100%"  style="padding: 24px 0 11px; vertical-align:top;">'+
                        '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                          '<tr>'+ 
                            '<td valign="top" width="100%" align="center" style=" color: #002B5E;padding:0 24px 12px; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size:25pt;" class="js-edit-text edit-text" type="custom">'+
                              '<div data-id="2" class="js-property-address1" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap; width:1200px;"></div>' +
                            '</td>'+
                          '</tr>'+
                          '<tr>'+ 
                            '<td width="100%" valign="top" height="140" style="color: #002B5E;padding:0 24px 12px; line-height: 18pt; font-size: 14pt; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; text-align:left;">' + 
                              '<div data-id="3" type="property-description" words="100" wpl="20" class="js-new-edit"></div>' + 
                            '</td>'+ 
                          '</tr>' + 
                        '</table>' +
                      '</td>'+ 
                    '</tr>' + 
                  '</table>' +
                '</td>' +
              '</tr>' + 
              '<tr>'+ 
                '<td valign="top" style="padding: 0 24px 24px 24px">'+
                    '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+ 
                      '<tr>' + 
                        '<td class="js-big-image js-drop-zone" width="100%" height="769" bgcolor="#DDD" align="center" style="vertical-align:middle; color:#FFFFFF; font-size:12px;">'+
                          'Drop image here'+
                        '</td>'+  
                      '</tr>'+
                    '</table>' +
                '</td>' +
              '</tr>' + 
            '</table>' +
            // /page 4
          '</td valign="top">' +
        '</tr>'+
      '</table>' +
    '<td>' +
  '</tr>' + 
'</table>'
}