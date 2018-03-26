The "Sys.Objects" folder contains database objects, alter scripts, that will be always executed.

Note: 
	- all the scripts, except the scripts found in the "Table" subfolder, have to be added as embedded resources.
	- since these scripts are always executed, the scripts have to be idempotent