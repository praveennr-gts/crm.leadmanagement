var template = {
  "version": 2.1,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "pdfsettings": { //resolution 130.2
    "page-height" : "8.63in",    //1124px
    "page-width" : "5.63in",      //733px
    "page-count" : 1
  },
  "tempVal" : "black",
  "tempValFont" : "GothamBold",
  "tempValLogo" : "black",
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": false,
  "fonts": [{name: 'GothamBold', file: 'Gotham-Bold.otf'},
			{name: 'GothamBoldItalic', file: 'Gotham-BoldItalic.otf'},
			{name: 'GothamLight', file: 'Gotham-Light.otf'},
			{name: 'Didot', file: 'Didot.ttf'},
			{name: 'DidotBold', file: 'Didot-Bold.ttf'}
		],
  "menu": {
      "cover":false,
      "header":{
        "active":true,
        "availableOnPage": 1,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"WITH BANNER"},
            {"id":1, "active":false, "name":"NO BANNER"},
            {"id":2, "active":false, "name":"UPLOAD YOUR OWN"},
			{"id":3, "active":false, "name":"COLLAGE"}
            ]
		     },
        "content":{
          "options":[
             {"id":0, "active":true , "name":"BLACK"},
             {"id":1, "active":false, "name":"WHITE"},
			 {"id":2, "active":true, "name":"BLACK TEXT"},
			 {"id":3, "active":false, "name":"WHITE TEXT"},
			 {"id":4, "active":true, "name":"GOTHAM FONT"},
			 {"id":5, "active":false, "name":"DIDOT FONT"},
			 {"id":6, "active":true, "name":"BLACK LOGO"},
			 {"id":7, "active":false, "name":"WHITE LOGO"},
			 {"id":8, "active":true, "name":"BLACK Background"},
			 {"id":9, "active":false, "name":"WHITE Background"}
			]
        },
		
      },
      "text":false,
      "agent":false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header" :   'content1'
  },
  //-------------render--------------
  render : function (me) {
   var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
       
       
    //general parameters
    me.currentTemplateParams = {
      'LogoURLlight': me.new_companyLogo(AD, "white"), 
      'LogoURLdark': me.new_companyLogo(AD, "black"), 
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.AddrDisplay,
      'type': "single-row"
    },
	{
      'id': 1,
      'text': 'JUST LISTED',
      'type': "single-row"
    },{
      'id': 2,
      'text': 'JUST SOLD - '+me.listingData.AddrDisplay,
      'type': "single-row"
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true, "layout");
  },
  //-------------sections--------------
  changeHeaderLayout: function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-header:visible");

    switch (action) {
      case "layout":
        switch (layout) {
          case "0":
            var options = {
              "logo": me.currentTemplateParams.LogoURLlight,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[1],
			  "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": ""
            };
            me.template.modifier(me, 'header', 'content', 0, true, true);
            me.template.modifier(me, 'header', 'content', 1, true, false);
            me.template.modifier(me, 'header', 'content', 2, false, false);
            me.template.modifier(me, 'header', 'content', 3, false, false);
            me.template.modifier(me, 'header', 'content', 4, false, false);
            me.template.modifier(me, 'header', 'content', 5, false, false);
            me.template.modifier(me, 'header', 'content', 6, false, false);
            me.template.modifier(me, 'header', 'content', 7, false, false);
            me.template.modifier(me, 'header', 'content', 8, false, false);
            me.template.modifier(me, 'header', 'content', 9, false, false);


            me.renderSection(section, "#headerlayout1", options, "header");
            break;

          case "1":
            var options = {
              "logo": me.currentTemplateParams.LogoURLdark,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[2],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": "yes"
            };

            me.template.modifier(me, 'header', 'content', 0, false, false);
            me.template.modifier(me, 'header', 'content', 1, false, false);
            me.template.modifier(me, 'header', 'content', 2, true, true);
            me.template.modifier(me, 'header', 'content', 3, true, false);
            me.template.modifier(me, 'header', 'content', 4, true, true);
            me.template.modifier(me, 'header', 'content', 5, true, false);
            me.template.modifier(me, 'header', 'content', 6, true, true);
            me.template.modifier(me, 'header', 'content', 7, true, false);
            me.template.modifier(me, 'header', 'content', 8, false, false);
            me.template.modifier(me, 'header', 'content', 9, false, false);

            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "2":
            var options = {
              "logo": me.currentTemplateParams.LogoURLdark,
              "address": me.textEditorCollection[0],
              "text": "",
              "imageurl": "",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": ""
            };
				 me.template.modifier(me, 'header', 'content',  0,  false , false);
				 me.template.modifier(me, 'header', 'content',  1,  false , false);
				 me.template.modifier(me, 'header', 'content',  2,  false , false);
				 me.template.modifier(me, 'header', 'content',  3,  false , false);
				 me.template.modifier(me, 'header', 'content',  4,  false , false);
				 me.template.modifier(me, 'header', 'content',  5,  false , false);
				 me.template.modifier(me, 'header', 'content',  6,  false , false);
				 me.template.modifier(me, 'header', 'content',  7,  false , false);
				 me.template.modifier(me, 'header', 'content',  8,  false , false);
				 me.template.modifier(me, 'header', 'content',  9,  false , false);
				 
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "3":
            var options = {
              "logo": me.currentTemplateParams.LogoURLlight,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[1],
			  "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 466, me.listingData.Photos[0].Value, true):"No Image",
			  "imageurl1" : (me.listingData.Photos[1] !=undefined && me.listingData.Photos[1] != '') ? me.generateImage(534, 310, me.listingData.Photos[1].Value, true):"No Image",
			  "imageurl2" : (me.listingData.Photos[2] !=undefined && me.listingData.Photos[2] != '') ? me.generateImage(534, 332, me.listingData.Photos[2].Value, true):"No Image",
              "nobanner": ""
            };
           
            me.template.modifier(me, 'header', 'content', 0, false, false);
            me.template.modifier(me, 'header', 'content', 1, false, false);
            me.template.modifier(me, 'header', 'content', 2, false, false);
            me.template.modifier(me, 'header', 'content', 3, false, false);
            me.template.modifier(me, 'header', 'content', 4, false, false);
            me.template.modifier(me, 'header', 'content', 5, false, false);
            me.template.modifier(me, 'header', 'content', 6, false, false);
            me.template.modifier(me, 'header', 'content', 7, false, false);
            me.template.modifier(me, 'header', 'content', 8, true, true);
            me.template.modifier(me, 'header', 'content', 9, true, false);

            me.renderSection(section, "#headerlayout1", options, "header");
            break;
        }
        break;
      case "content":
        switch (layout) {
          case "0":
            var options = {
              "logo": me.currentTemplateParams.LogoURLlight,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[1],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": "",
              "theme": "#000000",
              "textcolor": "#FFFFFF"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "1":
            var options = {
              "logo": me.currentTemplateParams.LogoURLdark,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[1],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": "",
              "theme": "#FFFFFF",
              "textcolor": "#000000"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "2":
            me.template.tempVal = "black";
            var options = {
              "logo": (me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[2],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": "yes",
              "textcolor": "#000000",
              "textfont": (me.template.tempValFont == "GothamBold") ? "GothamBold" : "DidotBold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "3":
            me.template.tempVal = "white";
            var options = {
              "logo": (me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[2],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": "yes",
              "textcolor": "#FFFFFF",
              "textfont": (me.template.tempValFont == "GothamBold") ? "GothamBold" : "DidotBold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "4":
            me.template.tempValFont = "GothamBold";

            var options = {
              "logo": (me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[2],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": "yes",
              "textcolor": (me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
              "textfont": "GothamBold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "5":
            me.template.tempValFont = "DidotBold";
            var options = {
              "logo": (me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[2],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": "yes",
              "textcolor": (me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
              "textfont": "DidotBold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "6":
            me.template.tempValLogo = "black";
            var options = {
              "logo": me.currentTemplateParams.LogoURLdark,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[2],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": "yes",
              "textcolor": (me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
              "textfont": (me.template.tempValFont == "GothamBold") ? "GothamBold" : "DidotBold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "7":
            me.template.tempValLogo = "white";
            var options = {
              "logo": me.currentTemplateParams.LogoURLlight,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[2],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 1124, me.listingData.Photos[0].Value, true):"No Image",
              "imageurl1": "",
              "imageurl2": "",
              "nobanner": "yes",
              "textcolor": (me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
              "textfont": (me.template.tempValFont == "GothamBold") ? "GothamBold" : "DidotBold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "8":
            var options = {
              "logo": me.currentTemplateParams.LogoURLlight,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[1],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 466, me.listingData.Photos[0].Value, true):"No Image",
			  "imageurl1" : (me.listingData.Photos[1] !=undefined && me.listingData.Photos[1] != '') ? me.generateImage(534, 310, me.listingData.Photos[1].Value, true):"No Image",
			  "imageurl2" : (me.listingData.Photos[2] !=undefined && me.listingData.Photos[2] != '') ? me.generateImage(534, 332, me.listingData.Photos[2].Value, true):"No Image",
              "nobanner": "",
              "textcolor": "#FFFFFF",
              "themecolor": "#000000"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            break;
          case "9":
            me.template.tempValLogo = "white";
            var options = {
              "logo": me.currentTemplateParams.LogoURLdark,
              "address": me.textEditorCollection[0],
              "titletext": me.textEditorCollection[1],
              "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(733, 466, me.listingData.Photos[0].Value, true):"No Image",
			  "imageurl1" : (me.listingData.Photos[1] !=undefined && me.listingData.Photos[1] != '') ? me.generateImage(534, 310, me.listingData.Photos[1].Value, true):"No Image",
			  "imageurl2" : (me.listingData.Photos[2] !=undefined && me.listingData.Photos[2] != '') ? me.generateImage(534, 332, me.listingData.Photos[2].Value, true):"No Image",
              "nobanner": "",
              "textcolor": "#000000",
              "themecolor": "#FFFFFF"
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
}