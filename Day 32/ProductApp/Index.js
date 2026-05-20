var express = require('express');
var app = express();

var path = require('path');
var application_root = __dirname;
app.use(express.static(path.join(application_root, "public")));

var bp = require('body-parser');
app.use(bp.json());
app.use(bp.urlencoded({ extended: true }));

var Product = require('./public/js/Product.js');
var prod = new Product();
prod.id = 101;
prod.name = "Mouse";
prod.category = "Hardware";
prod.price = 1500;
var products = new Array();
products.push(prod);

// Retrieving all products
app.get('/api/product', function(request, response) {
      return response.send(products);
});

// Inserting a Product
app.post('/api/product', function(request, response) {
    var prod = new Product();
    prod.id = request.body.id,
    prod.name = request.body.name;
    prod.category = request.body.category;
    prod.price = request.body.price;
    products.push(prod);
    console.log("New product added");
    return response.send(prod);
});

// Retrieving a single product by id
app.get('/api/product/byid/:id', function(request, response) {
    var pid = request.params.id;
    const product = products.find(prod => prod.id == pid);
        if (!product) {
            console.log("Product Id not found");
            response.statusCode = 404;
            return response.send({ "errorMsg": "No such product id" });
        }
        else {
            console.log("Product found");
            return response.send(product);
        }
});

// Retrieving products in a particular category
app.get('/api/product/bycat/:cat', function(request, response) {
    var category = request.params.cat;
    var prods = [];
    for (var i = 0; i < products.length; i++) {
        if (products[i].category == category)
            prods.push(products[i]);
    }
    return response.send(prods);
});

// Updating product details
app.put('/api/product/:id', function(request, response) {
    var pid = request.params.id;
    const product = products.find(prod => prod.id == pid);
    if (!product) {
        console.log("Product Id not found");
        response.statusCode = 404;
        return response.send({ "errorMsg": "No such product id" });
    }
    else {
        console.log("Product found");
        product.name = request.body.name;
        product.category = request.body.category;
        product.price = request.body.price;
        return response.send(product);
    }
});

// Deleting a product
app.delete('/api/product/:id', function(request, response) {
    var pid = request.params.id;
    const product = products.find(prod => prod.id == pid);
    if (!product) {
        console.log("Product Id not found");
        response.statusCode = 404;
        return response.send({ "errorMsg": "No such product id" });
    }
    else {
        console.log("Product found");
        var pos = products.indexOf(product);
        products.splice(pos, 1);
        return response.send();
    } 
});

var port = 1234;
app.listen(port);
console.log('Web server listening at port ' + port + '...');







/*
// Retrieving a single product by id
app.get('/api/product/:id', function(request, response) {
  console.log('by id');
  var pid = request.params.id;
  return productModel.find({ "id": pid }, function(err, product) {
    if(err)
      return console.log(err);
    else
      return response.send(product);
  });
});

// Retrieving a single product by name
app.get('/api/product/name/:name', function(request, response) {
  console.log('by name');
  var pname = request.params.name;
  return productModel.find({ "name": pname }, function(err, product) {
    if(err)
      return console.log(err);
    else
      return response.send(product);
  });
});

// Inserting a Product
app.post('/api/product', function(request, response) {
  var prod = new productModel({
    id: request.body.id,
    name: request.body.name,
    category: request.body.category,
    price: request.body.price
  });
  prod.save(function(err) {
    if (!err)
      return console.log('Product added');
    else
      return console.log(err);
  });
  return response.send(prod);
});

// Updating a product
app.put('/api/product/:id', function(request, response) {
  var pid = request.params.id;
  var product = { 'id': request.body.id, 
    	    'name': request.body.name,
    	    'category': request.body.category,
            'price': request.body.price };
  productModel.update({ "id": pid }, 
  { $set: product }, function(err, product) {
      if(!err)
        return console.log('Product updated');
      else
        return console.log(err);
    });
    return response.send(product);
});

// Deleting a product
app.delete('/api/product/:id', function(request, response) {
  var pid = request.params.id;
  productModel.remove({ "id": pid }, function(err, product) {
      if (!err)
        return response.send('Product deleted');
      else
        return console.log(err);
    });
  //return response.send(product);
});
*/
