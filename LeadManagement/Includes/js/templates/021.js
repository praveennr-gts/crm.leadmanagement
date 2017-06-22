var template = {
  "version": 1.2,
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   // this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                     // this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": false, 
  "wordsnumber": 120,         // for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "5.63in",
    "page-width" : "8.63in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "wordsnumber": 235, 
  "menu": {
    "header":false,
    "image":false,
    "text":false,
    "agent": {
      "active":true,
      "source":{
        "options":[
          {"id":0, "active":true , "name":"listing agent"},
          {"id":1, "active":false, "name":"current agent"}
        ]
      }
    },
    "footer":false,
    "theme":false,
    "page": false
  },
   addData : function (generateBrochure, data) {
        var listingData = generateBrochure.listingData;
        var agentData = (data != undefined) ? data : generateBrochure.agentData;
        var main = generateBrochure.iframe;
        var el = undefined;
        var me = generateBrochure;

         el = main.find(".js-property-address1");
    el.text(listingData.Address+ ', ' +listingData.AddrCity);

        //me.addAgentData(agentData);
        me.addCustomDetails(listingData);

        main.find($(".js-property-details")).text("Visit " + listingData.SeoURL);

        //add property description
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
            me.flyerContent.propertyDetail = data;

        if (me.documentType == 0 && me.template.wordsnumber != undefined) {
            me.iframe.find(".js-property-description").html('<div class="js-edit-text edit-text" data-type="text">' + 
                                                                me.limitWords(data, me.template.wordsnumber) + 
                                                          '</div>');
        } else {
            me.iframe.find(".js-property-description").html(data);
        };

         el = main.find(".js-header-title");
        (agentData.AgentTitle != '' && agentData.AgentTitle != null) ? el.text(agentData.AgentTitle) : el.empty();

      el = main.find(".js-AgentAddressHTML");
        (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null) ? el.html(agentData.AgentAddressHTML) : el.empty();

      el = main.find(".js-property-addressdisp");
         if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) el.text(listingData.AddrDisplay);

          el = main.find(".js-property-addresscity");
         if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity);

       el = main.find(".js-header-address");
          if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
        
        el = main.find(".js-mlsid");
        if (listingData.IdMLS != '' && listingData.IdMLS != null && listingData.IdMLS !=0  && listingData.IdMLS !='0') el.text("MLS " + listingData.IdMLS);


         el = main.find(".js-listingid");
        if (listingData.Price != '' && listingData.Price != null && listingData.Price != 0 ) el.text("Listed at " +listingData.Price+" FS");

      el = main.find(".js-property-city");
        if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity);
      el = main.find(".js-property-bath");
        if (listingData.BathsCombined != '' && listingData.BathsCombined != null) el.text(listingData.BathsCombined + ' Bath ');
      el = main.find(".js-property-bed");
        if (listingData.Bedroom != '' && listingData.Bedroom != null) el.text(listingData.Bedroom + ' Bedroom ');

         el = main.find(".js-property-interiorarea");
        if (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null) el.text(listingData.SqFeetInteriorDisplay);
        else
          el.text(0);
        
    var parser = document.createElement('a');
        parser.href = listingData.SeoURL;           
        el = main.find(".js-agent-website");
        el.empty();
        (data.WebsiteURL != '' && el != undefined && data.WebsiteURL != null)? el.append(data.WebsiteURL).attr("href", 'http://' + data.WebsiteURL): el.append(parser.hostname).attr("href", 'http://' + parser.hostname);

         el = main.find(".js-website");
        el.empty();
        (agentData.AgentUrl != '' && el != undefined && agentData.AgentUrl != null)? el.append(agentData.AgentUrl).attr("href", agentData.AgentUrl): el.remove();

        el = main.find(".js-property-url");
        el.append('<div data-id="5" edit-align="left" class="js-new-edit " style=" margin: 10px 0 0 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; float:left;">'+parser.hostname+'</div>');

        me.companyLogo(me.agentData, ".js-header-logo", "white","180");
        me.companyLogo(me.agentData, ".js-second-logo", "black","200");

        // $('.js-header-logo img').attr('width','180');
        $('.js-header-logo img').css('margin','0 10px');
        me.template.addAgentData(me);
   },
    textEditor : function (e, generateBrochure) {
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
console.log(JSON.stringify(A1));
    var section = me.iframe.find(".js-agent");
    // var options = me.template.agentOptions(me, me.currentTemplateParams.Agent1, false, false); 
    var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);
    me.renderSection(section, "#agentlayout1", options, "agent");
  },
   changeAgentLayout : function (layout, documentType, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section =  me.iframe.find(".js-agent");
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
                    'AgentPhoto': me.generateImage(100, 130, A1.AgentPhoto, true)
                   },
                   'Agent2': (A2 == false) ? false : {
                    'AgentName': A2.AgentName,
                    'AgentTitle': (me.agentScheme[1]==1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                    'AgentWebsite': A2.AgentUrl,
                    'AgentAddressHTML': A2.AgentAddressHTML,
                    'AgentEmail': A2.AgentEmail,
                    'AgentPhonePrimary': A2.AgentPhonePrimary,
                    'AgentPhoto': me.generateImage(100, 130, A2.AgentPhoto, true)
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
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption option[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
    switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('source',  1, 'active',    false);
        me.menuUpdateSettings('agent', 0, 'source');
      break;
      case '[1,0,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true ),
        modifier('content', 0, 'active',    true ),
        modifier('content', 1, 'active',    false);
        me.menuUpdateSettings('agent', 0, 'content');
      break;
      case '[1,0,1]':
        modifier('layout',  0, 'active',    false);
        me.menuUpdateSettings('agent', 1, 'layout');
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
        me.menuUpdateSettings('agent', 1, 'layout');
        me.menuUpdateSettings('agent', 1, 'content');
      break;
      console.log(me.agentScheme);
    }
  },
  agentOptions: function(me, A1, A2, title){
    modifier = function(A){
      return (A == false) ? false : {
            'AgentName': A.AgentName,
            'AgentTitle': title ? false : A.AgentTitle,
            'AgentEmail': A.AgentEmail,
            'AgentPhonePrimary': A.AgentPhonePrimary,
            'AgentWebsite': A.AgentUrl,
            'AgentAddressHTML': A.AgentAddressHTML,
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
    '<table bgcolor="#FFF" class="js-main-container main-container" align="center" width="1124" border="0" cellpadding="0" cellspacing="0">'+
      '<tr>'+
        '<td>' +
            ' <table class="js-multiple-page multiple-page" style="background-color:#FFF;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#57585A" page-number="0" active="true" width="100%" height="733" align="center" cellpadding="0" cellspacing="0" border="0">'+
            ' <tbody>'+  
              ' <tr height="549">'+
                '<td valign="top">' +
                    '<table style="border:none;" width="100%" align="center" cellpadding="0" cellspacing="0">'+
                    '<tr>'+
                      '<td valign="top">'+
                        '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                          '<tr>'+
                            '<td class="js-big-image js-drop-zone" height="569" width="100%" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                              'Drop image here'+
                            '</td>'+
                          '</tr>'+
                        '</table>'+
                      '</td>'+
                    '</tr>'+
                  '</table>'+
                '</td>'+
              '</tr>'+
              ' <tr>'+
              ' <td width="30%" style="background-color:#00295C">'+
                ' <table border="0" style="border:none;" cellspacing="0" cellpadding="0" width="100%">'+
                ' <tr>'+
                  ' <td height="159">'+
                  '<table style="border:none;background-color:#00295C" class="js-left-agent" cellspacing="0" cellspacing="0" width="100%">' +
                  '<tr>' +
                      '<td valign="top" class="js-edit-text edit-text" type="custom" align="left" style="text-align:left;font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-weight:bold; padding-left:30px; padding-bottom:5px; font-size: 38px; color:#ffffff;">' +
                          '<div class="js-agent-name"></div>' +
                         '</td>' + 
                         '</tr>' + 
                  '<tr>'+ 
                      '<td valign="top" class="js-edit-text edit-text" type="custom" style="color: #ffffff; font-family:serif;; font-size: 30px; padding-left:30px; padding-top:0px;" align="left"><div class="js-property-address1"></div>'+ 
                      '</td>'+ 
                     '</tr>'+      
                    '</table>' +
                  '</td>'+
                    ' <td valign="bottom">'+
                  ' <table cellspacing="0" cellpadding="0" width="100%">'+
                   ' <tr rowspan="2">'+            
                    ' <td align="middle">'+
                    ' <div style="margin-top:-260px"><img src="https://s3.amazonaws.com/gtsmedia/[4447714f-44e5-4238-8ca6-ea3d58bbacdf]JUST-SOLD.png" title="JUST-SOLD.png" title="JUST-SOLD.png" width="210px" /> </div>'+
                     '</td>'+
                      '</tr>'+
                      '</table>'+
                      '</td>'+
                      '<td valign="middle" style="padding-right:50px" width="40%">'+
                      '<table cellspacing="0" cellpadding="0" width="100%">'+
                      '<tr rowspan="2">'+
                    ' <td align="right">'+
                   '  <img src="https://xcelerate-us.s3.amazonaws.com/logos/bright/GroupOne_Logo.png" width="300px" />'+
                ' </td>'+
                ' </tr>'+
                  ' </table>'+
                  ' </td>'+
                    ' </tr>'+
                     '  </table>'+
                ' </td>'+
              ' </tr>'+
            '</tbody>'+
           '</table>'+

          ' <table class="js-multiple-page multiple-page" page-number="1" active="false" width="100%" height="733" align="center" style="background-color:#FFF; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;;color:#57585A">'+
              '<tr class="js-agent"></tr>'+
           ' </table>'+

      ' </td>'+ 
    ' </tr>'+
  '</table>' +
      
    '</td>' +
   '</tr>' +
  '</table>'
}