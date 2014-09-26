define(function () {
    return function (data, selector) {
        var defaults = {
            marginLeft: 60,
            marginRight: 20,
            marginBottom: 25,
            axisHeight: 80,

            dateFormat: d3.time.format("%x %X %p").parse,

            customTimeFormat: d3.time.format.multi([
                [".%L", function (d) { return d.getMilliseconds(); } ],
                [":%S", function (d) { return d.getSeconds(); } ],
                ["%I:%M", function (d) { return d.getMinutes(); } ],
                ["%I %p", function (d) { return d.getHours(); } ],
                ["%a %d", function (d) { return d.getDay() && d.getDate() != 1; } ],
                ["%b %d", function (d) { return d.getDate() != 1; } ],
                ["%B", function (d) { return d.getMonth(); } ],
                ["%Y", function () { return true; } ]
            ]),

            palette:
            {
                "New": "#A1D99B",
                "Engage": "#9ECAE1",
                "Cold": "#C6DBEF",
                "Warm": "#6BAED6",
                "Hot": "#3182BD",
                "Closed": "#BDBDBD"
            },

            titles: [{ "title": "Phone" }, { "title": "Email" }, { "title": "Others"}]
        };

        var timeline, axisTimeline, thStatus, xStatus, axisStatus, xAct, svg, g1, g2, g3, g4, container, width, height, pathSpan;
        var tip = d3.tip()
            .attr('class', 'd3-tip')
            .offset([-10, 0])
            .html(function (d) {
                return d.comment + " at " + d.date;
            });

        this.drawChart = function () {
            var resizeLock;

            container = d3.select(selector);
            if (svg) svg.remove();
            drawSvg();
            draw();
            setData(data);

            d3.select(window).on('resize.for.' + selector, function () {
                if (resizeLock) {
                    clearTimeout(resizeLock);
                }

                resizeLock = setTimeout(function () {
                    resize(data);
                }, 300);
            });
        };

        function drawSvg() {
            width = parseInt(container.style('width').replace('px', ''), 10) || 100;
            height = parseInt(container.style('height').replace('px', ''), 10) || 135;

            timeline = d3.time.scale().range([0, (width - defaults.marginLeft - defaults.marginRight)]);

            axisTimeline = d3.svg.axis().scale(timeline).tickFormat(defaults.customTimeFormat);

            thStatus = d3.scale.threshold();

            xStatus = d3.scale.linear().range([0, (width - defaults.marginLeft - defaults.marginRight)]);

            axisStatus = d3.svg.axis().scale(xStatus).orient("top").tickSize(9);

            xAct = d3.scale.linear().range([0, (width - defaults.marginLeft - defaults.marginRight)]);

            svg = container.append("svg").attr("width", width).attr("height", height).call(tip);

            g1 = svg.append("g")
            .attr("transform", "translate(" + defaults.marginLeft + "," + (height - defaults.marginBottom) + ")");

            g2 = svg.append("g")
            .attr("transform", "translate(" + defaults.marginLeft + "," + (height - defaults.marginBottom - defaults.axisHeight) + ")");

            g3 = svg.append("g")
            .attr("transform", "translate(" + defaults.marginLeft + "," + Math.round(height - defaults.marginBottom - defaults.axisHeight * (3 / 4)) + ")");

            g4 = svg.append("g")
            .attr("transform", "translate(" + defaults.marginLeft + "," + Math.round(height - defaults.marginBottom - defaults.axisHeight * (3 / 4)) + ")");
        }

        function draw() {
            pathSpan = Math.round(defaults.axisHeight / 3 - 7);

            g3.selectAll("text")
            .data(defaults.titles)
            .enter()
            .append("text")
            .attr("x", -Math.round(defaults.marginLeft * (3 / 4)))
            .attr("y", function (d, i) { return i * pathSpan + 2; })
            .text(function (d) { return d.title; })
            .attr("class", "title");

            g3.selectAll("rect")
            .data(defaults.titles)
            .enter()
            .append("rect")
            .attr("width", width - (defaults.marginLeft + defaults.marginRight))
            .attr("height", 2)
            .attr("x", 0)
            .attr("y", function (d, i) { return i * pathSpan - 2; })
            .attr("class", "line");
        }

        function setData(data) {
            // parse data
            var activityArr = data.Activities || [];
            if (activityArr.length === 0) return;

            var data = {};
            var newDate = new Date();

            data.end = newDate.toLocaleDateString() + " " + newDate.toLocaleTimeString();
            data.start = activityArr[activityArr.length - 1].DateCreated;
            data.phone = [];
            data.status = [];
            data.email = [];
            data.others = [];

            /* for (var i = activityArr.length - 1; i >= 0; i--) {
            var activity = activityArr[i];
            switch (activity.Type) {
            case 10:
            data.email.push({ date: activity.DateCreated, comment: "Emailed" });
            break;
            case 20:
            data.phone.push({ date: activity.DateCreated, comment: "Called" });
            break;
            case 30:
            data.note.push({ date: activity.DateCreated, comment: "Added Note" });
            break;
            case 40:
            data.status.push({ date: activity.DateCreated, status: activity.Comments });
            break;
            default:
            break;
            }
            }*/

            for (var i = activityArr.length - 1; i >= 0; i--) {
                var activity = activityArr[i];
                switch (activity.Type) {
                    case ActivityTypeEnum.EMAILSENT:
                        data.email.push({ date: activity.DateCreated, comment: "Emailed" });
                        break;
                    case ActivityTypeEnum.CALLED:
                        data.phone.push({ date: activity.DateCreated, comment: "Called" });
                        break;
                    case ActivityTypeEnum.STATUSCHANGED:
                        data.status.push({ date: activity.DateCreated, status: activity.Comments });
                        break;
                    default:
                        data.others.push({ date: activity.DateCreated, comment: activity.DisplayType });
                        break;
                }
            }
            //end of parse data

            //build bottom date axis

            var startDate = defaults.dateFormat(data.start);


            var startTime = startDate.getTime();
            var endDate = defaults.dateFormat(data.end);
            var endTime = endDate.getTime();
            var StatusDate = [];
            var Color = [];
            var StatusValue = [];

            timeline.domain([startDate, endDate]);
            xStatus.domain([startTime, endTime]);
            xAct.domain([startTime, endTime]);

            g1.append("g").attr("class", "axis").attr("transform", "translate(0,0)").call(axisTimeline);

            //build status threshold
            data.status.forEach(function (d) {
                var date = defaults.dateFormat(d.date).getTime();
                var color = defaults.palette[d.status];
                var status = d.status;
                StatusDate.push(date);
                Color.push(date + "|" + color);
                StatusValue.push(status);
            });
            Color.unshift("start|#DADAEB");

            thStatus.domain(StatusDate).range(Color);

            g2.selectAll("rect")
            .data(thStatus.range().map(function (color) {
                var d = thStatus.invertExtent(color);
                if (d[0] === undefined) d[0] = xStatus.domain()[0];
                if (d[1] === undefined) d[1] = xStatus.domain()[1];
                return d;
            }))
            .enter().append("rect")
                .attr("height", defaults.axisHeight)
                .attr("x", function (d) { return xStatus(d[0]); })
                .attr("width", function (d) { return xStatus(d[1]) - xStatus(d[0]); })
                .style("fill", function (d) {
                    return thStatus(d[0]).split("|")[1];
                });

            axisStatus.tickValues(StatusDate).tickFormat(function (d) {
                return StatusValue[StatusDate.indexOf(d)];
            });

            g2.append("g").attr("class", "x axis").call(axisStatus);
            //end of build status threshold

            //build circles
            var circleGroups = [data.phone, data.email, data.others];

            for (var i = 0; i < circleGroups.length; i++) {
                circleGroups[i].forEach(function (d) {
                    d.dateint = defaults.dateFormat(d.date).getTime();
                });
            }

            var circlegroup = g4.selectAll("g").data(circleGroups).enter().append("g")
                        .attr("transform", function (d, i) { return "translate(" + 0 + "," + (i * pathSpan) + ")"; });

            circlegroup.selectAll("circle")
            .data(function (d) { return d; })
            .enter().append("circle")
            .attr("cx", function (d) { return xAct(d.dateint); })
            .attr("cy", 0)
            .attr("r", 5)
            .attr("class", "dots")
            .on('mouseover', function (d) {
                d3.select(this).attr("highlight", "true");
                tip.show(d);
            })
            .on('mouseout', function (d) {
                d3.select(this).attr("highlight", "false");
                tip.hide(d);
            });
            //end of build circles
        }

        function resize(data) {
            if (svg) { svg.remove(); }
            drawSvg();
            draw();
            setData(data);
        }

    };
});
