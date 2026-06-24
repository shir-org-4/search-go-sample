#include <iostream>
#include <string>

// Minimal C++ sample for code scanning tests
std::string greet(const std::string& name) {
    return "Hello, " + name + "!";
}

int add(int a, int b) {
    return a + b;
}

int main() {
    std::cout << greet("world") << std::endl;
    std::cout << "2 + 3 = " << add(2, 3) << std::endl;
    return 0;
}
