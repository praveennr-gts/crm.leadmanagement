var template = {
  "version": 1.2,                  //version 1.1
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
  "hasLayoutsInComponentsFolder": true,
  "wordsnumber": 130, 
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
      "footer":false,
      "theme": false,
      "page": false
  },
   addData : function (generateBrochure, data) {
      var listingData = generateBrochure.listingData;
      var agentData = (data != undefined) ? data : generateBrochure.agentData;
      var main = generateBrochure.iframe;
      var el = undefined;
      var me = generateBrochure;

      me.template.addAgentData(me);
      me.addCustomDetails(listingData);

     el = main.find(".js-property-address");
      if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
         
      el = main.find(".js-message");
      me.flyerContent.propertyDetail = el.html().replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "");

      me.companyLogo(me.agentData, ".js-header-logo", "white",'400px');
      //me.companyLogo(me.agentData, ".js-second-logo", "black");
   },
   addAgentData : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = false;
        //A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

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
   textEditor : function (e, generateBrochure) {
        var me = generateBrochure,
            el = $(e.currentTarget),
            content = '';

        content = el.html().replace(/<br\s*[\/]?>/gi, "\n").replace(/<\/?[^>]+(>|$)/g, "");

        var html = '' +
            '<div class="js-edit-box edit-box">' + '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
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
   "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
     '<tr>' +
      '<td>' +
      '<table bgcolor="#FFF" class="js-main-container main-container" align="center" width="1124" border="0" cellpadding="0" cellspacing="0">'+
        '<tr>'+
          '<td>' +
           '<table class="js-multiple-page multiple-page" page-number="0" active="true" width="1124" height="733" border="0" cellpadding="0" cellspacing="0" style="background-color: #4CB9D4;">' + 
                  '<tr>' +
                     '<td class="js-big-image js-drop-zone" align="center" width="100%" height="100%" style="font-family:&#39;Fjalla One&#39;,&#39;sans-serif&#39;; color:#FFFFFF; font-size:14px;" bgcolor="#DDD">Drop image here'+
                    '</td>'+
                    '<td>'+
                      '<div align="center" style="position:absolute; top: 45px; left:26%; color:#FFFFFF; font-size:115px; border-color:white; border-style: dotted;border-width: 3px 0;font-family: &#39;Roboto Condensed&#39;;">JUST<span style="font-family: &#39;Playfair Display SC&#39;;font-weight:bold;">SOLD</span>'+ 
                      '</div>'+
                      
                      '<div class="js-header-logo"  style="position:absolute; top:588px; left:32%;" align="center" width="100%">'+
                      '</div>'+ 
                  '</td>'+
                '</tr>' +
              '</table>' +
                
        '<table class="js-multiple-page multiple-page" page-number="1" active="false" align="center" width="1124" height="733" border="0" cellpadding="0" cellspacing="0"  style="background-color: #FFFFFF;">' + 
        '<tr>' +
          '<td valign="top" style="padding:45px;">' +

            '<table align="left" border="0" cellpadding="0" cellspacing="0" width="50%" height="100%" style="float:left;"> ' +
              
               '<tr>' +
                 '<td valign="top" height="60%">' +
                    
                    '<div style="padding:0 0 10px 0;color:#4CB9D4;ffont-family:&#39;signika&#39;;font-weight:700; font-size:35px;border-bottom: 2px solid #000000;">JUST SOLD !'+
                    '</div>'+
                  
                   
                    '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                        '<tr>'+ 
                          '<td width="100%" class="js-property-address" style="padding:10px 0; color: #000000; font-family: &#39;Open Sans Condensed&#39;;font-weight:lighter 200; font-size: 24px;" valign="middle" align="left"></td>'+ 
                        '</tr>'+
                        '<tr>'+ 
                          '<td width="100%" style="padding:5px 0 10px; font-family: &#39;Open Sans Condensed&#39; font-weight:lighter 300; color: #000000; font-size: 17px; text-align:left;word-spacing: 0;">'+
                            '<div class="js-message js-edit-text edit-text" data-type="custom">'+
                            '<span>I am pleased to announce my recent sale of </span>'+
                            '<span class="js-property-address"></span>'+
                            '<span>! with my assistance you too can have a similarly smooth and successful transaction.Please don\'t hesitate to contact me with any questions about this safe, as well as any others in the area.<p>We are still very much in a seller\'s market, with limited inventory, and it would be my pleasure to help you capitalize on this! Now just might be the time to be opportunistic.. </p><p>Thank you!</p></span>'+
                            '</div>'+
                          '</td>'+ 
                       '</tr>' + 
                     '</table>' +

                '</td>' +
              '</tr>' +


           '<tr class="js-agent"></tr>'+

         '<tr>'+
            '<td valign="bottom" height="10%">'+
              '<table align="left" width="100%" border="0" cellpadding="0" cellspacing="0">'+
                 '<tr>'+
                    '<td class="js-second-logo1" width="100%" align="left"><span style="color:#8E908F;font-size:22px;font-family:&#39;signika&#39;;font-weight:700;">ASK</span><span style="color:#4CB9D4;font-size:22px;font-family:&#39;signika&#39;;font-weight:700;">ELLIMEN.COM</span>'+
                    '</td>'+
                '</tr>'+
              '</table>'+
            '</td>'+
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
      '</table>'
}