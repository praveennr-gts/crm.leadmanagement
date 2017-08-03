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
    "page-height" : "5.63in",    //733px
    "page-width" : "8.63in",      //1124px
    "page-count" : 2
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
      "text":{
      "active":true,
      "availableOnPage": 2,
      "layouts":[
        {"id":0, "active":true ,  "name":"WITH HEADLINE"},
        {"id":1, "active":false , "name":"WITHOUT HEADLINE"}
      ]
    },
      "agent": {
        "active":true,
        "availableOnPage": 2,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"1 AGENT"},
            {"id":1, "active":false, "name":"2 AGENTS"}
		]
        },
		 "content":{
          "options":[
            {"id":0, "active":true , "name":"HEADSHOT"},
            {"id":1, "active":false, "name":"TEXT-ONLY"}
          ]
        }
    }
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header" :   'content1',
    "agent" :   'content2',
	"text":     'content3',
	"pagetwoimageone" : 'content4',
	"pagetwotextone" : 'content5'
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
      'text':me.listingData.AddrDisplay,
      'type': "single-row"
    },{
      'id': 1,
      'text':(me.listingData.Bedroom!=undefined) ? 
				(me.listingData.BathsCombined!=undefined) ? 
					me.listingData.Bedroom+' Bed/'+me.listingData.BathsCombined+' Bath':  
					me.listingData.Bedroom+' Bed' :
				   (me.listingData.BathsCombined!=undefined) ? me.listingData.BathsCombined+' Bath' :'',
      'type': "single-row"
    }, {
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 3,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 4,
      'text':(me.listingData.RealEstateTaxAnnual!=undefined && me.listingData.RealEstateTaxAnnual != '') ? me.listingData.RealEstateTaxAnnual+'/Year':'',
      'type': "single-row"
    },{
      'id': 5,
      'text': (me.listingData.SqFeetInteriorDisplay!=undefined && me.listingData.SqFeetInteriorDisplay != '') ? me.listingData.SqFeetInteriorDisplay+' (approx)':'',
      'type': "single-row"
    },{
      'id': 6,
      'text': 'JUST LISTED',
      'type': "single-row"
    },{
      'id': 7,
      'text': 'JUST SOLD - '+me.listingData.AddrDisplay,
      'type': "single-row"
    },
	{
      'id': 8,
	  'text':(me.listingData.MonthlyCCMaintainence!=undefined && me.listingData.MonthlyCCMaintainence != '') ? me.listingData.MonthlyCCMaintainence+'/Month':'',
      'type': "single-row"
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true, "layout");
    me.template.changeAgentLayout("0", me, true,"layout");
	me.template.changeTextLayout("0", me, true);
	me.template.PageTwoImageOne(me);
	me.template.PageTwoTextOne(me);
  },
  //-------------sections--------------
    PageTwoImageOne : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "logo": me.currentTemplateParams.LogoURLdark
    };
    me.renderSection(true, null, options, "pagetwoimageone");
},

 PageTwoTextOne : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "property-description": me.textEditorCollection[2]
    };
    me.renderSection(true, null, options, "pagetwotextone");
},

  changeHeaderLayout : function(layout, me, add, action){
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
    
		switch (action){
		case "layout":
          switch (layout) {
                case "0":
                var options = {
                    "logo": me.currentTemplateParams.LogoURLlight,
                    "address": me.textEditorCollection[0],
                    "titletext" : me.textEditorCollection[6],
					"imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
					"imageurl1" : "",
					"imageurl2" : "",
					"nobanner" : ""
				};  
				me.template.modifier(me, 'header', 'content',  0,  true , true);
				me.template.modifier(me, 'header', 'content',  1,  true , false);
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
			   
                case "1":  
                var options = {
                   "logo": me.currentTemplateParams.LogoURLdark,
                    "address": me.textEditorCollection[0],
                    "titletext" : me.textEditorCollection[7],
                    "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
                    "imageurl1" : "",
                    "imageurl2" : "",
					"nobanner" : "yes"
				};
				
				 me.template.modifier(me, 'header', 'content',  0,  false , false);
				 me.template.modifier(me, 'header', 'content',  1,  false , false);
				 me.template.modifier(me, 'header', 'content',  2,  true , true);
				 me.template.modifier(me, 'header', 'content',  3,  true , false);
				 me.template.modifier(me, 'header', 'content',  4,  true , true);
				 me.template.modifier(me, 'header', 'content',  5,  true , false);
				 me.template.modifier(me, 'header', 'content',  6,  true , true);
				 me.template.modifier(me, 'header', 'content',  7,  true , false);
				 me.template.modifier(me, 'header', 'content',  8,  false , false);
				 me.template.modifier(me, 'header', 'content',  9,  false , false);
                
                 me.renderSection(section, "#headerlayout1", options, "header");        
              break;
              case "2":  
                var options = {
                   "logo": me.currentTemplateParams.LogoURLdark,
                    "address": me.textEditorCollection[0],
                    "titletext" : "",
					"imageurl" : "",
					"imageurl1" : "",
					"imageurl2" : "",
					"nobanner" : ""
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
                    "titletext" : me.textEditorCollection[6],
					"imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(675, 607, me.listingData.Photos[0].Value, true):"No Image",
					"imageurl1" : (me.listingData.Photos[1] !=undefined && me.listingData.Photos[1] != '') ? me.generateImage(441, 362, me.listingData.Photos[1].Value, true):"No Image",
					"imageurl2" : (me.listingData.Photos[2] !=undefined && me.listingData.Photos[2] != '') ? me.generateImage(441, 363, me.listingData.Photos[2].Value, true):"No Image",
					"nobanner" : ""
                };
				
				 me.template.modifier(me, 'header', 'content',  0,  false , false);
				 me.template.modifier(me, 'header', 'content',  1,  false , false);
				 me.template.modifier(me, 'header', 'content',  2,  false , false);
				 me.template.modifier(me, 'header', 'content',  3,  false , false);
				 me.template.modifier(me, 'header', 'content',  4,  false , false);
				 me.template.modifier(me, 'header', 'content',  5,  false , false);
				 me.template.modifier(me, 'header', 'content',  6,  false , false);
				 me.template.modifier(me, 'header', 'content',  7,  false , false);
				 me.template.modifier(me, 'header', 'content',  8,  true , true);
				 me.template.modifier(me, 'header', 'content',  9,  true , false);
				 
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
                    "title": me.textEditorCollection[4],
                    "price": me.textEditorCollection[5],
                    "titletext" : me.textEditorCollection[6],
					"imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
					"imageurl1" : "",
					"imageurl2" : "",
					"nobanner" : "",
					"theme":"#000000",
					"textcolor":"#FFFFFF"
				};
                me.renderSection(section, "#headerlayout1", options, "header");
                break;
              case "1":  
              var options = {
                   "logo": me.currentTemplateParams.LogoURLdark,
                    "address": me.textEditorCollection[0],
                    "title": me.textEditorCollection[4],
                    "price": me.textEditorCollection[5],
                    "titletext" : me.textEditorCollection[6],
                    "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
                    "imageurl1" : "",
                    "imageurl2" : "",
					"nobanner" : "",
				    "theme":"#FFFFFF",
					"textcolor":"#000000"
          };
                me.renderSection(section, "#headerlayout1", options, "header");        
              break;
			   case "2":  
			   me.template.tempVal = "black";
              var options = {
                    "logo":(me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
                    "address": me.textEditorCollection[0],
                    "title": me.textEditorCollection[4],
                    "price": me.textEditorCollection[5],
                    "titletext" : me.textEditorCollection[7],
                    "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
                    "imageurl1" : "",
                    "imageurl2" : "",
					"nobanner" : "yes",
				    "textcolor":"#000000",
					"textfont":(me.template.tempValFont == "GothamBold") ? "GothamBold" : "DidotBold"
          };
                me.renderSection(section, "#headerlayout1", options, "header");        
              break;
			   case "3":
				me.template.tempVal = "white";
              var options = {
                    "logo":(me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
                    "address": me.textEditorCollection[0],
                    "title": me.textEditorCollection[4],
                    "price": me.textEditorCollection[5],
                    "titletext" : me.textEditorCollection[7],
                    "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
                    "imageurl1" : "",
                    "imageurl2" : "",
					"nobanner" : "yes",
				    "textcolor":"#FFFFFF",
					"textfont":(me.template.tempValFont == "GothamBold") ? "GothamBold" : "DidotBold"
          };
                me.renderSection(section, "#headerlayout1", options, "header");        
              break;
			   case "4":
			   me.template.tempValFont = "GothamBold";
			   
              var options = {
                    "logo":(me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
                    "address": me.textEditorCollection[0],
                    "title": me.textEditorCollection[4],
                    "price": me.textEditorCollection[5],
                    "titletext" : me.textEditorCollection[7],
                    "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
                    "imageurl1" : "",
                    "imageurl2" : "",
					"nobanner" : "yes",
					"textcolor":(me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
				    "textfont":"GothamBold"
          };
                me.renderSection(section, "#headerlayout1", options, "header");        
              break;
			   case "5": 
               me.template.tempValFont = "DidotBold";			   
              var options = {
				    "logo":(me.template.tempValLogo == "white") ? me.currentTemplateParams.LogoURLlight : me.currentTemplateParams.LogoURLdark,
                    "address": me.textEditorCollection[0],
                    "title": me.textEditorCollection[4],
                    "price": me.textEditorCollection[5],
                    "titletext" : me.textEditorCollection[7],
                    "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
                    "imageurl1" : "",
                    "imageurl2" : "",
					"nobanner" : "yes",
					"textcolor":(me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
				    "textfont":"DidotBold"
          };
                me.renderSection(section, "#headerlayout1", options, "header");        
              break;
			   case "6": 
				me.template.tempValLogo = "black";
              var options = {
                    "logo": me.currentTemplateParams.LogoURLdark,
                    "address": me.textEditorCollection[0],
                    "title": me.textEditorCollection[4],
                    "price": me.textEditorCollection[5],
                    "titletext" : me.textEditorCollection[7],
                    "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
                    "imageurl1" : "",
                    "imageurl2" : "",
					"nobanner" : "yes",
					"textcolor":(me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
					"textfont":(me.template.tempValFont == "GothamBold") ? "GothamBold" : "DidotBold"
				};
                me.renderSection(section, "#headerlayout1", options, "header");        
              break;
			   case "7": 
					me.template.tempValLogo = "white";
              var options = {
                    "logo": me.currentTemplateParams.LogoURLlight,
                    "address": me.textEditorCollection[0],
                    "title": me.textEditorCollection[4],
                    "price": me.textEditorCollection[5],
                    "titletext" : me.textEditorCollection[7],
                    "imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(1124, 733, me.listingData.Photos[0].Value, true):"No Image",
                    "imageurl1" : "",
                    "imageurl2" : "",
					"nobanner" : "yes",
					"textcolor":(me.template.tempVal == "white") ? "#FFFFFF" : "#000000",
					"textfont":(me.template.tempValFont == "GothamBold") ? "GothamBold" : "DidotBold"
          };
                me.renderSection(section, "#headerlayout1", options, "header");        
              break;
			  case "8": 
					var options = {
                    "logo": me.currentTemplateParams.LogoURLlight,
                    "address": me.textEditorCollection[0],
                    "titletext" : me.textEditorCollection[6],
					"imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(675, 607, me.listingData.Photos[0].Value, true):"No Image",
					"imageurl1" : (me.listingData.Photos[1] !=undefined && me.listingData.Photos[1] != '') ? me.generateImage(441, 362, me.listingData.Photos[1].Value, true):"No Image",
					"imageurl2" : (me.listingData.Photos[2] !=undefined && me.listingData.Photos[2] != '') ? me.generateImage(441, 363, me.listingData.Photos[2].Value, true):"No Image",
					"nobanner" : "",
			        "textcolor":"#FFFFFF",
					"themecolor":"#000000"
				};
                me.renderSection(section, "#headerlayout1", options, "header");        
              break;
			  case "9": 
					me.template.tempValLogo = "white";
              var options = {
                    "logo": me.currentTemplateParams.LogoURLdark,
                    "address": me.textEditorCollection[0],
                    "titletext" : me.textEditorCollection[6],
					"imageurl" : (me.listingData.Photos[0] !=undefined && me.listingData.Photos[0] != '') ? me.generateImage(675, 607, me.listingData.Photos[0].Value, true):"No Image",
					"imageurl1" : (me.listingData.Photos[1] !=undefined && me.listingData.Photos[1] != '') ? me.generateImage(441, 362, me.listingData.Photos[1].Value, true):"No Image",
					"imageurl2" : (me.listingData.Photos[2] !=undefined && me.listingData.Photos[2] != '') ? me.generateImage(441, 363, me.listingData.Photos[2].Value, true):"No Image",
					"nobanner" : "",
			        "textcolor":"#000000",
					"themecolor":"#FFFFFF"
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

changeAgentLayout : function (layout, me, add, action, selectedAgentData, id, showShowingAgentText) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"),
        options, agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout), showTitle;

    var showingAgent = function(){
      showShowingAgentText ? 
          $.extend(agentData[id], {'ShowingAgent': true}) :
          $.extend(agentData[id], {'ShowingAgent': false});
    };

    if (action == "layout") me.selectedAgentLayout = layout;
    if (action == "content") me.selectedAgentContent = layout;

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
          "agent": me.template.agentOptions(me, agentData[0], showImage, 80, 102, 0, "50%"),
		  "logo": me.currentTemplateParams.LogoURLdark,
		  "text1": me.textEditorCollection[0],
		  "text2": me.textEditorCollection[1],
		  "text3": me.textEditorCollection[2],
		  "text4": me.textEditorCollection[3],
		  "text5": me.textEditorCollection[4],
		  "text6": me.textEditorCollection[5],
		  "text7": me.textEditorCollection[8]
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
        break;
      case 1:
        options = {
		  "agent1": me.template.agentOptions(me, agentData[0], showImage, 80, 102, 0, "50%"),
          "agent2": me.template.agentOptions(me, agentData[1], showImage, 80, 102, 1, "50%"),
		  "logo": me.currentTemplateParams.LogoURLdark,
		  "text1": me.textEditorCollection[0],
		  "text3": me.textEditorCollection[2]
        }; 
          me.renderSection(section, "#agentlayout1", options, "agent");
        break;
    }
    me.addAgentEditButtons();
  },
agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""),
        'officephone': agent.AgentPhoneOffice.replace(/\+1/g,""),		
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth
      }
    };
    return modifier(agent);
  },
  
changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    
		switch (layout){
			case "0":
            var options = {
				   "headline":"yes",
                   "headtext": me.textEditorCollection[7]
				}
				
				me.renderSection(section, "#textlayout1", options, "text");
				break;
			case "1":
            var options = {
				   "headline":"",
                   "headtext": me.textEditorCollection[7]
                 }; 
			 
				me.renderSection(section, "#textlayout1", options, "text");
				break;
			
		  }
  }
  
}