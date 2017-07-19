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
    "page-height" : "17.13in",     //height per page 1031px - 4 pages //after refactoring 1)1027px, 2)1028px 3)1027px 4)1028px
    "page-width" : "11.13in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSansbold',   file: 'BentonSans-Book.ttf'},
            {name: 'BentonSanslight',   file: 'BentonSans-Light.ttf'},
            {name: 'MercuryDisplaySemiboldItalic',   file: 'MercuryDisplaySemiboldItalic.ttf'},
            {name: 'MercuryDisplayBold', file: 'MercuryDisplayBold.ttf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'}],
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
    "textpagefour":  'content4'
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
      'text': me.listingData.AddrCity,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 3,
      'text': "Offered at" + ' ' + me.listingData.Price,
      'type': "single-row"
    },{
      'id': 4,
      'text': "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Donec quam felis, ultricies nec, pellentesque eu, pretium quis, sem. Nulla consequat massa quis enim. Donec pede justo, fringilla vel, aliquet nec, vulputate eget, arcu. In enim justo, rhoncus ut, imperdiet.",
      'type': "property-description"
    },{
      'id': 5,
      'text': "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Donec quam felis, ultricies nec, pellentesque eu, pretium quis, sem. Nulla consequat massa quis enim. Donec pede justo, fringilla vel, aliquet nec, vulputate eget, arcu. In enim justo, rhoncus ut, imperdiet.",
      'type': "property-description"
    },{
      'id': 6,
      'text': "Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Donec quam felis, ultricies nec, pellentesque eu, pretium quis, sem. Nulla consequat massa quis enim. Donec pede justo, fringilla vel, aliquet nec, vulputate eget, arcu. In enim justo, rhoncus ut, imperdiet.",
      'type': "property-description"
    },{
      'id': 7,
      'text': "LOREM IPSUM DOLOR SIT AMET",
      'type': "property-description"
    }];

    //load each section
    me.template.changeAgentLayout("0", me, true, "layout");
    me.template.changeHeaderLayout(me);
    me.template.pageThreeTextLayout(me);
    me.template.pageFourTextLayout(me);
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
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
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
      "text4":me.textEditorCollection[4],
       "text7":me.textEditorCollection[7]
    };
    me.renderSection(true, null, options, "textpagethree");
  },
  pageFourTextLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "text5":me.textEditorCollection[5],
      "text6":me.textEditorCollection[6]
    };
    me.renderSection(true, null, options, "textpagefour");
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
        imageHeight = 125;
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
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