//TOWN Residential - Small Postcard - 2 Pages
var template = {
  "version": 2.1,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "pdfsettings": {   //resolution 130dpi
    "page-width" : "5.63in",     //5.5in - (5.5+.13)*130 = 732px
    "page-height" : "4.38in",       //4.25in - (4.25+.13)*130 = 570px
    "page-count" : 2
  },
  "tempBan" : "withbanner",
  "tempVal" : "black",
  "tempValFont" : "Gotham-Bold",
  "tempValLogo" : "black",
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": false,
  "fonts": [{name: 'Gotham-Bold', file: 'Gotham-Bold.otf'},
            {name: 'Gotham-BoldItalic', file: 'Gotham-BoldItalic.otf'},
            {name: 'Gotham-Light', file: 'Gotham-Light.otf'},
            {name: 'Didot', file: 'Didot.ttf'},
            {name: 'Didot-Bold', file: 'Didot-Bold.ttf'}],
  "menu": {
    "cover":false,
    "header":{
      "active":true,
      "availableOnPage": 1,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"WITH BANNER"},
          {"id":1, "active":false, "name":"NO BANNER"}
        ]
      },
      "content":{
        "options":[
          {"id":0, "active":true , "name":"BLACK"},
          {"id":1, "active":false, "name":"WHITE"},
          {"id":2, "active":true, "name":"BLACK TEXT"},
          {"id":3, "active":false, "name":"WHITE TEXT"},
          {"id":4, "active":true, "name":"BLACK LOGO"},
          {"id":5, "active":false, "name":"WHITE LOGO"},
          {"id":6, "active":true, "name":"GOTHAM FONT"},
          {"id":7, "active":false, "name":"DIDOT FONT"}
        ]
      },
    },
    "text":{
      "active":false,
      "availableOnPage": 2,
      "layouts":[
        {"id":0, "active":true ,  "name":"WITH HEADLINE"},
        {"id":1, "active":false , "name":"WITHOUT HEADLINE"}
      ]
    },
    "image":false,
    "agent": false,
    "footer":false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header":         'content1',
    "text":           'content2',
    //"agent":          'content3',
    //"textUnderLogo":  'content5'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;
        //console.log('AD: '+AD+' A1: '+A1.AgentName+' A2 ' +A2.AgentName+'A3: '+me.newAgentData[3]);
    //general parameters
    me.currentTemplateParams = {
      'LogoURLWhite': me.new_companyLogo(AD, "white"),
      'LogoURLDark': me.new_companyLogo(AD, "black"),
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    };

    me.textEditorCollection = [{
      'id': 0,
      'width': 450,
      'text': 'JUST SOLD',
      'type': "single-row"
    }, {
      'id': 1,
      'width': 450,
      'text': me.listingData.Address,
      'type': "single-row"
    }, {
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    }, {
      'id': 3,
      'width': 450,
      'text': me.listingData.Price,
      'type': "single-row"
    }, {
      'id': 4,
      'text': me.listingData.AdvertiserName +' '+ me.listingData.Address +' '+ me.listingData.AddrCity +','+' '+ me.listingData.AddrStateAbbr +' '+ me.listingData.AddrZip +' '+ me.listingData.ContactPhone +'townresidential.com',
      'type': "multiple-row"
    }, {
      'id': 5,
      'text': 'JUST SOLD' +' - '+ me.listingData.Address,
      'type': "single-row"
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true, "layout");
    me.template.changeTextLayout("0", me, true);
    //me.template.changeAgentLayout("0", me, true, "layout"); 
  },
  //-------------sections--------------

  changeHeaderLayout : function(layout, me, add, action){
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
    
    switch (action){
      case "layout":
        switch (layout) {
          case "0":
		        me.template.tempBan = "withbanner";
            var options = {
              "logo": p.LogoURLWhite,
              "text0": me.textEditorCollection[0],
              "text1": me.textEditorCollection[1],
              "nobanner" : ""
            };
            me.template.modifier(me, 'header', 'content',  0,  true, true);
            me.template.modifier(me, 'header', 'content',  1,  true, false);
            me.template.modifier(me, 'header', 'content',  2,  false, false);
            me.template.modifier(me, 'header', 'content',  3,  false, false);
            me.template.modifier(me, 'header', 'content',  4,  false, false);
            me.template.modifier(me, 'header', 'content',  5,  false, false);
            me.template.modifier(me, 'header', 'content',  6,  false, false);
            me.template.modifier(me, 'header', 'content',  7,  false, false);

            me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case "1":
		        me.template.tempBan = "nobanner";
            var options = {
              "logo": p.LogoURLDark,
              "text0": me.textEditorCollection[0],
              "text1": me.textEditorCollection[1],
              "nobanner" : "yes"
            };
            me.template.modifier(me, 'header', 'content',  0, false, false);
            me.template.modifier(me, 'header', 'content',  1, false, false);
            me.template.modifier(me, 'header', 'content',  2,  true, true);
            me.template.modifier(me, 'header', 'content',  3,  true, false);
            me.template.modifier(me, 'header', 'content',  4,  true, false);
            me.template.modifier(me, 'header', 'content',  5,  true, false);
            me.template.modifier(me, 'header', 'content',  6,  true, false);
            me.template.modifier(me, 'header', 'content',  7,  true, false);

            me.renderSection(section, "#headerlayout1", options, "header");
          break;
        }
      break;
      case "content":
        switch (layout) {
          case "0":
            var options = {
              "logo": p.LogoURLWhite,
              "text0": me.textEditorCollection[0],
              "text1": me.textEditorCollection[1],
              "nobanner" : (me.template.tempBan == "nobanner") ? "yes" : "",
              "theme":"#000000",
              "textcolor":"#FFFFFF",
            };
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case "1":
            var options = {
              "logo": p.LogoURLDark,
              "text0": me.textEditorCollection[0],
              "text1": me.textEditorCollection[1],
              "nobanner" : (me.template.tempBan == "nobanner") ? "yes" : "",
              "theme":"#FFFFFF",
              "textcolor":"#000000",
            };
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case "2":
            me.template.tempVal = "black";
              var options = {
                "logo": (me.template.tempValLogo == "white") ? p.LogoURLWhite : p.LogoURLDark,
                "text0": me.textEditorCollection[0],
                "text1": me.textEditorCollection[1],
                "nobanner" : (me.template.tempBan == "nobanner") ? "yes" : "",
                "textcolor":"#000000",
                "textfont":  (me.template.tempValFont == "Gotham-Bold") ? "Gotham-Bold" : "Didot-Bold"
              };
              me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case "3":  
            me.template.tempVal = "white";
              var options = {
                "logo": (me.template.tempValLogo == "white") ? p.LogoURLWhite : p.LogoURLDark,
                "text0": me.textEditorCollection[0],
                "text1": me.textEditorCollection[1],
                "nobanner" : (me.template.tempBan == "nobanner") ? "yes" : "",
                "textcolor":"#FFFFFF",
                "textfont":  (me.template.tempValFont == "Gotham-Bold") ? "Gotham-Bold" : "Didot-Bold"
              };
              me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case "4":
            me.template.tempValLogo = "black";
              var options = {
                "logo": p.LogoURLDark,
                "text0": me.textEditorCollection[0],
                "text1": me.textEditorCollection[1],
                "nobanner" : (me.template.tempBan == "nobanner") ? "yes" : "",
                "textcolor":(me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
                "textfont": (me.template.tempValFont == "Gotham-Bold") ? "Gotham-Bold" : "Didot-Bold"
              };
              me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case "5":
            me.template.tempValLogo = "white";
              var options = {
                "logo": p.LogoURLWhite,
                "text0": me.textEditorCollection[0],
                "text1": me.textEditorCollection[1],
                "nobanner" : (me.template.tempBan == "nobanner") ? "yes" : "",
                "textcolor":(me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
                "textfont": (me.template.tempValFont == "Gotham-Bold") ? "Gotham-Bold" : "Didot-Bold"
              };
              me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case "6":
            me.template.tempValFont = "Gotham-Bold";
              var options = {
                "logo": (me.template.tempValLogo == "white") ? p.LogoURLWhite : p.LogoURLDark,
                "text0": me.textEditorCollection[0],
                "text1": me.textEditorCollection[1],
                "nobanner" : (me.template.tempBan == "nobanner") ? "yes" : "",
                "textcolor":(me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
                "textfont": "Gotham-Bold"
              };
              me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case "7":
            me.template.tempValFont = "Didot-Bold";
              var options = {
                "logo": (me.template.tempValLogo == "white") ? p.LogoURLWhite : p.LogoURLDark,
                "text0": me.textEditorCollection[0],
                "text1": me.textEditorCollection[1],
                "nobanner" : (me.template.tempBan == "nobanner") ? "yes" : "",
                "textcolor":(me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
                "textfont": "Didot-Bold"
              };
              me.renderSection(section, "#headerlayout1", options, "header");
          break;
        }
      break;
    }
  },
  modifier :function(me, element, action, layout, availableState, activeState){
    me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"][element="'+element+'"]').attr({'available': availableState, 'active' :activeState} );
  },

  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;
        p = me.currentTemplateParams;
        A1 = p.Agent1, A2 = p.Agent2;
    switch (layout) {
      case "0":
        var options = {
          "headline":"yes",
          "logo": p.LogoURLDark,
          "text0": me.textEditorCollection[0],
          "text1": me.textEditorCollection[1],
          "text2": me.textEditorCollection[2],
          "text3": me.textEditorCollection[3],
          "text4": me.textEditorCollection[4],
          "text5": me.textEditorCollection[5],
          "agent": me.template.agentOptions(me, A1, A2, p.LogoURLDark)
        };
        me.renderSection(section, "#textlayout1", options, "text");
      break;
      case "1":
        var options = {
          "headline":"",
          "logo": p.LogoURLDark,
          "text0": me.textEditorCollection[0],
          "text1": me.textEditorCollection[1],
          "text2": me.textEditorCollection[2],
          "text3": me.textEditorCollection[3],
          "text4": me.textEditorCollection[4],
          "agent": me.template.agentOptions(me, A1, A2, p.LogoURLDark)
        };
        me.renderSection(section, "#textlayout1", options, "text");
      break;
    }
  },
  
  agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
     var imageWidth = 100,
        imageHeight = 110;
       

    modifier = function(agent){
       var agentName1Abbr = "", agentNameAbbr = [];
        (/\s/.test($.trim(agent.AgentName))) ? agentNameAbbr = $.trim(agent.AgentName).split(' ') : agentNameAbbr.push($.trim(agent.AgentName));
       for (var i = 0; i < agentNameAbbr.length ; i++) {
         agentName1Abbr += agentNameAbbr[i].charAt(0);
       }

      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'agentNameAbbr': agentName1Abbr.toLowerCase(),
        'advertiserName' : me.listingData.AdvertiserName,
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""),
        'officephone': agent.AgentPhoneOffice.replace(/\+1/g,""),
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'designation': agent.AgentDesignation,
        'address': agent.AgentAddressHTML.replace(' <br/>',', '),
        'url': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(50, 55, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2)
    }
  }

}