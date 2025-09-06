//#3
#include <iostream>
using namespace std;
int main() {
    setlocale(LC_CTYPE, "Rus");
    int x = 1, y, counter = 0;
    //cout << "¬ведите x ";
    //cin >> x;
    while (x != 0) { 
        cout << "¬ведите y ";
        cin >> y; 
        if (y != 0 && (x > 0 && y < 0 || x < 0 && y > 0)) {
            counter++;
        }
        x = y;
    }
    cout << counter << endl;
    return 0;
}