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
    "page-height" : "5.63in",     
    "page-width" : "8.63in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "menu": false,
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "image": 'content2',
    "text":   'content3',
    "agent":  'content3',
    "custom": 'content4'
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

    console.clear();
    console.log(AD, A1, A2);
    numberToWords = function(integer) {
      switch (parseInt(integer)) {
        case 0: return "Zero";
        case 1: return "One";
        case 2: return "Two";
        case 3: return "Three";
        case 4: return "Four";
        case 5: return "Five";
        case 6: return "Six";
        case 7: return "Seven";
        case 8: return "Eight";
        case 9: return "Nine";
        default: return integer;
      }
    };
    
    var bedroomText =  (me.listingData.Bedroom>1) ? ' Bedrooms | ' : ' Bedroom | ',
        bedroom = numberToWords(me.listingData.Bedroom),
        bathFText = (me.listingData.BathsFull>1) ? ' Bathrooms | ' : ' Bathroom | ',
        bathF = numberToWords(me.listingData.BathsFull),
        sqft = 'Approximately ' + me.listingData.SqFeetInteriorDisplay + ' SQ.FT.',
        agentInfo = A1.AgentName + ' ' + A1.AgentTitle + ' | ' + A1.AgentPhonePrimary + ' | ' + A1.AgentEmail;

    me.textEditorCollection = [{
      'id': 0,
      'text': 'Just Listed at ' + me.listingData.AddrCity + ' | ' + me.listingData.Address + ' | Offered at ' + me.listingData.Price,
      'type': "single-row"
    },{
      'id': 1,
      'text': bedroom + bedroomText + bathF + bathFText + sqft,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 3,
      'text': 'Offered at ' + me.listingData.Price,
      'type': "single-row"
    },{
      'id': 4,
      'text': AD.AgentAddressHTML,
      'type': "property-description"
    }, 
    {
      'id': 5,
      'text': '<span style="color:#FFFFFF; font-size: 18px; font-family: Segoe UI,sans-serif; font-weight: 600;">'+A1.AgentName+'</span><span style="color:#FFFFFF; font-size: 18px; font-family: Segoe UI,sans-serif; font-weight: 100;">'+A1.AgentDesignation+'</span><span style="color:#FFFFFF; font-size: 18px; font-family: Segoe UI,sans-serif; font-weight: 600;"> | '+A1.AgentPhonePrimary+'</span><span style="color:#FFFFFF; font-size: 18px; font-family: Segoe UI,sans-serif; font-weight: 100;"> | '+A1.AgentPhonePrimary+ '</span>',
      'type': "property-description"
    },
    {
      'id': 6,
      'text': 'JUST LISTED! ' + me.listingData.AddrDisplay,
      'type': "single-row"
    }, {
      'id': 7,
      'text': A1.AgentName + ' | ' + A1.AgentDesignation + ' | ' + A1.AgentPhonePrimary + ' | ' + A1.AgentEmail,
      'type': "property-description"
    }, {
      'id': 10,
      'text': 'JUST LISTED!',
      'type': "single-row"
    }];

    //load each section
    // me.template.changeImageLayout("0", me, true); 
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
    me.template.changeTextLayout("0", me, true); //tetx layout has the logo and listing details
    me.template.changeAgentLayout("0", me, true, "layout"); //agent layout has the description text
    me.template.customTextLayout(me);
  },

  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
      'text5': me.textEditorCollection[5],
      'text7': me.textEditorCollection[7],
      'logo': { 'url': p.LogoURLWhite}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;
    me.storeImages();
    //          H  , W   
    // var size = [585, 1074]; 
    var size = [420, 1074]; 
    var images = me.renderImage(size);
    var options = {
      'big': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
      'text10': me.textEditorCollection[8],
      'logo': { 'url': p.LogoURLWhite}
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },

  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    var options = {
      'text6': me.textEditorCollection[6],
      'text2': me.textEditorCollection[2],
      'text3': me.textEditorCollection[3]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"),
        options, agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout), showTitle;
    switch (parseInt(layout)) {
      case 0:
        options = {
          "agent": me.template.agentOptions(me, agentData[0], true, 110, 110, 0, "100%") 
        };
        console.log(options)
        me.renderSection(section, "#agentlayout1", options, "agent");
        break;
    }
  },

  customTextLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      "logo": { "url": p.LogoURLDark},
      "text4": me.textEditorCollection[4]
    };
    me.renderSection(true, "#customlayout1", options, "custom");
  },

  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'title': agent.AgentDesignation + ' | ' + agent.AgentTitle, 
        'email': agent.AgentEmail,
        'url'  : agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true),
        'width': containerWidth,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight,
        'SpokenLanguages': agent.AgentDecodeSpokenLanguages
      }
    };
    return modifier(agent);
  }
}