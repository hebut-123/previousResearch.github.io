#include<iostream>
using namespace std;


//构造函数 类名(){} 可以有参数 ，因此可以重载，无须手动调用，只调用一次；
//析构函数 ~类名(){}没有参数，不可以重载
class Person{
public :
    Person(){
        cout <<"无参构造函数调用"<<endl;
    }
    Person(int a ){
        cout <<" 有参构造函数调用"<<endl;
    }
    ~Person(){
        cout <<"析构函数调用"<<endl;
    }
    Person(const Person &p){
        cout <<"拷贝函数构造"<< endl;
    }
};
int main(){
    // Person p;
    // Person p1(10);
    // Person p2(p1);

    // Person p1 = Person(10);//有参构造；
    // Person p2 = Person(p1);//拷贝构造

    Person p1 = 10;//隐式转换法

}