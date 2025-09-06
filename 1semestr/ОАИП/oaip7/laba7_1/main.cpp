#include <iostream>
void main() {
	int counter = 0, iter;
	for (iter = 100; iter < 1000; iter++) {
		
		if (iter / 100 == (iter / 10) % 10)
			 counter += 1;
		if (iter / 100 == iter % 10)
			counter += 1;
		if ((iter / 10) % 10 == iter % 10)
			counter += 1;
		if(counter == 0)
			std::cout << iter << "\n";
		counter = 0;
		//std::cout << iter << ": ";
		//std::cout << iter / 100 << "\t";
		//std::cout << (iter / 10) % 10 << "\t";
		//std::cout << iter % 10 << "\n";
	}
}