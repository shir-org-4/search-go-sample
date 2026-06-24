// Minimal TypeScript sample for code scanning tests
export function greet(name: string): string {
  return `Hello, ${name}!`;
}

export function add(a: number, b: number): number {
  return a + b;
}

console.log(greet("world"));
console.log("2 + 3 =", add(2, 3));
