var http = require('http');
var port = 1234;
var web = http.createServer(function(req, res) {
  res.writeHead(200, {
	'Content-Type': 'text/plain'
  });
  res.end("This is a sample text");
});
web.listen(port);
console.log("Web server is listening at port 1234...");
