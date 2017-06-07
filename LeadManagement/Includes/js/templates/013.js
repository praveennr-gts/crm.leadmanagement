var template = {                   
  "version": 2.1,                  //version 2.1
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
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Medium', file: 'BentonSans-Medium.ttf'}],
   //"wordsnumber":120, this was removed; some text sections have an attribute called "words" or the attribute is missing if the text has only one row and ellipsis
  "supportForAgentCustomization": true,
  "menu": {
      "header":false,
      "image":{
        "active":true,
        "layouts":[
          {"id":0, "active":true ,  "name":"4 pic horiz."},
          {"id":1, "active":false , "name":"3 pic horiz."},
          {"id":2, "active":false , "name":"1 pic"},
          {"id":3, "active":false , "name":"3 pic vert."},
          {"id":4, "active":false , "name":"4 pic vert."},
          {"id":5, "active":false , "name":"4 pic square"}
        ]
      },
      "text":{
        "active":false,
        "layouts":[
          {"id":0, "active":true ,  "name":"full width column"},
          {"id":1, "active":false , "name":"column & bulleted list"},
          {"id":2, "active":false , "name":"bulleted list"}
        ]
      },
      "agent": {
        "active":false,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"1 agent"},
            {"id":1, "active":false, "name":"2 agents"},
            {"id":2, "active":false, "name":"3 agents"}
          ]
        },
        "content":{
          "options":[
            {"id":0, "active":true , "name":"Headshot"},
            {"id":1, "active":false, "name":"Text-only"}
          ]
        }
      },
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { 
    "header": 'content1',
    "agent":  'content2',
    "text":   'content3',
    "image":  'content4',
    "textonepage": 'content5',
    "texttwopage": 'content6'   
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent
    // me.headerScheme = [0];
    // console.log(me);
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 

     me.textEditorCollection = [{
      'id': 0,
      'width': 600,
      'text': me.listingData.Address+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 3,
      'text': "• <br>• <br>• <br>• <br>• <br>• <br>",
      'type': "bulleted-list",
      'fontSize': 14,
      'lineHeight': 18
    },{
      'id': 4,
      'text': (me.listingData.PropertyWebsiteURL == "" || me.listingData.PropertyWebsiteURL == undefined ) ? "www.goldengatesir.com" : me.listingData.PropertyWebsiteURL,
       'type': "single-row"
    }, {
      'id': 5,
      'width': 319,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 6,
      'width': 650,
      'text': me.listingData.Address+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
    me.template.textTwoPage(me);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    layout = parseInt(layout);
    var section = add,//(add == true) ? true : me.modal.find(".js-header:visible"),
        p = me.currentTemplateParams;
    var options = {
      text0: me.textEditorCollection[0],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },
  changeTextLayout : function(layout,  me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible"),
        p = me.currentTemplateParams;
    
    switch (parseInt(layout)) {
      case 0:
        me.textEditorCollection[6].width = 745;
        me.textEditorCollection[5].width = 319;
        var options = {
          "text3": me.textEditorCollection[6],
          "text4": me.textEditorCollection[5],
          "text1": me.textEditorCollection[1]
        }; 
        me.renderSection(section, "#textlayout1", options, "text");
      break;
      case 1:
        me.textEditorCollection[2].fontSize = 14;
        me.textEditorCollection[2].lineHeight = 18;
        me.textEditorCollection[6].width = 745;
        me.textEditorCollection[5].width = 319;
        var options = {
          "text3": me.textEditorCollection[6],
          "text4": me.textEditorCollection[5],
          "text1": me.textEditorCollection[2],
          "text2": me.textEditorCollection[3]
        };
        me.renderSection(section, "#textlayout2", options, "text");
      break;
      case 2:
        me.textEditorCollection[6].width = 745;
        me.textEditorCollection[5].width = 319;
        var options = {
          "text3": me.textEditorCollection[6],
          "text4": me.textEditorCollection[5],
          "text0": me.textEditorCollection[3]
        };
        me.renderSection(section, "#textlayout3", options, "text");
      break;
    }
  },
  changeImageLayout : function (layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible");

    me.storeImages();
    switch (layout) {
        case "0":
            //          H  , W   , h  , w 
            var size = [550, 1124, 230, 372]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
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
              IMAGE: { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: false
            };
            me.renderSection(section, "#imagelayout1", options, "image");
        break;
        case "3":
            var size = [784, 560, 390, 560]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0   0 2px 4px'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '2px 0 0   4px'}]
                      }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
        case "4":
            //          H  , W   , h  , w 
            var size = [784, 720, 258, 400]; 
            var images = me.renderImage(size);
            var options = {
              IMAGE: {  height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] },
              small: { images: [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0   0 0   4px'},
                                {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '5px 0 5px 4px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '0   0 0   4px'}]
                      }
            };
            me.renderSection(section, "#imagelayout2", options, "image");
        break;
        case "5":
            //          H  , W   , h  , w 
            var size = ['', '', 390, 560]; 
            var images = me.renderImage(size);
            var options = {
              left:  { images: [{height: size[2], width: size[3], url: images[0], urlO: me.cachedImages[0], padding: '0   2px 2px   0'},
                                {height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '2px 2px 0     0'}]
                     },
              right: { images: [{height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '0   0   2px   2px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '2px 0   0     2px'}]
                     }
            };
            me.renderSection(section, "#imagelayout3", options);
        break;
    }
  },
 changeAgentLayout : function (layout, me, add, action, selectedAgentData, id, showShowingAgentText) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout);

    var showingAgent = function(){
      showShowingAgentText ? 
          $.extend(agentData[id], {'ShowingAgent': true}) :
          $.extend(agentData[id], {'ShowingAgent': false});
    };

    if (action=="layout") me.selectedAgentLayout = layout; //move this inside changeAgentLayout after each template is update to v2
    if (action=="content") me.selectedAgentContent = layout;

    if (id != undefined){
      if (selectedAgentData != undefined) {
        $.extend(selectedAgentData, { 'AgentName': selectedAgentData.AgentNameFirst +' '+ selectedAgentData.AgentNameLast });
        agentData[id] = selectedAgentData;
      };
      showingAgent();
    };

    var showImage = (parseInt(me.selectedAgentContent) == 0) ? true : false;
    switch (parseInt(me.selectedAgentLayout)) {
        case 0:
          options = { 
            "agent": me.template.agentOptions(me, agentData[0], showImage, 130, 145, 0, 400) 
          };
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
        case 1:
          options = {
              left: { 
                "agent": me.template.agentOptions(me, agentData[0], showImage, 130, 145, 0, 537) 
              },
              right: { 
                "agent": me.template.agentOptions(me, agentData[1], showImage, 130, 145, 1, 537) 
              }
          }; 
          me.renderSection(section, "#agentlayout2", options, "agent");
        break;
        case 2:
          options = {
            sections: [{
              "agent": me.template.agentOptions(me, agentData[0], showImage, 130, 145, 0, 355)
            },{
              "agent": me.template.agentOptions(me, agentData[1], showImage, 130, 145, 1, 354)
            },{
              "agent": me.template.agentOptions(me, agentData[2], showImage, 130, 145, 2, 355)
            }]
          }; 
          me.renderSection(section, "#agentlayout3", options, "agent");
        break;
    }
    me.addAgentEditButtons();
  },
  agentOptions: function(me, agent, image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){

      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  },
  textOnePage : function(me){
    var p = me.currentTemplateParams;
    var options = {
      text3: {'id': 3, 'text': p.Listing.AddrDisplay, 'width': 745},
      text4: {'id': 4, 'text': p.Listing.Price, 'width': 319}
    };
    me.renderSection(true, null, options, "textonepage");
  },
  textTwoPage : function(me){
    var options = {
      text3: me.textEditorCollection[4]
    };
    me.renderSection(true, null, options, "texttwopage");
  }
}