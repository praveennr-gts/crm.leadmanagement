var template = {                   
  "version": 2.1,                 
  "documenttype":"flyer",          
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "9.04in",  
    "page-width" : "14.58in",    
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.otf'}],
  "supportForAgentCustomization": true,
  "menu": false,
  "config": { //each section is inserted inside the base html at a specific position
    "image":          'content1',
    "footer":         'content2',
    "imagepagetwo":   'content2'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': 'www.rodeore.com',
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 3,
      'text': me.listingData.AddrDisplay+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 4,
      'text': 'Rodeo Realty Inc. does not guarantee the accurecy of squresfootege, lot size or other information concerning the property by the seller. This is not intended as a solictation if your property is currently listed.. Rodeo Realty Marketing Department',
      'type': "single-row"
    },{
      'id': 5,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    }];


    //load each section
    me.template.changeImageLayout("0", me, true); 
    me.template.pageTwoImageLayout(me);
    me.template.changeFooterLayout("0", me, true);
  },
  //-------------sections--------------
  changeImageLayout: function (layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible");
  
    var showImage = true;

    //the images section containes other sections as property description and agent data so
    //we to keep those sections to add them back after new image layout is added
    me.storeImages();
    me.storeSectionToKeep();

            //          H  , W   , h  , w 
            var size = [1125, 936, 300, 906]; 
            var images = me.renderImage(size);
            var options = {
              "small": { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], containerwidth: '906'},
                                  {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2]},
                                  {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3],}] 
                      },
              "IMAGE": { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              "text0": me.textEditorCollection[0],
              "text1": me.textEditorCollection[1],
              "text2": me.textEditorCollection[2],
             
            };
            me.renderSection(section, "#imagelayout1", options, "image");
            me.addSectionToKeep();
       
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");

    switch (layout) {
      case "0":
        me.textEditorCollection[2].fontSize = 14;
        me.textEditorCollection[2].lineHeight = 18;
        var options = {
          "text2": me.textEditorCollection[2]
        }; 
        me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "1":
        me.textEditorCollection[2].fontSize = 12;
        me.textEditorCollection[2].lineHeight = 16;
        var options = {
          "text2": me.textEditorCollection[2]
        };
        me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "2":
        me.textEditorCollection[2].fontSize = 14;
        me.textEditorCollection[2].lineHeight = 18;
        var options = {
          "text2": me.textEditorCollection[2]
        };
        me.renderSection(section, "#textlayout2", options, "text");
      break;
        me.renderSection(section, "#textlayout3", options, "text");
      break;
      case "3":
        me.textEditorCollection[2].fontSize = 12;
        me.textEditorCollection[2].lineHeight = 16;
        var options = {
          "text2": me.textEditorCollection[2]
        };
        me.renderSection(section, "#textlayout1", options, "text");
      break;
    }
  },
changeFooterLayout : function(layout, me, add){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-footer:visible"),
        p = me.currentTemplateParams,
        agentData = (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
        WebsiteURL = p.DefaultAgent.WebsiteURL;
        console.log(me.agentData)
    var options = {
      "agent": me.template.agentOptions(me, agentData, WebsiteURL, true, 148, 171, 0, 400),
      'logo': { 'url': p.LogoURL},
      'text4': me.textEditorCollection[3],
      'text5': me.textEditorCollection[4]
    };
    me.renderSection(section, "#footerlayout1", options, "footer");
  },
  
  pageTwoImageLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "IMAGE": { "height": 930, "width": 936 }
    };
    me.renderSection(true, null, options, "imagepagetwo");
  },
  

  
  agentOptions: function(me, agent, WebsiteURL,image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'websiteURL':WebsiteURL, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  }
}