# A slow AI answer loses the whole report

When the Hugging Face request fails with an HTTP error, the run still saves its history entry and writes a report with a placeholder. When the request times out instead, the run ends before either happens, even if files were already deleted.

A timeout of the AI request should be treated like any other failed AI request. Stopping the program with Ctrl+C, or its own overall time limit, must still stop it.
