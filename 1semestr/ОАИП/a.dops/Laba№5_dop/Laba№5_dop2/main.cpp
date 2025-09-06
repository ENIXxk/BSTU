//#5
#include<iostream>

using namespace std;
void main()
{
    setlocale(LC_CTYPE, "Rus");
    float a, b, c, r, s, t;
    cout << "Размер коробки:" << endl;
    cout << "Длина = ";cin >> a;
    cout << "Ширина = ";cin >> b;
    cout << "Высота = ";cin >> c;
    cout << "Размеры посылки:" << endl;
    cout << "Длина = ";cin >> r;
    cout << "Ширина = ";cin >> s;
    cout << "Высота = ";cin >> t;
    if ((a < r && b < s && c < t) ||
        (a < r && b < t && c < s) ||
        (a < s && b < r && c < t) ||
        (a < s && b < t && c < r) ||
        (a < t && b < s && c < r) ||
        (a < t && b < r && c < s))
        cout << "Влезет";
    else
        cout << "Не влезет";
}
