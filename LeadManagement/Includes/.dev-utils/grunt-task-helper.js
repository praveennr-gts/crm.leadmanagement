"use strict";


module.exports = {

	EnhanceTask
	
}

// helper method that executes a callback before the task name specified
// the before callback should return any arguments that need to be passed to the original task
function EnhanceTask(grunt, taskName, beforeCallback, afterCallback) {

	// if the original task doesn't exist, return
	if (!grunt.task.exists(taskName))
		return;

	// if no before callback specified, create a dummy callback
	if (typeof beforeCallback != "function")
		beforeCallback = function() { return Array.from(arguments); };

	// if no after callback specified, create a dummy callback
	if (typeof afterCallback != "function")
		afterCallback = function() { };

	// create a temporary task name
	const temporaryTaskName = taskName + "_" + require("crypto").randomBytes(16).toString("hex");

	// rename the original task so we can reference it afterwards
	grunt.task.renameTask(taskName, temporaryTaskName);

	// register a new task instead of the one to override
	grunt.task.registerTask(taskName, "Placeholder task for " + taskName + " to allow custom code to be ran before the actual task code", function() {
		
		// execute the callback and read the arguments to pass to the original task
		let argumentsForTheOriginalTask = beforeCallback.apply(this, arguments);

		// define the call to the original task
		let originalTaskCall = taskName;
		
		try {
			originalTaskCall = GetTaskWithArguments(taskName, argumentsForTheOriginalTask);
		}
		catch (error) {
			throw new Error("EnhanceTask expects [callback] to return a null value, an Array or a String: " + error);
		}

		// rename the task back to its original name
		grunt.task.renameTask(temporaryTaskName, taskName);

		// run the original task and pass any arguments needed
		grunt.task.run(originalTaskCall);
		
		// call the after callback
		afterCallback.apply(this, arguments);
	});
}

function GetTaskWithArguments(taskName, taskArguments) {

	// if the arguments for the original task is an array, convert it to string
	if (Array.isArray(taskArguments)) {
		taskArguments = taskArguments.join(":");
	}

	// if arguments are not null and they're not of type string
	if (taskArguments !== undefined && taskArguments !== null && typeof taskArguments != "string") {
		throw new Error("Task arguments should be a null value, an Array or a String.");
	}
	
	return taskName + (taskArguments !== undefined && taskArguments !== null ? ":" + taskArguments.toString() : "");
}
