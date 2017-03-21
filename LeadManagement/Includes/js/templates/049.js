var template = {                   
  "version": 2.1,                  //version 1.2; 
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "4.13in",  //537px     
    "page-width" : "6.13in",     //797px
    "page-count" : 2
  },
  "logocolor": 'white',
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},
            {name: 'FreigSanMedSC',   file: 'FreigSanMedSC.otf'},
            {name: 'FreigDisProMed',  file: 'FreigDisProMed.otf'}],
  "supportForAgentCustomization": true,
  "menu": {
      "header":false,
      "image":false,
      "text":false,
      "agent": false,
      "footer":false,
      "theme":false,
      "page": false
  },
 "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "image" : 'content1',
    "text"  : 'content2',
    "footer" : 'content3'
    // "image":  'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1];
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false,
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor),
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 
    console.log(AD,A1,A2)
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

    var l = me.currentTemplateParams.Listing;
    me.textEditorCollection = [{
      'id': 0,
      'text': l.AddrDisplay,
      'type': "single-row"
    },{
      'id': 1,
      'text': "Asking: "+l.Price,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    }];

    //load each section
    me.template.changeImageLayout("0", me, true);    
    me.template.changeTextLayout("0", me, true); 
    me.template.changeFooterLayout("0", me, true);
    

    //keep track of the changes done to the agent menu
    me.template.updateAgentMenu(me);
  },
  //-------------sections--------------
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    // console.log(p.Agent1, p.Agent2)
    me.agentScheme[0] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
    var options = {  
        text0: me.textEditorCollection[0],
        text1: me.textEditorCollection[1],
        text2: me.textEditorCollection[2],
        // text4: me.textEditorCollection[4],
        agent: me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL)
      };
    console.log(options)
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;

    me.storeImages();
    switch (layout) {
      case "0":
        //          H  , W   , h  , w 
        var size = [400, 407, 195, 300]; 
        var images = me.renderImage(size);
        var options = {
          big:{images: [{height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], padding: '0px 5px 0px 0px;'}]

          },
          small: { images: [{height: size[2], width: size[3], url: images[0], urlO: me.cachedImages[0], padding: '0px 0px 5px 0px;'},
                             {height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '5px 0px 0px 0px;'}]
                 }
        };
        me.renderSection(section, "#imagelayout1", options, "image");
      break;
    }
  },
  changeFooterLayout : function(layout, me, add){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-footer:visible"),
        p = me.currentTemplateParams,
        agentData = (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
        console.log(me.agentData)
    var options = {
      "agent": me.template.agentOptions(me, agentData, true, 148, 171, 0, 400),
      'text1': me.textEditorCollection[0]
    };
    me.renderSection(section, "#footerlayout1", options, "footer");
  },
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
   agentOptions: function(me, agent, image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'AgentName' : agent.AgentName, 
        'AgentPhonePrimary': agent.AgentPhonePrimary, 
        'AgentTitle': agent.AgentTitle, 
        'AgentEmail': agent.AgentEmail, 
        'AgentUrl': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  }
}