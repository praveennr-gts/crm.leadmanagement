var template = {                   
  "version": 1.2,                  //version 1.1
  "documenttype":"newsletter",     //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
   "agentLayout" : "#agentlayout1",
  "imageasbackground": false,
  "multipleagents": false,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "menu": {
    "header":false,
    "image":false,
    "text":{
      "active":false,
      "layouts":[
        {"id":0, "active":true , "name":"one column"},
        {"id":1, "active":false, "name":"two column"}
      ]
    },
    "agent": {
      "active":false,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"2 agents"},
          {"id":1, "active":false, "name":"1 agent"}
        ]
      },
      "content":false,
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
        {"id":0, "active":true , "name":"center"},
        {"id":1, "active":false, "name":"left aligned"}
      ]
    },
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
  addData: function(generateBrochure, data) {
      var me = generateBrochure;
      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = $(".js-main-table:visible");
      var el = undefined;

      el = main.find(".js-property-address1");
      if (listingData.Address != '' && listingData.Address != null) el.text(listingData.Address);
      el = main.find(".js-property-address2");
      if (listingData.AddrCity != '' && listingData.AddrCity != null) el.text(listingData.AddrCity+", "+listingData.AddrStateAbbr+", "+listingData.AddrZip);

      $(".mycolumn2").before("<!--[if !mso]><!-->");
      $(".mycolumn2").after("<!--<![endif]-->");

      main.find(".mycolumn2").attr('style', 'display: none !important');

      //add property description
      el = main.find(".js-property-description");
      if (agentData.IdWebsite == 242) 
        var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
      else
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
      el.html(data);

       if (agentData.IdWebsite == 525) {
        main.find($(".js-address-price")).html(listingData.AddressDisplay +", Belize"+ '<br>' + text);
       }

      if (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) {
        main.find(".js-property-addressdisp").html(listingData.AddrDisplay);
      }
      
       el = main.find($(".js-advertiser-name"));
        el.empty();
        if (listingData.AdvertiserName != '' && el != undefined && listingData.AdvertiserName != null) {
            el.append(listingData.AdvertiserName.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };

      el = main.find(".js-property-price");
        if (listingData.Price != '' && listingData.Price != null) el.text(listingData.Price);

      me.companyLogo(me.agentData, ".js-header-logo", "white", "500");
      me.companyLogo(me.agentData, ".js-second-logo", "black", "500");

      //add agent details
      me.template.addAgentData(me);

      //adding footer logo
      me.companyLogo(me.agentData, ".js-footer-logo", "white");

     if (agentData.IdWebsite == 525) {
       main.find($(".js-header-title")).css("color","#666");
       main.find($(".js-advertiser-name")).css("color","#666");
     }

     if (agentData.IdWebsite == 552) {
           main.find($(".js-theme-modifier")).css("background-color","rgb(22, 115, 120)");
           main.find($(".js-footer-list")).css("background-color","rgb(22, 115, 120)");
           
         }

       if (agentData.IdWebsite == 479) {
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
        'Agent2': A2,
        'Listing': me.listingData,
        'agentData': me.agentData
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

      var listingData = me.listingData;
      if (me.agentData.IdWebsite == 242) 
        var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
      else
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");

      //console.log("A1:>> "+JSON.stringify(A1));
      var section = me.modal.find(".js-agent:visible");
      //var options = me.template.agentOptions(me, A1, A2, false);
      var options = {
         'text': {'desc': data},
         'agent': me.template.agentOptions(me, A1, A2, true)
      };    
      console.log("A1:>> "+JSON.stringify(options));
      me.renderSection(section, "#agentlayout1", options, "agent");

    },
     changeAgentLayout : function (layout, documentType, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
      var section =  me.modal.find(".js-agent:visible");
      var p = me.currentTemplateParams, listingData = me.currentTemplateParams.Listing ;

      if (p.agentData.IdWebsite == 242) 
        var data = listingData.CommentsAlternative.replace(/<\/?[^>]+(>|$)/g, ""); 
      else
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");

      switch (action){
        //LAYOUT
        case "layout":
          me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
          switch (layout) {
            case "0":
                  //var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);
                  var options = {
                     'text': {'desc': data},
                     'agent': me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1)
                  };
                  me.template.agentLayout = "#agentlayout1";
                  me.renderSection(section,  me.template.agentLayout, options, "agent");
            break;
            case "1": 
                  // var options = me.template.agentOptions(me, A1, false, me.agentScheme[1]==1);
                  var options = {
                     'text': {'desc': data},
                     'agent':  me.template.agentOptions(me, A1, false, me.agentScheme[1]==1)
                  };
                   me.template.agentLayout = "#agentlayout2";
                  me.renderSection(section,  me.template.agentLayout, options, "agent");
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
                 // var options = me.template.agentOptions(me, A1, A2, false);
                  var options = {
                     'text': {'desc': data},
                     'agent': me.template.agentOptions(me, A1, A2, false)
                  };
                  me.renderSection(section,  me.template.agentLayout, options, "agent");
            break;
            case "1":
                 // var options = me.template.agentOptions(me, A1, A2, true);
                  var options = {
                     'text': {'desc': data},
                     'agent': me.template.agentOptions(me, A1, A2, true)
                  };
                   me.renderSection(section,  me.template.agentLayout, options, "agent");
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

            var agentemail = A1.AgentEmail;
                      if(A2){
                            var length=25;
                           if (agentemail != undefined && agentemail.length > length){

                              agentemail = agentemail.substring(0, length)+"<br>"+agentemail.substring(length,agentemail.length);
                              
                            }else{
                              agentemail = agentemail;
                            }
                          }


                        var agentUrl = A1.AgentUrl;
                        if(A2){
                            var length=25;
                           if (agentUrl != undefined && agentUrl.length > length){

                              agentUrl = agentUrl.substring(0, length)+"<br>"+agentUrl.substring(length,agentUrl.length);
                              
                            }else{
                              agentUrl = agentUrl;
                            }
                          }

                          var agentemail1 = A2.AgentEmail;
                      if(A2){
                            var length=25;
                           if (agentemail1 != undefined && agentemail1.length > length){

                              var agentemail = agentemail1.substring(0, length)+"<br>"+agentemail1.substring(length,agentemail1.length);
                              
                            }else{
                              var agentemail = agentemail1;
                            }
                          }


                        var agentUrl1 = A2.AgentUrl;
                        if(A2){
                            var length=25;
                           if (agentUrl1 != undefined && agentUrl1.length > length){

                              var agentUrl = agentUrl1.substring(0, length)+"<br>"+agentUrl1.substring(length,agentUrl1.length);
                              
                            }else{
                             var agentUrl = agentUrl1;
                            }
                          }

                  var options = {
                    'agent':{
                     'Agent1': (A1 == false) ? false :{
                      'AgentName': A1.AgentName,
                      'AgentTitle': (me.agentScheme[1]==1 || (A1.AgentTitle == void 0 && A1.AgentTitle == void 0)) ? false : A1.AgentTitle,
                      'AgentEmail': A1.AgentEmail,
                      'agentemail':agentemail,
                      'agenturl': agentUrl,
                      'AgentWebsite': A1.AgentUrl,
                      'AgentProfile': A1.AgentProfile,
                      'AgentAddressHTML': A1.AgentAddressHTML,
                      'AgentPhonePrimary': A1.AgentPhonePrimary,
                      'AgentPhoneOffice': A1.AgentPhoneOffice,
                      'AgentPhoto': me.generateImage(80, 120, A1.AgentPhoto, true)
                     },
                     'Agent2': (A2 == false) ? false : {
                      'AgentName': A2.AgentName,
                      'AgentTitle': (me.agentScheme[1]==1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                      'agentemail':agentemail,
                      'agenturl': agentUrl,
                      'AgentWebsite': A2.AgentUrl,
                      'AgentAddressHTML': A2.AgentAddressHTML,
                      'AgentEmail': A2.AgentEmail,
                      'AgentProfile': A2.AgentProfile,
                      'AgentPhonePrimary': A2.AgentPhonePrimary,
                      'AgentPhoneOffice': A2.AgentPhoneOffice,
                      'AgentPhoto': me.generateImage(80, 120, A2.AgentPhoto, true)
                     },
                   },
                     'text': {'desc': data}
                  };
                  me.renderSection(section,  me.template.agentLayout, options, "agent");
            break;
            case "1":
                  if (p.DefaultAgent.AgentTitle == void 0) { me.agentScheme[1]=1 }
                  me.agentScheme[0] = 1;
                  var options = {
                    'agent':{
                     'Agent1': p.DefaultAgent,
                     'Agent2': false,
                    },
                    'text': {'desc': data}
                  };
                   me.renderSection(section,  me.template.agentLayout, options, "agent");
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

        var agentemail = A.AgentEmail;
            if(A2){
                  var length=25;
                 if (agentemail != undefined && agentemail.length > length){

                    agentemail = agentemail.substring(0, length)+"<br>"+agentemail.substring(length,agentemail.length);
                    
                  }else{
                    agentemail = agentemail;
                  }
                }


              var agentUrl = A.AgentUrl;
              if(A2){
                  var length=25;
                 if (agentUrl != undefined && agentUrl.length > length){

                    agentUrl = agentUrl.substring(0, length)+"<br>"+agentUrl.substring(length,agentUrl.length);
                    
                  }else{
                    agentUrl = agentUrl;
                  }
                }


        return (A == false) ? false : {
              'AgentName': A.AgentName,
              'AgentName': A.AgentName,
              'AgentTitle': title ? false : A.AgentTitle,
              'agentemail':agentemail,
              'AgentEmail': A.AgentEmail,
              'AgentPhonePrimary': A.AgentPhonePrimary,
              'AgentPhoneOffice': A.AgentPhoneOffice,
              'agenturl': agentUrl,
              'AgentWebsite': A.AgentUrl,
              'AgentProfile': A.AgentProfile,
              'AgentAddressHTML': A.AgentAddressHTML,
              'AgentPhoto': me.generateImage(80, 120, A.AgentPhoto, true)
        }
      }
      return {
          'Agent1': modifier(A1),
          'Agent2': modifier(A2)
      }
    },
  "html":'<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
      '<td>'+
          '<table bgcolor="#FFF" class="js-main-container" width="600" align="center" border="0" cellpadding="0" cellspacing="0" style="background-color:#FFF;">'+

              '<tr class="js-theme-modifier" modifier-type="background" bgcolor="#002B5E">'+
                  '<td valign="middle" style="padding:20px;">'+
                      '<table width="100%" border="0" cellpadding="0" cellspacing="0" >'+
                          '<tr style="font-size:15px;">'+
                            '<td align="left"  width="50%">'+
                              '<table width="100%" border="0" cellpadding="0" cellspacing="0" style="border:none;">'+
                                '<tr>'+
                                '<td class="js-property-address1" valign="middle" width="100%" align="left" style="font-size:14px;border:none;color:#FFFFFF;"></td>'+
                                '</tr>'+
                                '<tr>'+
                                '<td class="js-property-address2" valign="middle" width="100%" align="left" style="font-size:14px;border:none;color:#FFFFFF;"></td>'+
                               '</tr>'+
                               '</table>'+
                            '</td>'+
                              '<td class="js-header-logo" valign="middle" width="50%" align="right" style="border:none;color:#FFFFFF;">'+
                              '</td>'+
                          '</tr>'+
                      '</table>'+
                  '</td>'+
              '</tr>'+

              '<tr class="js-images">'+
                  '<td valign="top">'+
                      '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                          '<tr>'+
                              '<td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                  'Drop image here'+
                              '</td>'+
                          '</tr>'+
                          '<tr>'+
                              '<td valign="top">'+
                                  '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                      '<tr>'+
                                          '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%" style="background-color:#DDD">'+
                                                  '<tr>'+
                                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                  '</tr>'+
                                              '</table>'+
                                          '</td>'+
                                          '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%" style="background-color:#DDD">'+
                                                  '<tr>'+
                                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                  '</tr>'+
                                              '</table>'+
                                          '</td>'+
                                          '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                              '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="150" width="100%" style="background-color:#DDD">'+
                                                  '<tr>'+
                                                      '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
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

              '<tr>'+ 
                  '<td width="99%" style="vertical-align:top; padding: 10px 30px 0 30px;">'+
                    '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                      '<tr>'+ 
                        '<td class="js-property-addressdisp" valign="top"  style="width:80%;  text-align: left; color: #002B5E; font-weight:600; font-size: 18px;"></td>'+ 
                        '<td class="js-property-price" valign="top" style="text-align: right; width: 20%; color: #002B5E;  font-weight:600; font-size: 18px;"></td>'+
                      '</tr>'+
                    '</table>' +
                  '</td>'+ 
              '</tr>'+

              '<tr class="js-agent">'+
              '</tr>'+            

              '<tr> <td style="padding: 10px 0 0" class="js-footer-list"> <div align="center"> <table class="js-theme-modifier" modifier-type="background" border="0" cellspacing="0" cellspacing="0" width="600" style="background:#002349;">'+
        '<tr>' + 
          '<td style="border:none; padding:10px 20px">' + 
            '<div align="center" style="font-size:15px; font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;">'+
              '<table border="0" cellspacing="0" cellspacing="0" width="100%">' + 
                '<tr>' +
                  '<td width="60%" align="center" class="js-footer-information js-footer" style="padding: 5px 0">'+
                    '<div style="font-family:&#39;Georgia&#39;,&#39;sans-serif&#39;; font-size:13px; color:#FFF;" class="js-advertiser-name"></div>' +
                  '</td>' +
                 
                '</tr>' +
              '</table>'+
            '</div>' +
          '</td>' + 
        '</tr>'+
       
     '</table> </div></td>'+
     '</tr>'+

  '</table>'
}