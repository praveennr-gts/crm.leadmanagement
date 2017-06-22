var template = {                   
  "version": 2.1,                  //version 2.1; 
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "8.63in",     
    "page-width" : "11.13in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Bold', file: 'BentonSans-Bold.otf'},
            {name: 'BentonSans-Light', file: 'BentonSans-Light.otf'},
            {name: 'MercuryDisplayBold', file: 'MercuryDisplayBold.ttf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'MercuryDisplayBoldItalic', file: 'Mercury_Display_Bold_Italic.ttf'},
            {name: 'MercuryDisplayItalic', file: 'MercuryDisplayItalic.ttf'}],
  "supportForAgentCustomization": true,
  "menu": false,
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "image":  'content2',
    "text":   'content3',
    "footer": 'content4',
    "custom": 'content5'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURLWhite': me.new_companyLogo(AD, 'white'),
      'LogoURLDark': me.new_companyLogo(AD, 'black'),
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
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
      'type': "property-description"
    },{
      'id': 3,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 4,
      'text': me.listingData.AddrDisplay,
      'type': "single-row"
    }, {
      'id': 5,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 6,
      'text': me.listingData.AddrCity,
      'type': "single-row"
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeImageLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); 
    me.template.customTextLayout(me);
    me.template.changeFooterLayout("0", me, true);
  },

  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
      'logo': { 'url': p.LogoURLWhite}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;

    //          H  , W   
    var size = [990, 1447]; 
    var images = me.renderImage(size);
    var options = {
      'image': { 'height': size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] }
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },

  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams,
      agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData];
    
    var options = {
      'text2': me.textEditorCollection[2],
      'text3': me.textEditorCollection[3],
      'text4': me.textEditorCollection[4],
      'text5': me.textEditorCollection[5],
      'text6': me.textEditorCollection[6],
      "agent": me.template.agentOptions(me, agentData[0], true, 115, 135, 0, "100%")
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeFooterLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-footer:visible");
    var p = me.currentTemplateParams;
  
    var options = {
      "logo": { "url": p.LogoURLDark},
      "text4": me.textEditorCollection[4]
    };
    me.renderSection(true, "#footerlayout1", options, "footer");
  },

  customTextLayout : function(me){;
  
    var options = {
      "text3": me.textEditorCollection[3],
      "text5": me.textEditorCollection[5],
      "text6": me.textEditorCollection[6]
    };
    me.renderSection(true, "#customlayout1", options, "custom");
  },

  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      console.log(me);
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,//.replace(/\@/g,"@<br />"),
        'url'  : agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : agent.AgentPhoto,
        'width': containerWidth,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    };
    return modifier(agent);
  }
}