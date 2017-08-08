//Today TriFold
var template = {
  "version": 2.1,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": true,
  "pdfsettings": {
    "page-height" : "8.63in",    //1124px 
    "page-width" : "11.13",     //1449px
    "page-count" : 2
  },
  "fontFamily" : 0,   // 0: "Didot-Bold", 1: "Gotham-Light"
  "fonts": [{name: 'Gotham-Bold', file: 'Gotham-Bold.otf'},
            {name: 'Gotham-BoldItalic', file: 'Gotham-BoldItalic.otf'},
            {name: 'Gotham-Light', file: 'Gotham-Light.otf'},
            {name: 'Didot-Bold', file: 'Didot-Bold.ttf'}],
  "menu": {
    "header":{
      "active":true,
      "availableOnPage": 3,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"white logo"},
          {"id":1, "active":false, "name":"black logo"}
        ]
      },
      "content":{
        "options":[
          {"id":0, "active":true, "name":"DIDOT Font"},
          {"id":1, "active":false, "name":"GOTHAM Font"}
        ]
      }
    },
    "image":{
      "active":false,
      "layouts":[
        {"id":0, "active":true , "name":"1 image"},
        {"id":1, "active":false, "name":"2 images"},
        {"id":2, "active":false, "name":"4 images"}
      ]
    },
    "text":false,
    "agent": {
      "active":false,
      "availableOnPage": 2,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"1 agent"},
          {"id":1, "active":false, "name":"2 agents"}
        ]
      },
      "content":{
        "options":[
          {"id":0, "active":true , "name":"Headshot"},
          {"id":1, "active":false, "name":"Text-Only"}
        ]
      }
    },
    "footer":false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text": 'content2',
    "image": 'content3',
    "agent": 'content4',
    "pagetwotext": "content5"
  },

  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //as default we suppose we do not have any information available for any option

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
     }, {
      'id': 1,
      'text': me.listingData.AddrCity,
      'type': "single-row"
     }, {
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     }, {
      'id': 3, 
      'price':   me.listingData.Price,
      'charges': (me.listingData.MonthlyCCMaintainence != '')  ? me.listingData.MonthlyCCMaintainence : ' - ',
      'type':    me.listingData.DecodePropertyType,
      'mls':     me.listingData.IdMLS,
      'amenities': me.listingData.Inclusions.split(",").join(";<br>") ,
      'tax': (me.listingData.RealEstateTaxMonthly != '') ? me.listingData.RealEstateTaxMonthly : ' - ',
      'pet': (me.listingData.CatchAll = 'Pet PolicyPets Allowed.') ? 'Yes'  : 'No',
      'bedroom': me.listingData.Bedroom,
      'baths':   me.listingData.BathsFull,
      'rooms': parseInt(me.listingData.Bedroom) + parseInt(me.listingData.BathsFull),
      'surface': (me.listingData.SqFeetInteriorDisplay != '') ? me.listingData.SqFeetInteriorDisplay : ' - ',
      'chargesText': ((me.listingData.DecodePropertyType == "Condominium" || me.listingData.DecodePropertyType == "Condo") ? 'Common Charge' : ((me.listingData.DecodePropertyType == "Coop" || me.listingData.DecodePropertyType == "Cooperative" || me.listingData.DecodePropertyType == "Co-op") ? 'Maintenance' : false)),
      'bedroomText': ((me.listingData.Bedroom)>1) ? 'Beds' : 'Bed',
      'roomText': ((parseInt(me.listingData.Bedroom) + parseInt(me.listingData.BathsFull))>1) ? 'ROOMS' : 'ROOM',
      'bathText': ((me.listingData.BathsFull)>1) ? 'Baths' : 'Bath'
     }, {
      'id': 4,
      'text': 'OPTIONAL LINE',
      'type': "property-description"
     }];
    
    //load each section
    me.template.pageTwoText(me);
    me.template.changeHeaderLayout("0", me, true, "layout");
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "layout");
  },

  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add, action){
    layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
        me.storeImages();
    //          H  , W   
    var size = [1123, 1448]; 
    var images = me.renderImage(size); 
    //for this type of layout we don't have any options available so we only need to load the default content
    var headerLayout = ($('.js-activate-suboption[element="header"][active="true"]').attr("layout"));
    // console.log(layoutName);
    switch (action) {
      case "layout":
        switch (layout) {
          case 0:
            var options = {
               logo: {'url': p.LogoURLWhite},
               color: "#FFFFFF",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": (me.template.fontFamily == 0) ? "Didot-Bold" : "Gotham-Bold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case 1:
            var options = {
               logo: {'url': p.LogoURLDark},
               color: "#000000",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": (me.template.fontFamily == 0) ? "Didot-Bold" : "Gotham-Bold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
        }
      break;
      case "content":
        switch (layout) {
          case 0:
            var options = {
               logo: {'url': (headerLayout == 0) ? p.LogoURLWhite : p.LogoURLDark},
               color: (headerLayout == 0) ? "#FFFFFF" : "#000000",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": "Didot-Bold"
            };
            me.template.fontFamily = 0;
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case 1:
            var options = {
               logo: {'url': (headerLayout == 0) ? p.LogoURLWhite : p.LogoURLDark},
               color: (headerLayout == 0) ? "#FFFFFF" : "#000000",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": "Gotham-Bold"
            };
            me.template.fontFamily = 1;
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
        }
    }
  },
  changeTextLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible"),
      options ={
        "text2": me.textEditorCollection[2]
      };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  //imagetextpagetwo
  pageTwoText: function(me) {
    var options = {
      "text3": me.textEditorCollection[3],
      "text4": me.textEditorCollection[4]
    };
    me.renderSection(true, null, options, "pagetwotext");
  },
  changeAgentLayout : function (layout, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout);

    if (action == "layout") me.selectedAgentLayout = layout;
    if (action == "content") me.selectedAgentContent = layout;
    
    var showImage = (me.selectedAgentContent == 0) ? true : false;
    // console.log(agentData[0])
    switch (parseInt(me.selectedAgentLayout)) {
      case 0:
        options = { 
          sections: { 
              "agent": me.template.agentOptions(me, agentData[0], showImage, 120, 145, 0, "100%") 
            },
          right: false
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
      break;
      case 1:
        options = {
            sections: [{ 
              "agent": me.template.agentOptions(me, agentData[0], showImage, 120, 145, 0, "100%") 
            }, {
              "agent": me.template.agentOptions(me, agentData[1], showImage, 120, 145, 1, "100%") 
            }]
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
      break;
    }
  },
  changeImageLayout: function (layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;

    me.storeImages();
    switch (parseInt(layout)) {
        case 0:
            //          H  , W   , h  , w 
          var size = [745, 949, '', ''];
          var images = me.renderImage(size);
          var options = {
              IMAGE: {
                  'height': size[0],
                  width: size[1],
                  url: images[0],
                  urlO: me.cachedImages[0]
              }
          };
          me.renderSection(section, "#imagelayout1", options, "image");
          break;
        case 1:
          var size = ['', '', 368, 949];
          var images = me.renderImage(size);
          var options = {
            small: {
              'images': [{
                  height: size[2],
                  width: size[3],
                  url: images[0],
                  urlO: me.cachedImages[0],
                  containerheight: size[2] + 4,
                  padding: '0 0 4px 0'
                },
                {
                  height: size[2],
                  width: size[3],
                  url: images[1],
                  urlO: me.cachedImages[1],
                  containerheight: size[2] + 4,
                  padding: '4px 0 0 0'
                }
              ]
            }
          };
          me.renderSection(section, "#imagelayout2", options, "image");
          break;
        case 2:
            var size = [368, 471, 368, 470];
            var images = me.renderImage(size);
            var options = {
              small: {
                'top': [{
                    height: size[0],
                    width: size[1],
                    url: images[0],
                    urlO: me.cachedImages[0],
                    containerheight: size[0] + 4,
                    containerwidth: size[1] + 4,
                    padding: '0 4px 4px 0'
                  },
                  {
                    height: size[2],
                    width: size[3],
                    url: images[1],
                    urlO: me.cachedImages[1],
                    containerheight: size[2] + 4,
                    containerwidth: size[3] + 4,
                    padding: '0 0 4px 4px'
                  }
                ],
                'bottom': [{
                    height: size[0],
                    width: size[1],
                    url: images[2],
                    urlO: me.cachedImages[2],
                    containerheight: size[0] + 4,
                    containerwidth: size[1] + 4,
                    padding: '4px 4px 0 0'
                  },
                  {
                    height: size[2],
                    width: size[3],
                    url: images[3],
                    urlO: me.cachedImages[3],
                    containerheight: size[2] + 4,
                    containerwidth: size[3] + 4,
                    padding: '4px 0 0 4px'
                  }
                ]
              }
            };
            me.renderSection(section, "#imagelayout3", options, "image");
            break;
    }
  },
  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'office': agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'designation': agent.AgentDesignation,
        'address': agent.AgentAddressHTML, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : agent.AgentPhoto,
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  }
}