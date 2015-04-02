function WorkFlow(defaults) {
	var chartDefaults = $.extend({},
		{
			selector: null,
			rawData: null,
			marginTop: 120,
		}, defaults);
  	var colors = ["#99a154", "#ffbb63", "#5a9dc8"];
	var container = d3.select(chartDefaults.selector);
	var width = parseInt(container.style('width').replace('px', ''), 10);
  	var height = parseInt(container.style('height').replace('px', ''), 10);
	var x = d3.scale.linear()
		.range([chartDefaults.marginTop , height - chartDefaults.marginTop / 2]);

	var data = chartDefaults.rawData;
	data.unshift({"DelayInDays": 0, "Title": "START", "Description": "", "Completed": (JSON.parse(chartDefaults.rawData[0].Completed)) ? "true" : "false"});
	data.push({"DelayInDays": data[data.length - 1].DelayInDays + 1, "Title": "", "Description": "", "Completed": "false"});
	//console.log(data);
	x.domain([0, d3.max(data, function(d) { return d.DelayInDays; })]);

	this.drawChart = function () {
		var svg = container.append("svg").attr("width", width).attr("height", height);

		this.addDefinition(svg);

		var lineGroup = svg.append("g")
			.attr("transform", "translate(" + Math.round(width/2) + ", 0)")
			.attr("stroke-width", 7);

		lineGroup.append("line")
		 	.attr("x1", 0)
		 	.attr("y1", chartDefaults.marginTop)
		 	.attr("x2", 0)
		 	.attr("y2", height - chartDefaults.marginTop / 2)
		 	.attr("stroke", "#eee");

		lineGroup.selectAll("line")
			.data(data)
		    .enter().append("line")
		    .attr("x1", 0)
		    .attr("y1", chartDefaults.marginTop)
		    .attr("x2", 0)
		    .attr("y2", function(d, i) {
		    	return x(d.DelayInDays);
		    })
		    .attr("stroke", function(d, i) { 
		    	var completed = JSON.parse(d.Completed);
		 		if (completed) return "#f0704b";
		    	else return "";
		    });

		var circleGroup = svg.append("g")
      		.attr("transform", "translate(" + Math.round(width/2) + ", 0)")		
		 	.attr("stroke-width", 5);

		circleGroup.selectAll("circle")
			.data(data)
		    .enter().append("circle")
		 	.attr("cx", 0)
		 	.attr("cy", function(d) { return x(d.DelayInDays); })
		 	.attr("r", 10)
		 	.attr("stroke-width", 4)
		 	.attr("stroke", function(d, i) {
		 		var completed = JSON.parse(d.Completed);
		 		if (completed) return "#f0704b";
		 		else return "#eee";
		 	})
		 	.attr("class", function(d, i) {
		 		if (i == 0 || i == data.length - 1) return "";
		    	else return "circles index" + i;
		    })
		 	.style("fill", function(d, i) { 
		 		var completed = JSON.parse(d.Completed);
		 		if (completed) return "#f0704b";
		 		else {
			 		if (i == 0 || i == data.length - 1) return "#eee";
			    	else if (i <= colors.length) return colors[i - 1];
			    	else return colors[i % colors.length - 1]; 
			    }
		 	})
		 	.style("filter", function(d, i) {
		    	if (i == 0) return;
		    	else return "url(#drop-shadow-cir)"
		    })
		    .style("cursor", function(d, i) {
		    	if (i == 0 || i == data.length - 1) return "default";
		    	else return "pointer";
		    })
		    .on('mouseover', function (d) {
		        var index = d3.select(this).attr("class");
		        if (index) {
		        	index = index.replace(/\D/g, '');
		        	d3.select(".gpindex" + index).transition().style("opacity", 1);
		        	d3.select(this).transition().style("stroke", "#eee");
		        }
			})
			.on('mouseout', function (d) {
				var index = d3.select(this).attr("class");
		        if (index) {
		        	index = index.replace(/\D/g, '');
		        	d3.select(".gpindex" + index).transition().style("opacity", 0.35);

			        var completed = JSON.parse(d.Completed);
			 		if (completed)
			        	d3.select(this).transition().style("stroke", "#f0704b");
			        else 
			        	d3.select(this).transition().style("stroke", "#eee");
			    }
			});

		var sudoGroup = svg.append("g")
      		.attr("transform", "translate(" + Math.round(width/2) + ", 0)");	

		var subGroup = sudoGroup.selectAll("g")
			.data(data)
		    .enter().append("g")
		    .attr("transform", function(d, i) {
		    	if (i == 0) return "translate(-50, " + (chartDefaults.marginTop - 75) +")";
		    	else if (i == data.length - 1) return "translate(-50, " + (x(d.DelayInDays) + 25) + ")";
		    	else if (i % 2 == 0) return "translate(45, " + (x(d.DelayInDays) - 30) + ")";
		    	else return "translate(-195, " + (x(d.DelayInDays) - 30) + ")";
		    })
		    .attr("class", function(d, i) {
		    	if (i == 0 || i == data.length - 1) return "";
		    	else return "gpindex" + i;
		    })
		    .style("opacity", function(d, i) {
		    	if (i == 0) return 1;
		    	else return 0.35;
		    });

		subGroup.append("rect")
		  	.attr("rx", function(d, i) { 
		  		if (i == 0) return 2;
		  		else return 10; 
		  	})
    		.attr("ry", function(d, i) { 
		  		if (i == 0) return 2;
		  		else return 10; 
		  	})
			.attr("x", 0)
			.attr("y", 0)
		    .attr("width", function(d, i) {
		    	if (i == 0) return 100;
		    	if (i == data.length - 1) return 0;
		    	else return 150;
		    })
		    .attr("height", function(d, i) {
		    	if (i == 0) return 50;
		    	if (i == data.length - 1) return 0;
		    	else return 100;
		    })
		    .attr("stroke", "#eee")
		    .attr("stroke-width", function(d, i) {
		    	if (i == 0) return 2;
		    	else return 7;
		    })
		    .style("fill", function(d, i) { 
		    	if (i == 0 || i == data.length - 1) return "#616c72";
		    	else if (i <= colors.length) return colors[i - 1];
		    	else return colors[i % colors.length - 1]; 
		    })
		    .style("filter", function(d, i) {
		    	if (i == 0) return;
		    	else return "url(#drop-shadow-rect)"
		    });

    	subGroup.append("text")
			.attr("x", function(d, i) {
				if (i == 0 || i == data.length - 1) return 27;
				else return 10;
			})
			.attr("y", function(d, i) {
				if (i == 0 || i == data.length - 1) return 20;
				else return 15;
			})
		    .attr("dy", "0.71em")
		    .text(function(d, i) {
                return d.Title;
		    })
		    .style("fill", function(d, i) {
				return "#eee";
		    })
		    .style("font-size", "13px")
		    .style("font-weight", "bold");

        subGroup.append("text")
			.attr("x", function(d, i) {
				if (i == 0 || i == data.length - 1) return 27;
				else return 10;
			})
			.attr("y", function(d, i) {
				if (i == 0 || i == data.length - 1) return 40;
				else return 33;
			})
		    .attr("dy", "0.71em")
		    .text(function(d, i) {
                return d.Description;
		    })
		    .style("fill", function(d, i) {
				return "#eee";
		    })
		    .style("font-size", "12px")
		    .call(wrap);

		subGroup.append("polygon")
		  	.attr("points", function(d, i) {
		  		if (i == 0 || i == data.length - 1) return "";
		  		else if (i%2 == 0) return "-15,30 0,20 0,40";
		  		else return "165,30 150,20 150,40";
		  	})
		  	.style("fill", "#eee");

	};

	this.addDefinition = function (svg) {
		// start of filterRect definition
		var defsRect = svg.append("defs");
		var filterRect = defsRect.append("filter")
		    .attr("id", "drop-shadow-rect")
		    .attr("height", "130%");

		filterRect.append("feGaussianBlur")
		    .attr("in", "SourceAlpha")
		    .attr("stdDeviation", 6)
		    .attr("result", "blur");

		filterRect.append("feOffset")
		    .attr("in", "blur")
		    .attr("dx", -3)
		    .attr("dy", 4)
		    .attr("result", "offsetBlur");

		var feMergeRect = filterRect.append("feMerge");

		feMergeRect.append("feMergeNode")
		    .attr("in", "offsetBlur")
		feMergeRect.append("feMergeNode")
		    .attr("in", "SourceGraphic");
		// End of filterRect definition

		// start of filterCir definition
		var defsCir = svg.append("defs");
		var filterCir = defsCir.append("filter")
		    .attr("id", "drop-shadow-cir")
		    .attr("height", "170%");

		filterCir.append("feGaussianBlur")
		    .attr("in", "SourceAlpha")
		    .attr("stdDeviation", 2)
		    .attr("result", "blur");

		filterCir.append("feOffset")
		    .attr("in", "blur")
		    .attr("dx", 0)
		    .attr("dy", 2)
		    .attr("result", "offsetBlur");

		var feMergeCir = filterCir.append("feMerge");

		feMergeCir.append("feMergeNode")
		    .attr("in", "offsetBlur")
		feMergeCir.append("feMergeNode")
		    .attr("in", "SourceGraphic");
		// End of filterCir definition
	};

	//Wrapping long text: http://bl.ocks.org/mbostock/7555321#index.html
	function wrap(text, width) {
		text.each(function() {
			var text = d3.select(this),
			    words = text.text().split(/\s+/).reverse(),
			    word,
			    line = [],
			    lineNumber = 0,
			    lineHeight = 1.1, // ems
			    x = text.attr("x");
			    y = text.attr("y"),
			    dy = parseFloat(text.attr("dy")),
			    tspan = text.text(null).append("tspan").attr("x", x).attr("y", y).attr("dy", dy + "em")
			    width = width || 130;

			while (word = words.pop()) {
				line.push(word);
				tspan.text(line.join(" "));
				if (tspan.node().getComputedTextLength() > width) {
					line.pop();
					tspan.text(line.join(" "));
					line = [word];
					tspan = text.append("tspan").attr("x", x).attr("y", y).attr("dy", ++lineNumber * lineHeight + dy + "em").text(word);
				}
			}
		});
	}

}
