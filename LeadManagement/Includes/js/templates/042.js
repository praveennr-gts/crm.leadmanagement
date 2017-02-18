var template = {
  "version": 2.1,                   //version 2.1
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": true,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "pdfsettings": {
    "page-height" : "11.13in",    //1449px
    "page-width" : "8.63in"       //1124px
  },
  "logocolor": 'white',
  "fonts": [{name: 'GillSansLight',   file: 'GillSansLight.ttf'},
            {name: 'GillSans',   file: 'GillsansBold.otf'}],
   "menu": {
    "header":false,
    "image": false,
    "text": false,
    "agent": {
      "active":true,
      "layout":{
        "options":[
          { "id":0, "active":true , "name":"two agents"},
          { "id":1, "active":false, "name":"one agent"}
        ]
      }
    },
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "textpageoneone": 'content1',    
    "header": 'content2',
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
      'LogoURL': me.new_companyLogo(AD, 'black'),  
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
      'text': me.listingData.AddrDisplay,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.Address+', '+me.listingData.AddrCity,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 3,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 4,
      'text': 'Property URL',
      'type': "single-row",
      'mandatory': true
    }];

    //load each section

   me.template.changeAgentLayout("0", me, true, "layout");  
    me.template.changeHeaderLayout(me);
    
  },
  //-------------sections--------------
  pageOneImageLayout: function (me) {
    var p = me.currentTemplateParams;
    var options = { 
      "IMAGE": { "height": 558, "width": 1335 }
    };
   me.renderSection(true, null, options, "imagepageone");
  },
  
  changeAgentLayout : function(layout, me, add, action){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-one:visible"),
        p = me.currentTemplateParams;

        me.storeImages();
        me.storeSectionToKeep();
        switch (action){
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        switch (layout) {
          case "0":
          var size = ['', '', 220, 354];
                var images = me.renderImage(size);
                 var options = {
                      "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL),
                      "top":  { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1]}]
                                  },
                        "bottom": { images: [{height: size[2], width: size[3], url: images[2], url0: me.cachedImages[2]}]
                         },
                          "text1": me.textEditorCollection[0],
                          "text2": me.textEditorCollection[1],
                          "text3": me.textEditorCollection[2],
                          "text4": me.textEditorCollection[3],
                          "text5": me.textEditorCollection[4]
                        };
                me.renderSection(section, "#textpageoneonelayout1", options, "textpageoneone");
          break;
          case "1": 
          var size = ['', '', 220, 354];
                var images = me.renderImage(size);
                 var options = {
                          "agent": me.template.agentOptions(me, A1, false, me.currentTemplateParams.LogoURL),
                         "top":  { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1]}]
                                  },
                        "bottom": { images: [{height: size[2], width: size[3], url: images[2], url0: me.cachedImages[2]}]
                                  },
                          "text1": me.textEditorCollection[0],
                          "text2": me.textEditorCollection[1],
                          "text3": me.textEditorCollection[2],
                          "text4": me.textEditorCollection[3],
                          "text5": me.textEditorCollection[4]
                        };
                me.renderSection(section, "#textpageonetwolayout1", options, "textpageoneone");
          break;
        };
        me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
  },

  updateAgentMenu: function(me) {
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
  // changeTextLayout : function(layout, me, add){
  //   var section = (add == true) ? true : me.modal.find(".js-text:visible");
  //   var p = me.currentTemplateParams;

  //   var options = {
  //     "text1": me.textEditorCollection[0],
  //     "text2": me.textEditorCollection[1],
  //     "text3": me.textEditorCollection[2],
  //     "text4": me.textEditorCollection[3]
  //   };
  //   me.renderSection(section,"#footerlayout1", options, "text");
  // },
  changeHeaderLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      'text4': me.textEditorCollection[1],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(true, null, options, "header");
  },
  
  agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'websiteURL': me.listingData.SeoURL, 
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