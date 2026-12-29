# `--task` accepts a missing or wrong value without a word

`MaintenanceAgent --task --clean` takes `--clean` as the name of the task, so the clean run the person asked for never happens and nothing says so. A `--task` at the very end of the line is ignored in the same silent way.

The person should be told what is wrong and the program should stop, before any scan or cleaning starts.
