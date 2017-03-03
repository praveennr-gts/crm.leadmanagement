var template = {                   
  "version": 1.2,                  //version 1.1
  "documenttype": "newsletter",    //specify document type (value: flyer or newsletter)
  "templayouts": {
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": false,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "menu": {
    "header":false,
    "image":false,
    "text":false,
    "agent": {
      "active":true,
      "content":{
        "options":[
          {"id":0, "active":true , "name":"standard a"},
          {"id":1, "active":false, "name":"standard b"}
        ]
      },
      "source":{
        "options":[
          {"id":0, "active":true , "name":"listing agent"},
          {"id":1, "active":false, "name":"current agent"}
        ]
      }
    },
    "footer":{
      "active":false,
      "layouts":[
        {"id":0, "active":true , "name":"logo right"},
        {"id":1, "active":false, "name":"logo left"}
      ]
    },
    "theme": {
      "active":false,
      "layouts":[
        {"id":0, "active":true , "name":"white"},
        {"id":1, "active":false, "name":"burgundy"},
        {"id":2, "active":false, "name":"wine berry"}
      ]
    },
    "page": false
  },
  addData: function(generateBrochure, data) {
    var listingData = generateBrochure.listingData;
    var agentData = (data != undefined) ? data : generateBrochure.agentData;
    var main = $(".js-main-table:visible");
    var el = undefined;
    var me = generateBrochure;

    me.template.addAgentData(me);
    me.addCustomDetails(listingData);

    //adding header logo
    me.companyLogo(me.agentData, ".js-header-logo", "white");

    //adding listing data 
    el = main.find(".js-property-addrdisplay");
    (listingData.AddressDisplay != '' && listingData.AddressDisplay != null) ? el.html(listingData.AddressDisplay): el.remove();
    el = main.find(".js-city");
    (listingData.AddrCity != '' && listingData.AddrCity != null) ? el.html(listingData.AddrCity): el.remove();
    el = main.find(".js-property-price");
    (listingData.Price != '' && listingData.Price != null) ? el.html(listingData.Price): el.remove();
    el = main.find(".js-short-address");
    (listingData.Address != '' && listingData.Address != null) ? el.html(listingData.Address + ' - '): el.remove();
    el = main.find(".js-advertiser-name");
    (listingData.AdvertiserName != '' && listingData.AdvertiserName != null) ? el.text(listingData.AdvertiserName): el.remove();

    //adding agent data
    var text = listingData.Price != '' ? 'Now Offered at ' + listingData.Price : '';
    main.find($(".js-address-price")).html(text);

    //add property description
    main.find($(".js-property-description")).html(listingData.CommentsLong);
    
    el = main.find(".js-property-description");
    if (agentData.IdWebsite == 242) {
      var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
      me.flyerContent.propertyDetail = data;
      el.html(data); 
    } 
    // me.flyerContent.propertyDetail = data;
    //main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
    //adding footer logo
    me.companyLogo(me.agentData, ".js-footer-logo", "white");

    if (agentData.IdWebsite == 552) {
           main.find($(".js-theme-modifier")).css("background-color","rgb(22, 115, 120) !important");
           main.find($(".js-footer-list")).css("background-color","rgb(22, 115, 120) !important");
           main.find($(".js-theme-color-change")).css("background-color","rgb(22, 115, 120) !important");
           
         }
  
    if (agentData.IdWebsite == 525) {
      main.find($(".js-property-addrdisplay")).css("color","#001F50");
      main.find($(".js-address-price")).css("color","#001F50");
    } else if (agentData.IdWebsite == 479) {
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
 addAgentData : function (me) {
      me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

      var AD =  me.newAgentData[0],
          A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
          A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

      //general parameters
      me.currentTemplateParams = {
        'DefaultAgent': AD,
        'Agent1': A1,
        'Agent2': A2
      }; 

      //load agentScheme array with the initial settings - this should be custom for every theme 
      if (A2 != false) { 
        me.agentScheme[0] = 0; //we set the Layout setting on 'Two Agents'
        A1.AgentTitle!=void 0 || A2.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
        me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
      } else {
        if (A1!=false){
          A1.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1;
          me.agentScheme[2] = 0;
        } else {
          AD.AgentTitle!=void 0? me.agentScheme[1]=0 : me.agentScheme[1]=1;
          me.agentScheme[2] = 1;
        }
      };

      console.log("A1:>> "+JSON.stringify(A1));
      var section = me.modal.find(".js-agent:visible");
      var options = me.template.agentOptions(me, A1, A2, false);
      me.renderSection(section, "#agentlayout1", options, "agent");

    },
     changeAgentLayout : function (layout, documentType, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
      var section =  me.modal.find(".js-agent:visible");
      var p = me.currentTemplateParams;
      switch (action){
        //LAYOUT
        case "layout":
          me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
          switch (layout) {
            case "0":
                  var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);
                  me.renderSection(section, "#agentlayout1", options, "agent");
            break;
            case "1": 
                  var options = me.template.agentOptions(me, A1, false, me.agentScheme[1]==1);
                  me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          };
          me.agentScheme[0] = parseInt(layout);
          me.template.updateAgentMenu(me);
        break;
        //CONTENT
        case "content":
          me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
          A2 = (me.agentScheme[0] == 1) ? false : A2;
          switch (layout) {
            case "0":
                  var options = me.template.agentOptions(me, A1, A2, false);
                  me.renderSection(section, "#agentlayout1", options, "agent");
            break;
            case "1":
                  var options = me.template.agentOptions(me, A1, A2, true);
                  me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          };
          me.agentScheme[1] = parseInt(layout);
          me.template.updateAgentMenu(me);
        break;
        //SOURCE
        case "source":
          me.agentScheme[0] == 1 ? (A1 = p.Agent1, A2 = false) : (A1 = p.Agent1, A2 = p.Agent2);
          switch (layout) {
            case "0":
                  var options = {
                     'Agent1': (A1 == false) ? false :{
                      'AgentName': A1.AgentName,
                      'AgentTitle': (me.agentScheme[1]==1 || (A1.AgentTitle == void 0 && A1.AgentTitle == void 0)) ? false : A1.AgentTitle,
                      'AgentEmail': A1.AgentEmail,
                      'AgentWebsite': A1.AgentUrl,
                      'AgentAddressHTML': A1.AgentAddressHTML,
                      'AgentPhonePrimary': A1.AgentPhonePrimary,
                      'AgentPhoneOffice': A1.AgentPhoneOffice,
                      'AgentPhoto': me.generateImage(100, 140, A1.AgentPhoto, true)
                     },
                     'Agent2': (A2 == false) ? false : {
                      'AgentName': A2.AgentName,
                      'AgentTitle': (me.agentScheme[1]==1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                      'AgentWebsite': A2.AgentUrl,
                      'AgentAddressHTML': A2.AgentAddressHTML,
                      'AgentEmail': A2.AgentEmail,
                      'AgentPhonePrimary': A2.AgentPhonePrimary,
                      'AgentPhoneOffice': A2.AgentPhoneOffice,
                      'AgentPhoto': me.generateImage(100, 140, A2.AgentPhoto, true)
                     },
                  };
                  me.renderSection(section, "#agentlayout1", options, "agent");
            break;
            case "1":
                  if (p.DefaultAgent.AgentTitle == void 0) { me.agentScheme[1]=1 }
                  me.agentScheme[0] = 1;
                  var options = {
                     'Agent1': p.DefaultAgent,
                     'Agent2': false
                  };
                  me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          };
          me.agentScheme[2] = parseInt(layout);
          me.template.updateAgentMenu(me);
        break;
      }
    },
    //-------------helpers--------------
    updateAgentMenu: function(me){
      modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
      switch(JSON.stringify(me.agentScheme)){
        case '[0,0,0]':
        case '[0,1,0]':
          modifier('source',  1, 'active',    false);
          me.updateMenuSettings('agent', 0, 'source');
        break;
        case '[1,0,0]':
          modifier('layout',  0, 'available', true ),
          modifier('content', 0, 'available', true ),
          modifier('source',  1, 'available', true ),
          modifier('content', 0, 'active',    true ),
          modifier('content', 1, 'active',    false);
          me.updateMenuSettings('agent', 0, 'content');
        break;
        case '[1,0,1]':
          modifier('layout',  0, 'active',    false);
          me.updateMenuSettings('agent', 1, 'layout');
        break;
        case '[1,1,0]':
          modifier('layout',  0, 'available', true ),
          modifier('content', 0, 'available', true ),
          modifier('source',  1, 'available', true );
        break;
        case '[1,1,1]':
          modifier('layout',  0, 'available', false),
          modifier('layout',  0, 'active',    false),
          modifier('layout',  1, 'active',    true ),
          modifier('content', 0, 'available', false),
          modifier('content', 0, 'active',    false),
          modifier('content', 1, 'active',    true );
          me.updateMenuSettings('agent', 1, 'layout');
          me.updateMenuSettings('agent', 1, 'content');
        break;
        console.log(me.agentScheme);
      }
    },
    agentOptions: function(me, A1, A2, title){
      modifier = function(A){
        return (A == false) ? false : {
              'AgentName': A.AgentName,
              'AgentName': A.AgentName,
              'AgentTitle': title ? false : A.AgentTitle,
              'AgentEmail': A.AgentEmail,
              'AgentPhonePrimary': A.AgentPhonePrimary,
              'AgentPhoneOffice': A.AgentPhoneOffice,
              'AgentWebsite': A.AgentUrl,
              'AgentAddressHTML': A.AgentAddressHTML,
              'AgentPhoto': me.generateImage(100, 140, A.AgentPhoto, true)
        }
      }
      return {
          'Agent1': modifier(A1),
          'Agent2': modifier(A2)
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
  "html": '<table align="center" class="js-main-table main-table" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' +
          '<tr>'+
              '<td>'+
                  '<div align="center">' +
                    '<table border="0" cellspacing="0" cellpadding="0" width="600">' +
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
              '<td valign="top">'+
                  '<div align="center">'+
                       '<table border="0" cellspacing="0" cellspacing="0" width="600" style="background-color:#FFF">' +
                              '<tr>'+
                                  '<td class="js-drop-zone js-big-image" height="400" width="100%" bgcolor="#DDD" align="center" style="color:#FFF; font-size:12px; padding:0;display:block">Drop image here'+
                                  '</td>'+
                              '</tr>' +
                      '</table>'+
                  '</div>'+
              '</td>'+
          '</tr>' +

    '<tr>'+
        '<td valign="top"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600">' +
            '<tr>' +
                '<td style="border:none;">' +
                    '<div style="font-size:18px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">' +
                        '<table class="js-theme-color-change" border="0" cellspacing="0" cellspacing="0" width="100%"  style="background:#002349;">' +
                            '<tr>' +   
                              '<td style="text-align:left;" width="290">'+
                                '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                  '<tr>' +
                                   '<td align="left" class="js-property-addrdisplay" valign="middle" style="color: #FFF;padding:10px 10px 10px 10px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></td>' +                                                 
                                   '</tr>' +
                                 '</table>' + 
                               '</td>' +
                              '<td width="40%" valign="middle" class="js-theme-modifier" modifier-type="text" style="color: #002B5E; text-align:right;padding:10px 10px 10px 10px" valign="middle" width="40%">'+
                                    '<div class="js-address-price" style="color: #FFFFFF; font-size: 18px; font-weight: 600; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></div>'+
                                '</td>' +
                            '</tr>' +
                        '</table>' +
                    '</div>' +
                '</td>' +
            '</tr>' +
        '</td>'+
    '</tr>' +

    '<tr style="border:0;background-color:#FFF">' +
        '<td style="border:0;padding: 10px 0 0;text-align: justify;bgcolor:#FFF;margin: 0 0 5px">' +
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

    '<tr  style="border:0;background-color:#FFF">' +
        '<td style="border:0;margin: 0 0 5px;">' +
            '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFFFFF" style="background-color:#FFF">' +
                '<tr>' +
                    '<td class="js-small-image" width="50" style="padding: 4px 2px 0 0;">' +
                         '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                            '<tr>' +
                                '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                '</td>' +
                            '</tr>' +
                          '</table>' +
                    '</td>' +
                   '<td class="js-small-image" width="50%" style="border:0;padding: 4px 0 0 2px;">' +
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

    '<tr style="border:0;background-color:#FFF">' +
        '<td style="border:0;margin: 0 0 5px;">' +
            '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFF" style="background-color:#FFF">' +
                '<tr>' +
                    '<td class="js-small-image" width="50%" style="padding: 4px 2px 0 0;">' +
                         '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                            '<tr>' +
                                '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                '</td>' +
                            '</tr>' +
                         '</table>' +
                    '</td>' +
                     '<td class="js-small-image" width="50%" style="border:0;padding: 4px 0 0 2px;">' +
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

    '<tr style="border:0;background-color:#FFF">' +
        '<td style="border:0;margin: 0 0 5px;">' +
             '<table border="0" cellpadding="0" cellspacing="0"  width="100%" bgcolor="#FFF" style="background-color:#FFF">' +
                '<tr>' +
                    '<td class="js-small-image" width="50%" style="padding: 4px 2px 0 0;">' +
                        '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%">' +
                            '<tr>' +
                                 '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here'+
                                 '</td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                    '<td class="js-small-image" width="50%" style="border:0;padding: 4px 0 0 2px;">' +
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
        '<td style="padding: 0 0 0 0"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background-color:#002349;">' +
            '<tr>' +
                '<td style="border:none; padding:10px 0px">' +
                    '<div style="font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">' +
                        '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                            '<tr>' +   
                              '<td class="js-left-agent " style="text-align:left" width="290">'+
                                '<table border="0" cellspacing="0" cellspacing="0" width="100%">' +
                                    '<tr class="js-agent"><td>&#nbsp;</td></tr>'+
                                 '</table>' + 
                               '</td>' +
                                '<td width="40%" valign="middle" class="js-footer-logo js-theme-modifier" modifier-type="text" style="border:0;color: #002B5E; text-align:right">'+
                                '</td>' +
                            '</tr>' +
                        '</table>' +
                    '</div>' +
                '</td>' +
            '</tr>' +
        '</td>'+
    '</tr>' +

    '<tr>'+
        '<td valign="top">' +
            '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +  
                '<tr>' +
                  '<td class="js-footer2 js-footer-list" valign="middle" style="font-size:10px;text-align:center;color:#FFFFFF" width="100%"></td>'+
                '</tr>' +
            '</table>' +
        '</td>' +
    '</tr>'+

  '</table>'
}