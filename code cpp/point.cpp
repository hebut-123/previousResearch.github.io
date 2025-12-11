#include<iostream>
using namespace std;
int main(){
    int a=1000;
    int *p;

    p = &a;
    cout<< "a_address" <<&a<<endl;
    cout<<"a_address"<<p<<endl;

    *p =1000;
    cout << "a" << a << endl;
    cout << "a" << *p << endl;
    
    system("pause");
    return 0;
    
}