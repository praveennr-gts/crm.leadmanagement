var template = {
  "version": 2,                   //version 2.0
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                     //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },                              //agent images are used as div image background because of the reason below
  "imageasbackground": false,     //we have a weird behaviour when images are used in the bottom of the page (PDF) so we use them as background to avoid the content going on two pages
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "14.13in",    //1449px
    "page-width" : "8.63in",      //1124px
    "page-count" : 1            
  },
  "hasLayoutsInComponentsFolder": true,
  "logocolor": 'black',
  "sections":[
     {//header
        "active":true,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
               { "id":0, "active":false , "class":"js-activate-suboption", "type":"header", "name":"logo left"},
               { "id":1, "active":false, "class":"js-activate-suboption", "type":"header", "name":"logo right"},
               { "id":2, "active":true , "class":"js-activate-suboption", "type":"header", "name":"logo center"},
            ]
           }
        ],
        "name": "header"
     },
     {//image
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ],
        "name": "image"
     },
     {//text
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ],
        "name": "text"
     },
     {//agent
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":[
                 //these options should be showing only if we have more than 3 agents available
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"two agents", "action":"layout"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"one agent", "action":"layout"}
              ]
           },
           {
              "title":"content",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"standard a", "action":"content"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"standard b", "action":"content"}
              ]
           },
           {
              "title":"source",
              "layouts":[
                 { "id":0, "active":true , "class":"js-activate-suboption", "type":"agent", "name":"listing agent", "action":"source"},
                 { "id":1, "active":false, "class":"js-activate-suboption", "type":"agent", "name":"current agent", "action":"source"}
              ]
           }
        ],
        "name": "agent"
     },
     {//footer
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ],
        "name": "footer"
     },
     {//theme
        "active":false,
        "subsections":[
           {
              "title":"layouts",
              "layouts":false
           }
        ],
        "name": "theme"
     },
     {//page
        "active":false,
        "subsections":[
           {
              "title":"floorplan",
              "layouts":false
           }
        ],
        "name": "page"
     }
  ],
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text":   'content2'
  },
  //-------------render--------------
  render : function (me) {
    //Layout option 'Two Agents' is available only with Source set to 'Listing Agent'

    //[layout,content,source] Example: [-1, 0, 1], we do not have any layouts available, content is set to 'Standard A' and 'Current Agent' is selected as source
    // -1: not available, 0: option #0, 1: option #1
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    //load agentScheme array with the initial settings - this should be custom for every theme 
    if (A2 != false) { 
      me.agentScheme[0] = 0; //we set the Layout setting on 'Two Agents'
      A1.AgentTitle!=void 0 || A2.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
      me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
    } else {
      if (A1!=false){
        A1.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1;
        me.agentScheme[2] = 0;
      } else {
        AD.AgentTitle!=void 0? me.agentScheme[1]=0 : me.agentScheme[1]=1;
        me.agentScheme[2] = 1;
      }
    };

    //load each section
    me.template.changeHeaderLayout("2", me, true); 
    me.template.changeTextLayout("0", me, true); //image and agent are added within changeTextLayout
  },
  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
        p = me.currentTemplateParams;
        height = 100,
        options = {};

   switch (layout) {
      case "0":
        options = { 
          "logo": p.LogoURL,
          "height": height , 
          "align": "left"
        };
        me.renderSection(section, "#headerlayout1", options, "header");
    break;
    case "1":
        options = { 
          "logo": p.LogoURL,
          "height": height,
          "align": "right"
        };
        me.renderSection(section, "#headerlayout1", options, "header");
    break;
     case "2":
        options = { 
          "logo": p.LogoURL,
          "height": height,
          "align": "center"
        };
        me.renderSection(section, "#headerlayout1", options, "header");
    break;
    }
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;
    
    //add property details
    var content = "", listingData = p.Listing,
        br = '<br><br><br>',
        x = [listingData.AddrCity, listingData.AddrDisplay, listingData.BathsCombined, listingData.Bedroom];
    for (i=0; i<x.length; i++){
        if (x[i]!= '' && x[i]!= null){
            if (i < 2) content += x[i] + br;
            if (i == 2) content += x[i+1] + ' Bed / ' + x[i] + ' Bath';
        }
    };

    me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
    var options = {
      text1: {'id': 0, 'text': (me.getEditorText({id: 0, words: 150}) != '') ? me.getEditorText({id: 0, words: 150}) : p.Listing.CommentsLong, 'words': 150 , 'wordsPerLine': 14 },
      text2: {'id': 4, 'text': content, 'textPrice': p.Listing.Price},
      text3: {'id': 3, 'text': p.Listing.Address},
      agent: me.template.agentOptions(me, A1, A2, me.agentScheme[1]==0)
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible");
    var p = me.currentTemplateParams;

    switch (action){
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        switch (layout) {
          case "0":
                var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1]==1);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1": 
                var options = me.template.agentOptions(me, A1, false, me.agentScheme[1]==1);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
        };
        me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;

      //CONTENT
      case "content":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A2 = (me.agentScheme[0] == 1) ? false : A2;
        switch (layout) {
          case "0":
                var options = me.template.agentOptions(me, A1, A2, true);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1":
                var options = me.template.agentOptions(me, A1, A2, false);
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
        };
        me.agentScheme[1] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;

      //SOURCE
      case "source":
        var agentPhotoWidth = 80,
            agentPhotoHeight = 102;
        me.agentScheme[0] == 1 ? (A1 = p.Agent1, A2 = false) : (A1 = p.Agent1, A2 = p.Agent2);
        switch (layout) {
          case "0":
                var options = {
                   'Agent1': (A1 == false) ? false :{
                    'AgentName': A1.AgentName,
                    'AgentTitle': (me.agentScheme[1]==1 || (A1.AgentTitle == void 0 && A1.AgentTitle == void 0)) ? false : A1.AgentTitle,
                    'AgentEmail': A1.AgentEmail,
                    'AgentPhonePrimary': A1.AgentPhonePrimary,
                    'AgentPhoto': me.generateImage(agentPhotoWidth, agentPhotoHeight, A1.AgentPhoto, true)
                   },
                   'Agent2': (A2 == false) ? false : {
                    'AgentName': A2.AgentName,
                    'AgentTitle': (me.agentScheme[1]==1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                    'AgentEmail': A2.AgentEmail,
                    'AgentPhonePrimary': A2.AgentPhonePrimary,
                    'AgentPhoto': me.generateImage(agentPhotoWidth, agentPhotoHeight, A2.AgentPhoto, true)
                   },
                };
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
          case "1":
                if (p.DefaultAgent.AgentTitle == void 0) { me.agentScheme[1]=1 }
                me.agentScheme[0] = 1;
                var options = {
                   'Agent1': p.DefaultAgent,
                   'Agent2': false
                };
                me.renderSection(section, "#agentlayout1", options, "agent");
          break;
        };
        me.agentScheme[2] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
  },
  //-------------helpers--------------
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
    switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('source',  1, 'active',    false);
      break;
      case '[1,0,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true ),
        modifier('content', 0, 'active',    true ),
        modifier('content', 1, 'active',    false);
      break;
      case '[1,0,1]':
        modifier('layout',  0, 'active',    false);
      break;
      case '[1,1,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true );
      break;
      case '[1,1,1]':
        modifier('layout',  0, 'available', false),
        modifier('layout',  0, 'active',    false),
        modifier('layout',  1, 'active',    true ),
        modifier('content', 0, 'available', false),
        modifier('content', 0, 'active',    false),
        modifier('content', 1, 'active',    true );
      break;
    }
    console.log(me.agentScheme);
  },
  agentOptions: function(me, A1, A2, title){
    var agentPhotoWidth = 80,
        agentPhotoHeight = 102;
    modifier = function(A){
      return (A == false) ? false : {
            'AgentName': A.AgentName,
            'AgentTitle': title ? A.AgentTitle : false,
            'AgentEmail': A.AgentEmail,
            'AgentPhonePrimary': A.AgentPhonePrimary,
            'AgentPhoto': me.generateImage(agentPhotoWidth, agentPhotoHeight, A.AgentPhoto, true),
            'AgentPhotoHeight': agentPhotoHeight,
            'AgentPhotoWidth': agentPhotoWidth
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2)
    }
  },
  textEditor : function(e, me){
    var el = $(e.currentTarget),
            content = '';

        content = el.find(".js-empty-this").html().replace(/<br\s*[\/]?>/gi, "\n");

        var html = '' +
            '<div class="js-edit-box edit-box small" style="min-height: 120px;"">' +
                '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
                '<div style="margin:4px 0">' + 
                    '<input class="js-radio-select" type="radio" name="option" option="0" value="In Contract"><label style="margin: 0 4px; vertical-align: text-bottom;">In Contract</label>' +
                    '<input class="js-radio-select" type="radio" name="option" option="1" value="Active"><label style="margin: 0 4px; vertical-align: text-bottom;">Active</label>' +
                    '<input class="js-radio-select" type="radio" name="option" option="2" value="Pending"><label style="margin: 0 4px; vertical-align: text-bottom;">Pending</label>' +
                    '<input class="js-radio-select" type="radio" name="option" option="3" value="Sold"><label style="margin: 0 4px; vertical-align: text-bottom;">Sold</label>' +
                '</div>' +
                '<div class="wrap-btn">' +
                    '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
                    '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
                '</div>' +
            '</div>';

        //avoid having multiple boxes opened
        if (typeof $(".js-edit-box") != undefined) {
            $(".js-edit-box").remove();
        };

        //generate box content
        $(".js-preview-area:visible").append(html);

        var val = $(".js-type-selector").attr("option");
        $($(".js-radio-select")[val]).prop('checked', true);

        //button events
        $('.js-cancel-editing').on('click', function () {
            $(".js-edit-box").remove();
        });

        $('.js-done-editing').on('click', function () {
            var text = $(".js-editing-textarea").val().replace(/\r\n|\r|\n/g , "<br>");
            var input = $("input[type=radio]:checked").val();
            var inputNo = $("input[type=radio]:checked").attr("option");
            $('.js-empty-this').empty().append(text);
            $('.js-type-selector').empty().attr("option", inputNo).text(input);
            $(".js-edit-box").remove();
        });
  }
}