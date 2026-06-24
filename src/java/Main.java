public class Main {
    // Minimal Java sample for code scanning tests
    static String greet(String name) {
        return "Hello, " + name + "!";
    }

    static int add(int a, int b) {
        return a + b;
    }

    public static void main(String[] args) {
        System.out.println(greet("world"));
        System.out.println("2 + 3 = " + add(2, 3));
    }
}
