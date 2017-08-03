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
  "page-height" : "11.13in",     //height per page 1335px - 4 pages 
  "page-width" : "17.13in",
  "page-count" : 2
  },
  "tempValFont" : "DidotBold",
  "tempValFont" : "Gotham-Bold",
  "tempVal" : "black",
  "custompreview": true,          //this document needs to preview 2 pages per line and the pdf file should have 2 pages per line
  "pageperview": 2,
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'Gotham-Bold', file: 'Gotham-Bold.otf'},
            {name: 'Gotham-BoldItalic', file: 'Gotham-BoldItalic.otf'},
            {name: 'Gotham-Light', file: 'Gotham-Light.otf'},
            {name: 'Didot', file: 'Didot.ttf'},
            {name: 'DidotBold', file: 'Didot-Bold.ttf'}],
  "supportForAgentCustomization": true,
  "menu": {
     "header":{
        "active":true,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"BLACK"},
            {"id":1, "active":false, "name":"WHITE"}
            ]
         },
          "content":{
          "options":[
       {"id":0, "active":true, "name":"DIDOT FONT"},
       {"id":1, "active":false, "name":"GOTHAM FONT"}
       ]
    }
       },
      "image": false,
      "text": false,
      "agent": {
        "active":false,
        "availableOnPage": 1,
        "layout":{
          "options":[
            {"id":0, "active":true, "name":"1 agent"},
            {"id":1, "active":false, "name":"2 agents"}
          ]
        },
        "content":{
          "options":[
            {"id":0, "active":true, "name":"Headshot"},
            {"id":1, "active":false, "name":"Text-only"}
          ]
        }
      },
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "imagetextpageone": 'content1',
    "header": 'content2',
    "imagetextpagethree": 'content3',
    "imagetextpagefour": 'content4',
    "agent": 'content5'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
  me.currentTemplateParams = {
      'LogoURLlight': me.new_companyLogo(AD, "white"), 
      'LogoURLdark': me.new_companyLogo(AD, "black"), 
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
      'text': 'Offered at ' + me.listingData.Price,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 3,
      'text': me.listingData.Neighborhood,
      'type': "single-row"
    },
    {
      'id': 4,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 5,
      'text': "BOWERY GEM",
      'type': "single-row"
    },{
      'id': 6,
      'text': "DETAILS",
      'type': "single-row"
    }
    ];

    //load each section
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.pageOneImageTextLayout(me);
    me.template.changeHeaderLayout("0", me, true, "layout");
    me.template.pageThreeImageTextLayout(me);
    me.template.pageFourImageTextLayout(me);
  },

  //-------------sections--------------
  pageOneImageTextLayout : function(me){
    var p = me.currentTemplateParams;
    var options = {
                    "IMAGE": {
                    "height": 820,
                    "width": 940
                  },
      "text0": me.textEditorCollection[0]
    };
    me.renderSection(true, null, options, "imagetextpageone");
  },
  changeAgentLayout : function (layout, me, add, action) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout);

    if (action == "layout") me.selectedAgentLayout = layout;
    if (action == "content") me.selectedAgentContent = layout;
    
    var showImage = (me.selectedAgentContent == 0) ? true : false;
    console.log(agentData[0])
    switch (parseInt(me.selectedAgentLayout)) {
      case 0:
        options = { 
          left: { 
              "agent": me.template.agentOptions(me, agentData[0], showImage, 120, 145, 0, "50%") 
            },
            "logo": me.currentTemplateParams.LogoURLdark,
          right: false
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
      break;
      case 1:
        options = {
            left: { 
              "agent": me.template.agentOptions(me, agentData[0], showImage, 120, 145, 0, "40%") 
            },
            right: { 
              "agent": me.template.agentOptions(me, agentData[1], showImage, 120, 145, 1, "40%") 
            }
        };
        me.renderSection(section, "#agentlayout2", options, "agent");
      break;
    }
  },
 changeHeaderLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
    switch (action) {
      case "layout":
        switch (layout) {
          case "0":
            var options = {
              "IMAGE": {
                "height": 1335,
                "width": 1027
              },
              'text0': me.textEditorCollection[0],
              'text3': me.textEditorCollection[3],
              "color" : "#333333;",
              "textfont":(me.template.tempValFont == "DidotBold") ? "Gotham-Bold" : "DidotBold",
              "logo": me.currentTemplateParams.LogoURLdark
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
              case "1":
                var options = {
                  "IMAGE": {
                    "height": 1335,
                    "width": 1026
                  },
                  'text0': me.textEditorCollection[0],
                  'text3': me.textEditorCollection[3],
                  "textfont":(me.template.tempValFont == "Gotham-Bold") ? "Gotham-Bold" : "DidotBold",
                  "textcolor" : "#FFFFFF;",
                  "logo": me.currentTemplateParams.LogoURLlight
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          }
          break;
                case "content":
                  switch (layout) {
                    case "0":
                       me.template.tempValFont = "DidotBold";
                      var options = {
                        "IMAGE": {
                        "height": 1335,
                        "width": 1026
                      },
                        "logo": (me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
                        'text0': me.textEditorCollection[0],
                        'text3': me.textEditorCollection[3],
                         "textcolor": (me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
                        "textfont": "DidotBold"
                      };
                      me.renderSection(section, "#headerlayout1", options, "header");
                      break;
                    case "1":
                      me.template.tempValFont = "Gotham-Bold";
                      var options = {
                        "IMAGE": {
                        "height": 1335,
                        "width": 1026
                      },
                        "logo": (me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
                        'text0': me.textEditorCollection[0],
                        'text3': me.textEditorCollection[3],
                        "textcolor": (me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
                        "textfont": "Gotham-Bold"
                      };
                  me.renderSection(section, "#headerlayout1", options, "header");
              }
        }
  },
  pageThreeImageTextLayout : function (me){
    var l = me.currentTemplateParams.Listing;
    // console.log(l.SqFeetInteriorDisplay.replace(/\B(?=(\d{3})+(?!\d))/g, ","))
    var options = {
        'text5': me.textEditorCollection[5],
        'text6': {
            'id': 6,
            'price': l.Price,
            'amenities': l.Inclusions.replace(/\,/g,"\xa0\xa0\xa0\xa0\xa0\xa0\xa0\xa0 "),
            'tax': (l.RealEstateTaxMonthly != '') ? l.RealEstateTaxMonthly : '-',
            'bedroom': l.Bedroom,
            'baths': l.BathsCombined,
            'rooms': parseInt(l.Bedroom) + parseInt(l.BathsFull),
            'bedroomText': ((l.Bedroom) > 1) ? 'Bedrooms' : 'Bedroom',
            'roomText': ((parseInt(l.Bedroom) + parseInt(l.BathsFull)) > 1) ? 'ROOMS' : 'ROOM',
            'bathText': ((l.BathsFull) > 1) ? 'Bathrooms' : 'Bathroom'
        }
    };
    me.renderSection(true, null, options, "imagetextpagethree");
  },
  pageFourImageTextLayout : function(me){
    var p = me.currentTemplateParams;

    var options = {
      "text2": me.textEditorCollection[2],
      "text1": me.textEditorCollection[1],
      "text5": me.textEditorCollection[5]
    };
    me.renderSection(true, null, options, "imagetextpagefour");
  },
  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'advertiserName' : me.listingData.AdvertiserName,
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""), 
        'office': agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'designation': agent.AgentDesignation,
        'address': agent.AgentAddressHTML.replace(' <br/>',', '), 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : agent.AgentPhoto,
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth,
        "logo": me.currentTemplateParams.LogoURLdark
      }
    };
    return modifier(agent);
  }
}