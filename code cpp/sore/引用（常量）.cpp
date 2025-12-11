#include<iostream>
using namespace std;
void show(const int &b){
 //常量引用

    // int b = 100; //错误,b是常量引用，不能修改
    cout <<b << endl;
}
int main(){
    const int &a = 10; //常量引用
    //常量引用可以绑定到非常量对象上
    
    int b = 20;
    show(b);
}