// Minimal Rust sample for code scanning tests
fn greet(name: &str) -> String {
    format!("Hello, {}!", name)
}

fn add(a: i32, b: i32) -> i32 {
    a + b
}

fn main() {
    println!("{}", greet("world"));
    println!("2 + 3 = {}", add(2, 3));
}
