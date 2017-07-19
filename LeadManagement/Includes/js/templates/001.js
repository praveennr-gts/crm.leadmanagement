var template = {
  "version": 1.2,                  
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": false,
  "pdfsettings": {
    "page-height" : "5.63in",
    "page-width" : "8.63in",
    "page-count" : 2
  },
  "compatibleWithPM2": true, 
  "hasLayoutsInComponentsFolder": true,
  "wordsnumber": 130, 
  "menu": {
      "header":{
        "active":true,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"logo right"},
            {"id":1, "active":false, "name":"logo left"}
          ]
        }
      },
      "image":false,
      "text":false,
      "agent": {
        "active":false,
        "content":{
          "options":[
            {"id":0, "active":true , "name":"standard a"},
            {"id":1, "active":false, "name":"standard b"}
          ]
        },
        "source":{
          "options":[
            {"id":0, "active":true , "name":"listing agent 1"},
            {"id":1, "active":false, "name":"listing agent 2"},
            {"id":2, "active":false, "name":"current agent"}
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
  //this was introduced in order to handle agent source options from the menu
  customMenuHandling: function(me){
    if (me.newAgentData[2]==undefined && me.template.menu.agent.source.options[1]!= undefined) me.template.menu.agent.source.options[1]=false;
  },
  addData : function (generateBrochure, data, selector) {
    var listingData = generateBrochure.listingData,
        agentData = (data != undefined) ? data : generateBrochure.agentData,
        main = selector,
        el = undefined,
        me = generateBrochure;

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

    me.companyLogo(me.agentData, ".js-header-logo", "white",'',90);
    me.companyLogo(me.agentData, ".js-second-logo", "black",'',90);

    if (agentData.IdWebsite == 552) {
           main.find($(".js-theme-color-change")).css("background-color","rgb(22, 115, 120)");
           
         }

         if (agentData.IdWebsite == 437) {

           main.find($(".british-description")).css("text-align","justify");
           
         }

    if (agentData.IdWebsite == 525) {
      main.find($(".js-header-address")).css("color","#000");
    }
    me.template.addAgentData(me, undefined, selector);
  },
  addAgentData: function (me, undefined, selector) {
    me.agentScheme = [0,0];

    //general parameters
    me.currentTemplateParams = {
      'DefaultAgent': me.newAgentData[0],
      'Agent1': (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
      'Agent2': (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false
    }; 

    var section = selector.find(".js-agent:visible");
    var agent = (me.currentTemplateParams.Agent1 == undefined) ? me.currentTemplateParams.DefaultAgent : me.currentTemplateParams.Agent1;
    var options = me.template.agentOptions(me, agent, false); 
    var agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
    me.renderSection(section, agentLayoutOption, options, "agent");
  },
  changeAgentLayout : function (layout, documentType, me, add, action, selector) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : selector.find(".js-agent:visible");
    var p = me.currentTemplateParams, agent, title;
    var agentLayoutOption="";

    switch (action){
      //CONTENT
      case "content":
        switch (me.agentScheme[1]){
          case 0:
            agent = p.Agent1;
          break;
          case 1:
            agent = p.Agent2;
          break;
          case 2:
            agent = p.DefaultAgent;
          break;
        };
        switch (layout) {
          case "0":
            var options = me.template.agentOptions(me, agent, false);
            agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
            me.agentScheme[0] = 0;
          break;
          case "1":
            var options = me.template.agentOptions(me, agent, true);
            agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
            me.agentScheme[0] = 1;
          break;
        };
      break;
      //SOURCE
      case "source":
        var title = (me.agentScheme[0]==0) ? true : false;
        switch (layout) {
          case "0":
            var options = me.template.agentOptions(me, p.Agent1, title);
             agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
              me.renderSection(section, agentLayoutOption, options, "agent");
            me.agentScheme[1] = 0;
          break;
          case "1":
            var options = me.template.agentOptions(me, p.Agent2, title);
            agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
            me.agentScheme[1] = 1;
          break;
          case "2":
            var options = me.template.agentOptions(me, p.DefaultAgent, title);
            agentLayoutOption = (me.agentData.IdWebsite == 437)? "#agentlayout2" : "#agentlayout1";
            me.renderSection(section, agentLayoutOption, options, "agent");
            me.agentScheme[1] = 2;
            me.agentScheme[0] = 1;
          break;
        };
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
      case '[1,2]':
        modifier('content', 0, 'available', false ),
        modifier('content', 0, 'active',    false ),
        modifier('content', 1, 'active',    true );
        me.updateMenuSettings('agent', 1, 'content');
      break;
      case '[0,1]':
      case '[0,2]':
      case '[0,0]':
      case '[1,0]':
        modifier('content', 0, 'available', true );
      break;
    }
  },
  agentOptions: function(me, agent, title){
    var imageWidth = 80,
        imageHeight = 102;
    return {
      'Agent': { 
        'AgentName': agent.AgentName,
        'AgentTitle': title ? false : agent.AgentTitle,
        'AgentEmail': agent.AgentEmail,
        'AgentPhoneMobile': agent.AgentPhoneMobile,
        'AgentPhonePrimary': agent.AgentPhonePrimary,
        'AgentPhoneOffice': agent.AgentPhoneOffice,
        'AgentPhoto': me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true),
        'ImageWidth': imageWidth,
        'ImageHeight': imageHeight
      }
    }
  },
  "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
   '<tr>' +
    '<td>' +
    '<table bgcolor="#FFF" class="js-main-container" width="1124" border="0" cellpadding="0" cellspacing="0">'+
      '<tr>'+
        '<td>' +
        '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="0" active="true" align="center" bgcolor="#FFF" width="1124" height="733" border="0" cellpadding="0" cellspacing="0">' + 
          '<tr>' +
          '<td valign="top">' +
            '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
            '<tr class="js-theme-modifier js-theme-color-change" modifier-type="background" bgcolor="#002B5E"> <td valign="middle" style="padding: 20px;"> <table width="100%" border="0" cellpadding="0" cellspacing="0"> <tr style="font-size:15px; height:100px"> <td class="js-header-address" valign="middle" width="50%" align="left" style="border:none;color:#FFFFFF;"> <table width="100%" border="0" cellpadding="0" cellspacing="0"> <tr style="border:none;color:#FFF"> <td>Recently Sold Over Asking With Multiple Offers</td></tr><tr style="border:none;color:#FFF"> <td>185 Via Lerida, Greenbrae</td></tr></table> </td><td class="js-header-logo" valign="middle" width="50%" align="right" style="border:none;color:#FFFFFF;"></td></tr></table> </td></tr>' + 
            '<tr>'+
              '<td class="js-drop-zone js-big-image" valign="middle" height="593" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' + 
            '</tr>' +
            '</table>' +
          '</td>' +
          '</tr>' +
        '</table>' +
        '<table class="js-multiple-page multiple-page" style="background-color:#FFF" page-number="1" active="false" align="center" bgcolor="#FFF" width="1124" height="733" border="0" cellpadding="0" cellspacing="0">' + 
          '<tr>' +
          '<td valign="top">' +
            '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
              '<tr>'+
                '<td>'+
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0">' +
                    '<tr>' +
                      '<td width="50%" style="padding: 20px 0; vertical-align:top">' +
                        '<table  width="100%" border="0" cellspacing="0" cellpadding="0" style="border-right: 1px dashed #002B5E">' + 
                          '<tr>' + 
                            '<td class="js-property-price" style="padding:10px 20px; color: #002B5E; font-size: 16px;"></td>' + 
                          '</tr>'+
                          '<tr>' +
                            '<td class="british-description" style="padding:10px 20px; color: #002B5E; font-size: 16px;">' +
                              '<div class="js-property-description"></div>' +
                              '<br>' +
                              '<a class="js-property-details" modifier-type="text" style="color: #002B5E; text-decoration:none;" href=""></a>' +
                            '</td>' +
                          '</tr>' + 
                          //agent section
                          '<tr class="js-agent"></tr>'+
                        '</table>'+
                      '</td>' + 
                '<td width="50%" style="padding: 20px 0; vertical-align:top">' + 
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0"> <tr> <td class="js-second-logo js-theme-modifier" modifier-type="text" style="padding:10px 14px; color: #002B5E"></td></tr></table> </td></tr></table> </td></tr>' +
            '</table>' +
          '</td>' +
          '</tr>' +
        '</table>' + 
        '</td>' +
        '</tr>' + 
        '</table>' +
        '</td>' +
        '</tr>' +
   '</table>'
}