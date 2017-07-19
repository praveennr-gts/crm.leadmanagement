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
    "page-height" : "5.63in",     //732px
    "page-width" : "11.13in",     //1447px
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSansBook', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSansBold', file: 'BentonSans-Bold.ttf'},
            {name: 'BentonSans-Light', file: 'BentonSans-Light.otf'}],
  "supportForAgentCustomization": true,
  "menu": {
      "header":{
        "active":true,
        "availableOnPage": 1,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"Just Listed"},
            {"id":1, "active":false, "name":"Just Sold"},
            {"id":2, "active":false, "name":"Under Contract"}
          ]
        },
        "content":{
          "options":[
            {"id":0, "active":true , "name":"White logo"},
            {"id":1, "active":false, "name":"Blue logo"}
          ]
        }
      },
      "image": false,
      "text": false,
      "agent": {
        "active": true,
        "availableOnPage": 2,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"1 agent"},
            {"id":1, "active":false, "name":"2 agents"}
          ]
        }
      },
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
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

    var bedroomText =  (me.listingData.Bedroom>1) ? ' bedrooms, ' : ' bedroom, ',
        bathText = (me.listingData.BathsFull>1) ? ' bathrooms, FMLS ' : ' bathroom, FMLS ';

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.AddrCity + ', ' + me.listingData.AddrState + ' ' + me.listingData.AddrZip,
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
      'text': AD.AgentAddressHTML,
      'type': "property-description"
    }, {
      'id': 5,
      'text': me.listingData.Bedroom + bedroomText + me.listingData.BathsFull + bathText + me.listingData.IdMLS + ' |  Offered for ' + me.listingData.Price,
      // 4 bedrooms, 3.5 bathrooms, FMLS 5562594 | Offered for $836,000
      'type': 'single-row'
    }, {
      'id': 6,
      'text': "Just<br/>Listed",
      'type': "single-row",
      'mandatory': false
    }, {
      'id': 7,
      'text': "Just<br/>Sold",
      'type': "single-row",
      'mandatory': false
    }, {
      'id': 8,
      'text': "Under<br/>Contract",
      'type': "single-row",
      'mandatory': false
    }];
    //load each section
   // me.template.PageOneHeaderLayout(me);
    me.template.changeHeaderLayout("3", me, true, "layout"); 
    //me.template.changeImageLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); //tetx layout has the logo and listing details
    me.template.changeAgentLayout("0", me, true, "layout"); //agent layout has the description text
    me.template.customTextLayout(me);
  },

  //-------------sections--------------
  changeHeaderLayout : function(layout, me,  add, action) {
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
    //for this type of layout we don't have any options available so we only need to load the default content    

    switch (action){
      case "layout":
             me.storeImages();
            //          H  , W   
            var size = [730, 1302]; 
            var images = me.renderImage(size);
        switch (layout) {
          case "0":
            var options = {
                'text6': me.textEditorCollection[6],
                'text0': me.textEditorCollection[0],
                'text1': me.textEditorCollection[1],
                'big': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
                'logo': { 'url': p.LogoURLWhite}
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "1":  
            var options = {
                'text6': me.textEditorCollection[7],
                'text0': me.textEditorCollection[0],
                'text1': me.textEditorCollection[1],
                'big': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
                'logo': { 'url': p.LogoURLWhite}
            };
            me.renderSection(section, "#headerlayout1", options, "header");        
          break;
          case "2":  
            var options = {
                'text6': me.textEditorCollection[8],
                'text0': me.textEditorCollection[0],
                'text1': me.textEditorCollection[1],
                'big': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
                'logo': { 'url': p.LogoURLWhite}
            };
            me.renderSection(section, "#headerlayout1", options, "header");        
          break;
          case "3":  
            var options = {
                'text6': me.textEditorCollection[8],
                'text0': me.textEditorCollection[0],
                'text1': me.textEditorCollection[1],
                'big': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
                'logo': { 'url': p.LogoURLWhite}
            };
            me.renderSection(section, "#headerlayout1", options, "header");        
          break;
        }
      break;
      case "content":
        switch (layout) {
          case "0":
            var options = {
                'logo':  { 'url': p.LogoURLWhite}
            };
            $(".logoimage").attr("src", p.LogoURLWhite);
            //me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "1":  
            var options = {
                'logo': { 'url': "https://xcelerate-us.s3.amazonaws.com/logos/custom/AtlantaFineHomes/atlantasir.png"} 
            };
            $(".logoimage").attr("src", "https://xcelerate-us.s3.amazonaws.com/logos/custom/AtlantaFineHomes/atlantasir.png");
            //me.renderSection(section, "#headerlayout1", options, "header");        
          break;
        }
      break;
    }
  },

  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    var options = {
      'text2': me.textEditorCollection[2],
      'text5': me.textEditorCollection[5]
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
          "agent": me.template.agentOptions(me, agentData[0], true, 0, "50%") 
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
        break;
      // case 1:
      //   options = {
      //     "leftAgent": me.template.agentOptions(me, agentData[0], false, 80, 120, 0, "50%"),
      //     "rightAgent": me.template.agentOptions(me, agentData[1], false, 80, 120, 1, "50%")
      //   }; 
      //   me.renderSection(section, "#agentlayout2", options, "agent");
      //   break;
    }
  },

  customTextLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      "logo": { "url": 'https://xcelerate-us.s3.amazonaws.com/logos/custom/AtlantaFineHomes/AFH.png'},
      "text4": me.textEditorCollection[4]
    };
    me.renderSection(true, "#customlayout1", options, "custom");
  },

  agentOptions: function(me, agent, showImage, id, containerWidth){
    var imageWidth = 100, imageHeight = 120;

    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': 'c. ' + agent.AgentPhonePrimary.replace(/\+1/g,"") + '  | o. ' + agent.AgentPhoneOffice.replace(/\+1/g,"") + ' | ', 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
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