var template = {
  "version": 1.2,                  //version number
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": false, 
  "wordsnumber": 100,              //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "5.63in",
    "page-width" : "8.63in",
    "page-count" : 2
  },
  "compatibleWithPM2": true, 
  "hasLayoutsInComponentsFolder": true,
  "menu": {
      "header":false,
      "image":false,
      "text":false,
      "agent": {
        "active":true,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"2 agents"},
            {"id":1, "active":false, "name":"1 agent"}
          ]
        },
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
      "footer":false,
      "theme": {
        "active":false,
        "layouts":[
          {"id":0, "active":true , "name":"marine blue"},
          {"id":1, "active":false, "name":"burgundy"},
          {"id":2, "active":false, "name":"wine berry"}
        ]
      },
      "page": false
  },
  addData : function (generateBrochure, data, selector) {
    var listingData = generateBrochure.listingData;
    var agentData = (data != undefined) ? data : generateBrochure.agentData;
    var main = selector;
    var el = undefined;
    var me = generateBrochure;

    // me.addAgentData(agentData);
    me.addCustomDetails(listingData);

    main.find($(".js-property-details")).text("Visit " + listingData.SeoURL);

    //add property description
    var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
        me.flyerContent.propertyDetail = data;

    var propertyDescription = main.find(".js-property-description"),
        propertyDescriptionHTML = '<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>';
    if (me.StepOne == undefined){
        propertyDescription.html(propertyDescriptionHTML);
    } else {
      if (me.template.wordsnumber != undefined && me.StepOne.currentDocument == 0) {
        propertyDescription.html(propertyDescriptionHTML);
      } else {
        propertyDescription.html(data);
      }
    };

    el = main.find(".js-AgentAddressHTML");
    (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null) ? el.html(agentData.AgentAddressHTML) : el.empty();
    el = main.find(".js-header-title");
    (agentData.AgentTitle != '' && agentData.AgentTitle != null) ? el.text(agentData.AgentTitle) : el.empty();
    el = main.find(".js-property-addressdisp");
    if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) el.text(listingData.AddrDisplay);
    el = main.find(".js-property-addresscity");
    if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity);
    el = main.find(".js-header-address");
    if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
    el = main.find(".js-mlsid");
    if (listingData.IdMLS != '' && listingData.IdMLS != null && listingData.IdMLS !=0  && listingData.IdMLS !='0') el.text("MLS " + listingData.IdMLS);

     el = main.find(".js-listingid");
    if (listingData.Price != '' && listingData.Price != null  && listingData.Price != 0 ) el.text("Listed at " +listingData.Price+" FS");
    el = main.find(".js-property-city");
    if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity);
    el = main.find(".js-property-bath");
    if (listingData.BathsCombined != '' && listingData.BathsCombined != null) el.text(listingData.BathsCombined + ' Bath ');
    el = main.find(".js-property-bed");
    if (listingData.Bedroom != '' && listingData.Bedroom != null) el.text(listingData.Bedroom + ' Bedroom ');
    el = main.find(".js-property-interiorarea");
    if (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null) { 
      el.text(listingData.SqFeetInteriorDisplay); 
    } else { 
      el.text(0);
    };

    if (agentData.IdWebsite == 552) {
           main.find($(".js-theme-modifier")).css("background-color","rgb(22, 115, 120)");
           main.find($(".js-footer-list")).css("background-color","rgb(22, 115, 120)");
           
         }


    me.companyLogo(me.agentData, ".js-header-logo", "white","180");
    me.companyLogo(me.agentData, ".js-second-logo", "black","200");
    main.find($('.js-agent-photo img').css('height','102px'));
    main.find($('.js-header-logo img').css('margin','0 10px'));
    me.template.addAgentData(me, undefined, selector);
  },
  textEditor : function (e, generateBrochure, selector) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = '';

        content = el.html().replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "");

        var html = '' +
            '<div class="js-edit-box edit-box">' + '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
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
        me.modal.find(".js-modal-content").append(html);

        //button events
        $('.js-cancel-editing').on('click', function () {
            $(".js-edit-box").remove();
        });

        $('.js-done-editing').on('click', function () {
          var content = $(".js-editing-textarea").val().replace(/\r\n|\r|\n/g , "<br/>");
          el.empty().html(content + me.editTextButton);
          $(".js-edit-box").remove();
        });
  }, 
  addAgentData : function (me, undefined, selector) {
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

    var section = selector.find(".js-agent:visible");
    // var options = me.template.agentOptions(me, me.currentTemplateParams.Agent1, false, false); 
    var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);    
    var agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
    me.renderSection(section, agentLayoutOption, options, "agent");
  },
  changeThemeLayout : function (layout, selector) {
        var main = salector;
        var backgroundModifier = main.find(".js-theme-modifier[modifier-type='background']"),
            textModifier = main.find(".js-theme-modifier[modifier-type='text']"),
            borderModifier = main.find(".js-theme-modifier[modifier-type='border']"),
            blue = '#002349',
            burgundy = '#791029',
            wineberry = '#4F1E42';

        switch (layout) {
            //marine blue      
            case "0":
                backgroundModifier.attr("bgcolor", blue).css("background-color", blue);
                textModifier.css("color", blue);
                borderModifier.css("border-color", blue);
                break;
            //burgundy      
            case "1":
                backgroundModifier.attr("bgcolor", burgundy).css("background-color", burgundy);
                textModifier.css("color", burgundy);
                borderModifier.css("border-color", burgundy);
                break;
            //wine berry      
            case "2":
                backgroundModifier.attr("bgcolor", wineberry).css("background-color", wineberry);
                textModifier.css("color", wineberry);
                borderModifier.css("border-color", wineberry);
                break;
        }
    },
  changeAgentLayout : function (layout, documentType, me, add, action, selector) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : selector.find(".js-agent:visible");
    var p = me.currentTemplateParams;
    var agentLayoutOption = "";

    switch (action){
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        switch (layout) {
          case "0":
                var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);
            agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
          break;
          case "1": 
                var options = me.template.agentOptions(me, A1, false, me.agentScheme[1]==1);
            agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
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
                agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
          break;
          case "1":
                var options = me.template.agentOptions(me, A1, A2, true);
                agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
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
                    'AgentPhonePrimary': A1.AgentPhonePrimary,
                    'AgentPhoneOffice': A1.AgentPhoneOffice,
                    'AgentPhoto': me.generateImage(100, 130, A1.AgentPhoto, true)
                   },
                   'Agent2': (A2 == false) ? false : {
                    'AgentName': A2.AgentName,
                    'AgentTitle': (me.agentScheme[1]==1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                    'AgentEmail': A2.AgentEmail,
                    'AgentPhonePrimary': A2.AgentPhonePrimary,
                    'AgentPhoneOffice': A2.AgentPhoneOffice,
                    'AgentPhoto': me.generateImage(100, 130, A2.AgentPhoto, true)
                   },
                };
                agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
          break;
          case "1":
                if (p.DefaultAgent.AgentTitle == void 0) { me.agentScheme[1]=1 }
                me.agentScheme[0] = 1;
                var options = {
                   'Agent1': p.DefaultAgent,
                   'Agent2': false
                };
                agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
          break;
        };
        me.agentScheme[2] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
  },
  //-------------helpers--------------
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ 
      var selector = (me.template.compatibleWithPM2) ? me.modal.find('.js-activate-suboption option[action="'+action+'"][layout="'+layout+'"]') : me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]');
      selector.attr(attribute, state)
    };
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
    }
  },
  agentOptions: function(me, A1, A2, title){
    modifier = function(A){
      return (A == false) ? false : {
            'AgentName': A.AgentName,
            'AgentTitle': title ? false : A.AgentTitle,
            'AgentEmail': A.AgentEmail,
            'AgentPhonePrimary': A.AgentPhonePrimary,
            'AgentPhoneOffice': A.AgentPhoneOffice,
            'AgentPhoto': me.generateImage(100, 130, A.AgentPhoto, true)
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2)
    }
  },
  "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
   '<tr>' +
    '<td>' +
    '<table bgcolor="#FFF" class="js-main-container" align="center" width="1124" border="0" cellpadding="0" cellspacing="0">'+
      '<tr>'+
        '<td>' +

              /**page1**/
            ' <table  class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="0" active="true" width="1124" height="733" align="center" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#57585A">'+
            ' <tbody>'+
              
               /****/
              ' <tr>'+
                ' <td style="padding-left:33px">'+
                  ' <table height="173" border="0" cellspacing="0" cellpadding="0">'+
                    ' <tbody>'+
                      ' <tr>'+            
                        ' <td  modifier-type="background" valign="bottom" class="js-theme-modifier js-header-logo" style="background-color:#002349;padding-bottom:28px;">'+
                        ' </td>'+
                        ' <td valign="bottom" width="600" style="font-size: 42px;color: #002349;padding-left: 10px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                          ' <p> <b>JUST LISTED </b> </p>'+
                        ' </td>'+
                        ' <td valign="bottom" align="right" width="433" style="color:#57585A;padding-right:22px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                           '<p style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"> <b> <span style="font-size: 32px;" class="js-property-addresscity"> </b> </span> <br /> <span style="font-size: 23px;" class="js-header-address">  </span> <br />  <span  style="font-size: 18px; class="js-listingid"></span> <br />  <span style="font-size: 18px; class="js-mlsid"></span> </p>'+
                        ' </td>'+
                      ' </tr>'+
                    ' </tbody>'+
                  ' </table>'+
                ' </td>'+
              ' </tr>'+
               /**---**/

              ' <tr>'+
                ' <td height="195" style="padding-left:20px;">'+
                ' <table width="1124" border="0" cellspacing="0" cellpadding="0" >'+
                  ' <tbody>'+
                    ' <tr>'+           
                       ' <td class="js-property-description" width="80%" style="padding:10px 10px;text-align: justify; color:#57585A; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;font-size:18px;min-height:190px;padding-right:20px">'+
                        '</td>'+
                       
                        ' <td valign="top" align="right" width="20%" style=" color:#A0A0A0; padding-right:25px; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                            ' <b><div class="js-agent-name" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 23px; color: #57585A;"> </div></b>'+ 
                            
                            '<div class="js-agent-title js-hidden-empty" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px;  color: #57585A;display: none;"></div>' +

                            ' <div class="js-agent-phoneM" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px;  color: #57585A;"> </div>'+ 
                            ' <div class="js-agent-phoneO" style="font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px;  color: #57585A;"> </div>'+ 
                        ' </td>'+
                      ' </tr>'+
                    ' </tbody>'+
                  ' </table>'+
                ' </td>'+
              ' </tr>'+
               /**---**/

             '<tr>' +
                  '<td height="369" valign="top">' +
                    '<table width="100%"  border="0" cellpadding="0" cellspacing="0">' +
                      '<tr>' + 
                        //left column
                        '<td width="65%" style="vertical-align:top;">' +
                          '<table width="100%" border="0" cellpadding="0" cellspacing="0">' +
                            '<tr>' +
                              '<td class="js-drop-zone js-big-image" height="369" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">' +
                                'Drop image here' +
                              '</td>' +
                            '</tr>' +
                          '</table>'+
                        '</td>'+
                      

                  //right column
                  '<td width="35%" height="369" style="padding-left:0.6%; vertical-align:top;">' +
                    '<table width="100%" border="0" height="100%" cellpadding="0" cellspacing="0">' +
                      '<tr>' +
                        '<td class="js-small-image" height="50%" style="padding-bottom:1%">'+
                          '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                              '<tr>'+
                                '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                              '</tr>'+
                          '</table>'+
                        '</td>'+
                      '</tr>' +
                      '<tr>' +
                        '<td class="js-small-image" height="50%" style="padding-top:1%" >'+
                          '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="100%" width="100%">'+
                              '<tr>'+
                                '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                              '</tr>'+
                          '</table>'+
                        '</td>'+
                      '</tr>' +
                    '</table>'+
                  '</td>'+
                '</tr>'+
              '</table>'+
            '</td>'+
          '</tr>'+
           /**---**/

      '</tbody>'+
    '</table>'+

             /**page2**/
           ' <table  class="js-multiple-page multiple-page" page-number="1" active="false" width="100%" height="733" align="center" style="background-color:#FFF; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#57585A">'+
                ' <tr>'+
                 ' <td valign="top" width="100%" height="270">'+               
                
                  ' <table width="100%" height="270" border="0" cellspacing="0" cellpadding="0"  style="background-color:#FFF">'+
                   ' <tbody>'+
                      ' <tr >'+                    
                         
                         ' <td bgcolor="#fff" width="550">'+
                            ' <table  width="100%" border="0" cellspacing="0" cellpadding="0">'+
                               '<tr>'+                     
                                  ' <td class="js-drop-zone js-big-image" width="100%" height="270" bgcolor="#DDD" style="color:#FFFFFF;text-align:center;font-size:12px;">Drop image here </td>'+
                               '</tr>'+
                            ' </table>'+
                          '</td>'+  
                          
                          ' <td>'+
                          ' <table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                            ' <tbody>'+
                                ' <tr>'+
                                  ' <td style="padding:19px" class="js-second-logo"> </td>'+
                                ' </tr>'+
                                ' <tr>'+
                                  ' <td >'+
                                      ' <p class="js-AgentAddressHTML" style="margin-left:25px;color:#57585A;font-size:14px;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;"></p>'+
                                  ' </td>'+
                                ' </tr>'+
                            ' </tbody>'+
                          ' </table>'+
                        ' </td>'+

                        ' </tr>'+
                      ' </tbody>'+
                    ' </table>'+

                ' </td>'+
              ' </tr>'+
              /**---**/
              
              '<tr>'+
                '<td width="550" height="240" valign="top" style="margin-top:21px">'+
                  '<table align="left" width="550" height="100%" border="0" cellspacing="0" cellpadding="0">'+
                    '<tr>'+                       
                      '<td align="left" width="100%" style="font-size:17px;color:#57585A;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                        '<p style="color:#002349;font-size: 27px;text-align: center;">Just Listed!  <span class="js-property-addresscity"> </span> </p>'+
                      '</td>'+ 
                    '</tr>'+
                    '<tr>'+
                      '<td align="left" width="100%" style="font-size:17px;color:#57585A;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                        '<p style="color:#57585A;text-align: center;"> <span class="js-header-address"> </span> <br />  <span class="js-property-bed"> </span> |   <span class="js-property-bath"> </span> <br /> Approximately  <span class="js-property-interiorarea"> </span> sf - living area <br /> <span class="js-listingid"> </span>  </p>'+
                      '</td>'+
                    '</tr>'+
                    '<tr>'+
                      '<td align="left" width="100%" style="font-size:17px;color:#57585A;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;">'+
                        '<p style="text-align: center;"> <b>There are many buyers looking for a home in your community. <br /> Please contact me for a free market analysis and consultation.</b> </p><br />'+
                      '</td>'+
                    '</tr>'+
                  ' </table>'+
                '</td>'+
              '</tr>'+
              //agent section
              '<tr class="js-agent"></tr>'+
          ' </table>'+
      ' </td>'+ 
    ' </tr>'+
  '</table>' +
      
    '</td>' +
   '</tr>' +
  '</table>'
}