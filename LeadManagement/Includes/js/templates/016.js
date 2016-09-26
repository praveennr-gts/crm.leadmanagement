var template = {                   
  "version": 1.2,                  //version 1.2 (REVIEW NEEDED)
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "11.13in",     //1449px
    "page-width" : "8.63in",       //1124px
    "page-count" : 1
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.otf'}],
   //"wordsnumber":120, this was removed; some text sections have an attribute called "words" or the attribute is missing if the text has only one row and ellipsis
  "menu": {
      "header":false,
      "image":{
        "active":true,
        "layouts":[
          {"id":2, "active":false , "name":"1 image"},
          {"id":1, "active":false , "name":"3 images"},
          {"id":0, "active":false , "name":"4 images"}
        ]
      },
      "text":false,
      "agent": {
        "active":false,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"two agents"},
            {"id":1, "active":false, "name":"one agent"}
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
      "theme": false,
      "page": false
  },
  changeImageLayout : function (layout, documentType, me) {
    var section = me.modal.find(".js-images:visible");

    me.storeImages();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [550, 1124, 230, 372]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0]},
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '4px 2px 0 2px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '4px 0   0 2px'}] 
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "1":
            var size = [550, 1124, 230, 560]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '4px 2px 0 0'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '4px 0   0 2px'}]
                      }
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "2":
            var size = [784, 1124, '', '']; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0]},
              //big: { images: [{height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0],padding: '30px'}] },
              small: false
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
    }
  },
  addData : function(me, data){
      var listingData = me.listingData;
      var agentData = (data != undefined) ? data : me.agentData;
      var main = $(".js-main-table:visible");

      //add property description
        if (listingData.CommentsLong != '' && listingData.CommentsLong != null) {
            var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags
           // me.flyerContent.propertyDetail = data;
            //main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, me.template.wordsnumber) + '</div>');
           main.find($(".js-property-description")).text(me.limitWords(data, 80));
        };

        /*el = main.find(".js-property-addressDisplay");
        el.empty();
        (listingData.AddrDisplay != '' && listingData.AddrDisplay != null) ? el.text(listingData.AddrDisplay + " | ") : el.empty();*/
        
        el = main.find(".js-property-bedroom");
        el.empty();
        (listingData.Bedroom != '' && listingData.Bedroom != null) ? el.text((listingData.Bedroom == 1) ?  listingData.Bedroom + " Bedroom " : listingData.Bedroom + " Bedrooms ") : el.empty();


        el = main.find(".js-property-price");
        el.empty();
        (listingData.Price != '' && listingData.Price != null) ? el.text( listingData.Price) : el.empty();
                
        el = main.find(".js-property-bathroom");
        el.empty();
        (listingData.BathsCombined != '' && listingData.BathsCombined != null) ? el.text((listingData.BathsCombined == 1) ?  listingData.BathsCombined + " Bathroom " : listingData.BathsCombined + " Bathrooms ") : el.empty();
       
        el = main.find(".js-property-sqft");
        el.empty();
        (listingData.SqFeetInteriorDisplay != '' && listingData.SqFeetInteriorDisplay != null)? el.text(listingData.SqFeetInteriorDisplay + " Sf "): el.text("0 Sf "); 
        

     // me.template.addAgentData(me);
      me.addCustomDetails(listingData);
      me.companyLogo(me.agentData, ".js-header-logo", "black", "400","90px");
      me.template.addAgentData(me);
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

    var section = me.modal.find(".js-agent:visible");
    // var options = me.template.agentOptions(me, me.currentTemplateParams.Agent1, false, false); 
    var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);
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
 "html": '<table class="main-table js-main-table" style="background-color:#FFF;padding-left:30px" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF">' + 
    '<tr>'+
      '<td>'+
         '<table bgcolor="#FFF" class="js-main-container" width="1124" height="1449" align="center" border="0" cellpadding="0" cellspacing="0">'+
            '<tr class="js-images">'+
                '<td valign="top" >'+
                    '<table width="100%" border="0" cellpadding="0" cellspacing="0">'+
                        '<tr>'+
                            '<td class="js-drop-zone js-big-image" height="550" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">'+
                                'Drop image here'+
                            '</td>'+
                        '</tr>'+
                        '<tr>'+
                            '<td valign="top" style="padding:0px 0px 0px 0px">'+
                                '<table width="100%" border="0" cellspacing="0" cellpadding="0">'+
                                    '<tr>'+
                                        '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 0;">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="230" width="100%">'+
                                                '<tr>'+
                                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                '</tr>'+
                                            '</table>'+
                                        '</td>'+
                                        '<td class="js-small-image" width="33.3%" style="padding: 4px 2px 0 2px;">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="230" width="100%">'+
                                                '<tr>'+
                                                    '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>'+
                                                '</tr>'+
                                            '</table>'+
                                        '</td>'+
                                        '<td class="js-small-image" width="33.3%" style="padding: 4px 0 0 2px;">'+
                                            '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="230" width="100%">'+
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
                '<td width="100%" style="vertical-align:top; padding:0px 30px 0px 30px">'+
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                    '<tr>'+ 
                      '<td valign="top" width="745" style="color: #002B5E; font-size: 30px; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 0px 0 0 0;" valign="right">'+ 
                        '<span class="js-property-addressDisplay" style="color:#4AB8D3;overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap; font-weight:bold"></span><span class="js-header-address" style="color:#4AB8D3;overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap; font-weight:bold"></span>' +
                      '</td>'+
                    '</tr>'+
                  '</table>' +
                '</td>'+ 
            '</tr>'+
            '<tr>'+ 
                '<td width="100%" style="vertical-align:top; padding:0px 30px 0px 30px;">'+
                  '<table width="100%" border="0" cellspacing="0" cellpadding="0" >' +  
                    '<tr>'+ 
                      '<td valign="top" width="745" style="border-top:1px solid #6E6F71; border-bottom:1px solid #6E6F71; font-size: 20px; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; padding: 10px 0px 10px 0px;" valign="right">'+ 
                        '<span class="js-property-bedroom" style="color:#6E6F71; overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap;"></span>&#8226; <span class="js-property-bathroom" style="color:#6E6F71; overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap;"></span>&#8226; <span class="js-property-sqft" style="color:#6E6F71; overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap;"></span>&#8226; <span class="js-property-price" style="color:#6E6F71; overflow: hidden; text-overflow: ellipsis; width: 745px; white-space: nowrap;"></span>' +

                      '</td>'+
                    '</tr>'+
                  '</table>' +
                '</td>'+ 
            '</tr>'+

            '<tr class="js-text">'+
              '<td width="100%" style="padding:0px 30px 0px 30px">'+
                '<table border="0" cellpadding="0" cellspacing="0">'+
                  '<tr>'+ 
                    '<td width="100%" valign="top" style="padding:0px 0px 0px 0px; line-height: 22px; font-size: 20px; font-family:BentonSans-Book, &#39;Segoe UI&#39;,&#39;sans-serif&#39;; color: #6E6F71; text-align:left;">' + 
                      '<div style="height:160px;" data-id="2" type="property-description" words="120" wpl="20" class="js-new-edit"></div>' + 
                    '</td>'+
                  '</tr>' + 
                '</table>' +
              '</td>' +
            '</tr>' +

          '<tr>'+
            '<td width="100%" style="padding:0px 30px 0px 30px;">'+
              '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
                '<tr class="js-agent"></tr>'+
              '</table>'+
          '</td>'+
        '</tr>'+
        '<tr>'+
          '<td style="padding:0px 30px 0px 30px">'+
          '<table width="100%" cellpadding="0" cellspacing="0" border="0">'+
            '<tr>'+
              '<td padding-left:0px">'+
              '<img width="100%" src="https://xcelerate-us.s3.amazonaws.com/assets/douglaselliman/DE_footer.jpg">'+
              '</td>'+
            '</tr>'+         
          '</table>'+
          '</td>'+
        '</tr>'+
  '</table>'
}