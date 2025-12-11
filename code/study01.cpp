#include<iostream>
using namespace std;
int main(){
    int a=1000;
    int *p;


    
    p = &a;
    
    cout <<"a的地址"<<&a<<endl;
    cout<<"a的地址"<<p<<endl;

    *p =1000;
    cout << "a的值为" << a << endl;
    cout << "a的值为" << *p << endl;
    cout<<"你好"<<endl;

    system("pause");
    return 0;
}