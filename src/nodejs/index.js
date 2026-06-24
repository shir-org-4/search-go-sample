// Minimal Node.js sample app for code scanning tests
function greet(name) {
  return `Hello, ${name}!`;
}

function add(a, b) {
  return a + b;
}

console.log(greet("world"));
console.log("2 + 3 =", add(2, 3));

module.exports = { greet, add };
