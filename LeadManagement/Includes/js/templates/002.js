var template = {
  "version": 2, //version 2.0
  "documenttype": "flyer", //specify document type (value: flyer or newsletter)
  "templayouts": {
    "agent": 0, //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0 //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  }, //agent images are used as div image background because of the reason below
  "imageasbackground": false, //we have a weird behaviour when images are used in the bottom of the page (PDF) so we use them as background to avoid the content going on two pages
  "multipleagents": true, //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height": "11.13in", //1449px
    "page-width": "8.63in", //1124px
    "page-count": 1
  },
  "hasLayoutsInComponentsFolder": true,
  "logocolor": 'white',
  "menu": {
      "header":{
        "active":true,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"logo left"},
            {"id":1, "active":false, "name":"logo right"}
          ]
        }
      },
      "content": {
        "options": [{
            "id": 0,
            "active": true,
            "name": "St.Martin logo"
          },
          {
            "id": 1,
            "active": false,
            "name": "St.Maarten logo"
          }
        ]
      }
    },
    "image": false,
    "text": false,
    "agent": {
      "active": false,
      "layout": {
        "options": [{
            "id": 0,
            "active": true,
            "name": "two agents"
          },
          {
            "id": 1,
            "active": false,
            "name": "one agent"
          }
        ]
      },
      "content": {
        "options": [{
            "id": 0,
            "active": true,
            "name": "standard a"
          },
          {
            "id": 1,
            "active": false,
            "name": "standard b"
          }
        ]
      },
      "source": {
        "options": [{
            "id": 0,
            "active": true,
            "name": "listing agent"
          },
          {
            "id": 1,
            "active": false,
            "name": "current agent"
          }
        ]
      }
    },
    "footer": {
      "active": false,
      "layouts": [{
          "id": 0,
          "active": true,
          "name": "center"
        },
        {
          "id": 1,
          "active": false,
          "name": "left aligned"
        }
      ]
    },
    "theme": {
      "active": false,
      "layouts": [{
          "id": 0,
          "active": true,
          "name": "marine blue"
        },
        {
          "id": 1,
          "active": false,
          "name": "burgundy"
        },
        {
          "id": 2,
          "active": false,
          "name": "wine berry"
        }
      ]
    },
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content1',
    "text": 'content2',
    "footer": 'content3',
    "agent": 'content4'
  },
  //-------------render--------------
  render: function(me) {
    //Layout option 'Two Agents' is available only with Source set to 'Listing Agent'

    //[layout,content,source] Example: [-1, 0, 1], we do not have any layouts available, content is set to 'Standard A' and 'Current Agent' is selected as source
    // -1: not available, 0: option #0, 1: option #1
    me.agentScheme = [-1, -1, -1]; //as default we suppose we do not have any information available for any option

    var AD = me.newAgentData[0],
      A1 = (me.newAgentData[1] != undefined) ? me.newAgentData[1] : false,
      A2 = (me.newAgentData[2] != undefined) ? me.newAgentData[2] : false;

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
      A1.AgentTitle != void 0 || A2.AgentTitle != void 0 ? me.agentScheme[1] = 0 : me.agentScheme[1] = 1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
      me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
    } else {
      if (A1 != false) {
        A1.AgentTitle != void 0 ? me.agentScheme[1] = 0 : me.agentScheme[1] = 1;
        me.agentScheme[2] = 0;
      } else {
        AD.AgentTitle != void 0 ? me.agentScheme[1] = 0 : me.agentScheme[1] = 1;
        me.agentScheme[2] = 1;
      }
    };

    //load each section
    me.template.changeHeaderLayout("0", me, true, 'layout');
    me.template.changeAgentLayout("0", me, true, 'layout');
    me.template.changeTextLayout("0", me, true); //agent is added within changeTextLayout
    me.template.changeFooterLayout("0", me, true);

    // keep track of the changes done to the agent menu
    //me.template.updateAgentMenu(me);
  },
  changeHeaderLayout: function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
      p = me.currentTemplateParams,
      width = 400,
      height = 100,
      options = {};
    
    me.headerScheme = [0, 0, 0];
    switch (action) {
      //LAYOUT
      case "layout":
        switch (layout) {
          case "0":
            options = {
              "logo": p.LogoURL,
              "height": height,
              "align": "left",
              "width": width,
              headercolor: (me.agentData.IdWebsite == 552) ? "rgb(22, 115, 120)" : false
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            me.headerScheme[0] = parseInt(layout);
            me.template.updateHeaderMenu(me);
            break;
          case "1":
            options = {
              "logo": p.LogoURL,
              "height": height,
              "align": "right",
              "width": width,
              headercolor: (me.agentData.IdWebsite == 552) ? "rgb(22, 115, 120)" : false
            };
            me.renderSection(section, "#headerlayout1", options, "header");
            me.headerScheme[0] = parseInt(layout);
            me.template.updateHeaderMenu(me);
            break;
        };
        break;
      case "content":
        switch (layout) {
          case "0":
            options = {
              "logo": p.LogoURL
            }
            me.renderSection(section, "#headerlayout1", options, "header");
            me.headerScheme[1] = parseInt(layout);
            me.template.updateHeaderMenu(me);
          break;
          case "1":
            options = {
              "logo": 'https://xcelerate-us.s3.amazonaws.com/logos/dark/Saunders_Logo.png'
            }
            me.renderSection(section, "#headerlayout1", options, "header");
            me.headerScheme[1] = parseInt(layout);
            me.template.updateHeaderMenu(me);
          break;
        }
    };
    console.log(me.headerScheme)
  },
  changeTextLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;

    //add property details
    var units = "",
      content = "",
      listingData = p.Listing;

    var tmk = listingData.RealEstateTaxMonthly;
    var tmk_data = "";
    if (tmk == 0)
      tmk_data = "";
    else
      tmk_data = tmk + "/month";

    var x = ['TMK', 'MLS#', 'BEDROOM', 'BATH', 'INTERIOR AREA', 'OTHER AREA', 'GARBAGE AREA', 'LAND AREA', 'YEAR BUILT', 'TAXES', 'INCLUSIONS'];
    var y = [listingData.TaxRollNumber, listingData.IdMLS, listingData.Bedroom, listingData.BathsCombined, listingData.SqFeetInteriorDisplay, "", "", listingData.LotSizeDisplay, listingData.BuiltYear, tmk_data, listingData.Inclusions];

    for (var i = 0; i < x.length; i++) {
      switch (x[i]) {
        case 'INTERIOR AREA':
          units = 'SF';
          break;
        case 'LAND AREA':
          units = 'Acres';
          break;
        default:
          units = '';
      };

      content += (y[i] != '' && y[i] != null) ? '<tr><td style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;" width="50%">' + x[i] + ':</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20px; color: #000; padding-left:2%;word-break: break-word;" width="48%">' + y[i] + ' ' + units + '</td></tr>' : '';
    }

    me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
    var options = {
      text0: {
        'id': 0,
        'text': (me.getEditorText({
          id: 0,
          words: 100
        }) != '') ? me.getEditorText({
          id: 0,
          words: 100
        }) : p.Listing.CommentsLong,
        'words': 100,
        'wordsPerLine': 14
      },
      text1: {
        'id': 3,
        'address': p.Listing.AddrDisplay,
        'price': " | " + p.Listing.Price
      },
      text2: {
        'id': 4,
        'text': content
      },
      agent: me.template.agentOptions(me, A1, A2, me.agentScheme[1] == 1)
    };
    switch (layout) {
      case "0":
        me.renderSection(section, "#textlayout1", options, "text");
        break;
    }
  },
  changeFooterLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-footer:visible");
    var p = me.currentTemplateParams, options = {}, color = "#FFF", agent479 = false, agent514 = false;

    if (p.agentData.IdWebsite == 525) {
      color = "#000";
    }

    if (p.agentData.IdWebsite == 514) {
      agent514 = true;
    }

    if (p.agentData.IdWebsite == 479) {
      agent479 = true;
    }


    switch (layout) {
      case "0":
        options = {
          "align": "center",
          "color": color,
          "agent479": agent479,
          "agent514": agent514,
          "brokerName": p.agentData.BrokerName,
          footercolor: (me.agentData.IdWebsite == 552) ? "rgb(22, 115, 120)" : false
        };
        me.renderSection(section, "#footerlayout1", options, "footer");
        break;
      case "1":
        options = {
          "align": "left",
          "color": color,
          "agent479": agent479,
          "agent514": agent514,
          "brokerName": p.agentData.BrokerName,
          footercolor: (me.agentData.IdWebsite == 552) ? "rgb(22, 115, 120)" : false
        };
        me.renderSection(section, "#footerlayout1", options, "footer");
        break;
    }
  },
  changeAgentLayout: function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible");
    var p = me.currentTemplateParams;

    switch (action) {
      //LAYOUT
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        switch (layout) {
          case "0":
            console.log(me.agentScheme[1]);
            var options = me.template.agentOptions(me, A1, A2, me.agentScheme[1] == 1, true);
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          case "1":
            var options = me.template.agentOptions(me, A1, false, me.agentScheme[1] == 1, true);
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
            var options = me.template.agentOptions(me, A1, A2, true, true);
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          case "1":
            var options = me.template.agentOptions(me, A1, A2, false, false);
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
              'Agent1': (A1 == false) ? false : {
                'AgentName': A1.AgentName,
                'AgentTitle': (me.agentScheme[1] == 1 || (A1.AgentTitle == void 0 && A1.AgentTitle == void 0)) ? false : A1.AgentTitle,
                'AgentEmail': A1.AgentEmail,
                'AgentPhonePrimary': A1.AgentPhonePrimary,
                'AgentPhoneOffice': A1.AgentPhoneOffice,
                'AgentPhoto': me.generateImage(agentPhotoWidth, agentPhotoHeight, A1.AgentPhoto, true)
              },
              'Agent2': (A2 == false) ? false : {
                'AgentName': A2.AgentName,
                'AgentTitle': (me.agentScheme[1] == 1 || (A2.AgentTitle == void 0 && A2.AgentTitle == void 0)) ? false : A2.AgentTitle,
                'AgentEmail': A2.AgentEmail,
                'AgentPhoneOffice': A2.AgentPhoneOffice,
                'AgentPhoto': me.generateImage(agentPhotoWidth, agentPhotoHeight, A2.AgentPhoto, true)
              },
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          case "1":
            if (p.DefaultAgent.AgentTitle == void 0) {
              me.agentScheme[1] = 1
            }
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
  updateAgentMenu: function(me) {
    modifier = function(action, layout, attribute, state) {
      me.modal.find('.js-activate-suboption[action="' + action + '"][layout="' + layout + '"]').attr(attribute, state)
    };
    switch (JSON.stringify(me.agentScheme)) {
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('source', 1, 'active', false);
        me.updateMenuSettings('agent', 0, 'source');
        break;
      case '[1,0,0]':
        modifier('layout', 0, 'available', true),
        modifier('content', 0, 'available', true),
        modifier('source', 1, 'available', true),
        modifier('content', 0, 'active', true),
        modifier('content', 1, 'active', false);
        me.updateMenuSettings('agent', 0, 'content');
        break;
      case '[1,0,1]':
        modifier('layout', 0, 'active', false);
        me.updateMenuSettings('agent', 1, 'layout');
        break;
      case '[1,1,0]':
        modifier('layout', 0, 'available', true),
          modifier('content', 0, 'available', true),
          modifier('source', 1, 'available', true);
        break;
      case '[1,1,1]':
        modifier('layout', 0, 'available', false),
          modifier('layout', 0, 'active', false),
          modifier('layout', 1, 'active', true),
          modifier('content', 0, 'available', false),
          modifier('content', 0, 'active', false),
          modifier('content', 1, 'active', true);
        me.updateMenuSettings('agent', 1, 'layout');
        me.updateMenuSettings('content', 1, 'content');
        break;
    }
  },

  updateHeaderMenu: function(me) {
    modifier = function(action, layout, attribute, state) {
      me.modal.find('.js-activate-suboption[action="' + action + '"][layout="' + layout + '"]').attr(attribute, state)
    };
    console.log((JSON.stringify(me.headerScheme)));
    switch (JSON.stringify(me.headerScheme)) {
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  2, 'available', true );
      break;
      case '[1,0,0]':
        modifier('layout', 0, 'available', true),
        modifier('content', 0, 'available', true),
        modifier('source', 1, 'available', true),
        modifier('content', 0, 'active', true),
        modifier('content', 1, 'active', false);
        me.updateMenuSettings('header', 0, 'content');
        break;
    }
  },

  agentOptions: function(me, A1, A2, title, photo) {
    var agentPhotoWidth = 80,
      agentPhotoHeight = 102;
    modifier = function(A) {
      return (A == false) ? false : {
        'AgentName': A.AgentName,
        'AgentTitle': title ? A.AgentTitle : false,
        'AgentEmail': A.AgentEmail,
        'AgentPhonePrimary': A.AgentPhonePrimary,
        'AgentPhoneOffice': A.AgentPhoneOffice,
        'AgentPhoto': photo ? me.generateImage(agentPhotoWidth, agentPhotoHeight, A.AgentPhoto, true) : false,
        'AgentPhotoHeight': agentPhotoHeight,
        'AgentPhotoWidth': agentPhotoWidth
      }
    }
    return {
      'Agent1': modifier(A1),
      'Agent2': modifier(A2)
    }
  },
  textEditor: function(e, me) {
    var el = $(e.currentTarget),
      content = '',
      listingData = me.listingData;
    var x = [],
      y = [],
      i;

    $.each($(".js-property-details tr"), function(index, value) {
      x[index] = $(value).find("td:first-child").text();
      y[index] = $(value).find("td:last-child").text();
    });

    for (i = 0; i < x.length; i++) {
      content += '<div><i class="icon-move"></i><label>' + x[i] + '</label><input type="text" value="' + y[i] + '"/><i class="js-remove-item icon-minus-sign"></i></div>';
    };

    var html = '' +
      '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
      '<div class="js-add-info add-info">Add new</div>' +
      '<div class="wrap-btn">' +
      '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
      '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
      '</div>' +
      '<div class="js-info-overlay info-overlay">' +
      '<div><input name="name" type="text" placeholder="Name"></div>' +
      '<div><input name="value" type="text" placeholder="Value"></div>' +
      '<div>' +
      '<button style="margin-right: 4px;" type="button" class="js-cancel-adding btn btn-default">Cancel</button>' +
      '<button type="button" class="js-add-input btn btn-blue">Add</button>' +
      '</div>' +
      '</div>'
    '</div>';

    //avoid having multiple boxes opened
    if (typeof $(".js-edit-box") != undefined) {
      $(".js-edit-box").remove();
    };

    //generate box content
    $(".js-preview-area:visible").append(html);

    //make it sortable
    $(".js-editing-textarea").sortable();

    //button events
    $('.js-cancel-editing').on('click', function() {
      $(".js-edit-box").remove();
    });

    //remove item
    $('.js-editing-textarea').on('click', '.js-remove-item', function() {
      $(this).parent().remove();
    });

    $('.js-done-editing').on('click', function() {
      var content = '',
        i = 0,
        j = 0,
        x = [],
        y = [],
        color;
      $.each($(".js-editing-textarea > div"), function(index, value) {
        if ($(value).find('input').val() != '') {
          x[index] = $(value).find('input').val();
          y[index] = $(value).find('label').text().toUpperCase();
        };
      });
      $(".js-edit-box").remove();
      for (i = 0; i < x.length; i++) {

        var units = '';
        switch (y[i]) {
          case 'INTERIOR AREA':
            units = 'SF';
            break;
          case 'LAND AREA':
            units = 'Acres';
            break;
          default:
            units = '';
        };

        content += (x[i] != '' && x[i] != null) ? '<tr><td width="50%" style="text-align:right; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 18px; color: #000;">' + y[i] + '</td><td style="text-align:left; font-family:&#39;Segoe UI&#39;,&#39;sans-serif&#39;; font-size: 20px; color: #000; padding-left:2%;word-break: break-word;" width="48%">' + x[i] + ' ' + units + '</td></tr>' : '';
      };
      $(".js-property-details tbody").empty().html(content);
    });

    $('.js-add-info').on('click', function() {
      if ($(".js-editing-textarea input").length < 10) {
        $(".js-info-overlay").show();
      }
    });

    $('.js-add-input').on('click', function() {
      var overlay = $(".js-info-overlay");
      var name = overlay.find("input[name='name']").val();
      var value = overlay.find("input[name='value']").val();
      if (name != '') {
        $(".js-editing-textarea").append('<div><i class="icon-move"></i><label style="text-transform: uppercase;">' + name + '</label><input type="text" value="' + value + '"/><i class="js-remove-item icon-minus-sign"></i></div>')
      };
      overlay.find("input").val('');
      overlay.hide();
    });

    $('.js-cancel-adding').on('click', function() {
      $(".js-info-overlay").hide();
    });
  }
}