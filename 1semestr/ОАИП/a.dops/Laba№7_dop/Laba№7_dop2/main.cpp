//#4
#include <iostream>
int main() {
	int answer;
	for (int i = 1001; i < 10000; i++) {
		int counter = 0;
		if ((i % 2 == 0) && (i % 7 == 0) && (i % 11 == 0)) {
			counter += 1;
		}
		if (counter == 1) {
			int a, b, c, d;
			a = i / 1000;
			b = (i / 100) % 10;
			c = (i / 10) % 10;
			d = i % 10;
			//std::cout << a << " " << b << " " << c << " " << d << std::endl;
			if (a + b + c + d == 30) {
				std::cout << i;

			}
		}
	}
	return 0;
}