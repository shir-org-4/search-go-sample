package main

import "fmt"

// Minimal Go sample for code scanning tests
func greet(name string) string {
	return "Hello, " + name + "!"
}

func add(a, b int) int {
	return a + b
}

func main() {
	fmt.Println(greet("world"))
	fmt.Println("2 + 3 =", add(2, 3))
}
