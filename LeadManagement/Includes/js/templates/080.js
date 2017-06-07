var template = {                   
  "version": 2.1,                  //version 1.2; 
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "17.38in",     //height per page 1031px - 4 pages //after refactoring 1)1027px, 2)1028px 3)1027px 4)1028px
    "page-width" : "11.38in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Bold', file: 'BentonSans-Bold.ttf'},
            {name: 'BentonSansRegular', file: 'BentonSansRegular.ttf'},
            {name: 'MercuryDisplayBoldItalic',   file: 'Mercury_Display_Bold_Italic.ttf'},
            {name: 'MinionProRegular', file: 'MinionPro-Regular.ttf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'MercuryDisplayItalic', file: 'MercuryDisplayItalic.ttf'}],
  "supportForAgentCustomization": true,
  "menu": {
    "header":false,
    "image": false,
    "text": false,
    "agent": false,
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "textpageoneone": 'content1',
    "header":         'content2',
    "textpagethree": 'content3',
    "pageoneimageFour":  'content4'
  },
  //-------------render--------------
 render : function (me) {
    me.agentScheme = [-1,-1,-1];
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false,
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, 'white'),  
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 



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

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 1,
      'text':  me.listingData.AddrCity+', '+me.listingData.AddrState+' '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
        'id': 3,
        'text': me.listingData.Bedroom,
        'type': "single-row",
        'height': 51
      },{
        'id': 4,
        'text': me.listingData.BathsFull,
        'type': "single-row",
        'height': 47
      },{
        'id': 5,
        'text': me.listingData.BathsPartial,
        'type': "single-row",
        'height': 47
      },{
      'id': 6,
      'text': me.listingData.IdMLS,
      'type': "single-row"
    },{
      'id': 7,
      'text': "Offered at" + ' ' + me.listingData.Price,
      'type': "single-row"
    }];

    //load each section
    me.template.changeAgentLayout("0", me, true, "layout");
    me.template.changeHeaderLayout(me);
    me.template.pageThreeTextLayout(me);
    me.template.pageFourImageFour(me);
  },
  //-------------sections--------------
  // changeTextLayout : function(me){
  //   var p = me.currentTemplateParams;
  
  //   var options = {
  //     "text2": me.textEditorCollection[2],
  //     "text3": me.textEditorCollection[3],
  //     'logo': { 'url': p.LogoURL}
  //   };
  //   me.renderSection(true, null, options, "text");
  // },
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
    }
  },
  // 
  changeAgentLayout : function(layout, me, add, action){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-oner:visible"),
        p = me.currentTemplateParams;

        me.storeImages();

        switch (action){
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        switch (layout) {
          case "0":
                 var options = {
                          "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL),
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5],
                          "text6": me.textEditorCollection[6],                          
                          "text7": me.textEditorCollection[7],
                          'logo': { 'url': p.LogoURL}
                        };
                console.log(options);
                me.renderSection(section, "#textpageoneonelayout1", options, "textpageoneone");
          break;
          case "1": 
                 var options = {
                          "agent": me.template.agentOptions(me, A1, false, me.currentTemplateParams.LogoURL)
                        };
                        console.log(options);
                me.renderSection(section, "#textpageonetwolayout1", options, "textpageoneone");
          break;
        };
        me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
  },
  pageThreeTextLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "text2":me.textEditorCollection[2]
    };
    me.renderSection(true, null, options, "textpagethree");
  },
  pageFourImageFour : function (me){
    var p = me.currentTemplateParams;

    var size = [344, 184, ,340,""]; 
     var images = me.renderImage(size);
     var options = {
              top: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 4px 4px 0px'},
                                    {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'0px 4px 4px 4px'},
                                    {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'0px 0px 4px 4px'}] 
                          },
              middle: { 'images': [{height: size[0], width: size[1], url: images[4], urlO: me.cachedImages[4],padding:'4px 4px 4px 0px'},
                                    {height: size[0], width: size[1], url: images[5], urlO: me.cachedImages[5],padding:'4px 4px 4px 4px'},
                                    {height: size[0], width: size[1], url: images[6], urlO: me.cachedImages[6],padding:'4px 0px 4px 4px'}] 
                          },
              bottom: { 'images': [{height: size[0], width: size[1], url: images[4], urlO: me.cachedImages[4],padding:'4px 4px 0px 0px'},
                                    {height: size[0], width: size[1], url: images[5], urlO: me.cachedImages[5],padding:'4px 4px 0px 4px'},
                                    {height: size[0], width: size[1], url: images[6], urlO: me.cachedImages[6],padding:'4px 0px 0px 4px'}] 
                          }           
            };
    me.renderSection(true, null, options, "pageoneimageFour");
  },
  changeHeaderLayout : function(me){
    var p = me.currentTemplateParams;
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(true, null, options, "header");
  },
   agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
     var imageWidth = 136,
        imageHeight = 170;
   modifier = function(agent){
       var agentName1Abbr = "", agentNameAbbr = [];
        (/\s/.test($.trim(agent.AgentName))) ? agentNameAbbr = $.trim(agent.AgentName).split(' ') : agentNameAbbr.push($.trim(agent.AgentName));
       for (var i = 0; i < agentNameAbbr.length ; i++) {
         agentName1Abbr += agentNameAbbr[i].charAt(0);
       }
       var AgentAddressHTML = agent.AddressStreet+' , '+agent.AddressCity+'  , '+agent.AddressState+' '+agent.AddressZip;

      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'agentNameAbbr': agentName1Abbr.toLowerCase(),
        'phone': agent.AgentPhonePrimary,
        'officephone': agent.AgentPhoneOffice, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'AgentAddressHTML':AgentAddressHTML, 
        'url': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2),
        //'Logo': Logo
    }
  }
}