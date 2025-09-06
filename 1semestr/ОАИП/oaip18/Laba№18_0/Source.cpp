
#include <iostream>
#include <cmath>
using namespace std;
double f(double x) {
    return 5*x - 1 + pow(x, 3);
}

double g(double x) {
    return x*x + 1 / x;
}

double dichotomyMethod(double a, double b, double e, double(*func)(double)) {
    if (func(a) * func(b) > 0) {
        cout << "Нет корней на данном интервале\n";
        return 0;
    }

    double c = a;
    while ((b - a) >= e) {
        c = (a + b) / 2;

        if (func(c) == 0.0)
            break;

        else if (func(c) * func(a) < 0)
            b = c;
        else
            a = c;
    }
    return c;
}

int main() {
    setlocale(LC_ALL, "Rus");
    double a = -100, b = 100, e = 0.001;
    double x = dichotomyMethod(a, b, e, f);
    cout << "Корень первого уравнения: " << x << endl;
    x = dichotomyMethod(a, b, e, g);
    cout << "Корень второго уравнения: " << x << endl;
    return 0;
}