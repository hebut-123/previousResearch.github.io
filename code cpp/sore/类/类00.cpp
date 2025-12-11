#include<iostream>
using namespace std;
class Student{
//public 类内类外都可以访问；
//private、protected 只可以在类内访问；


// struct 默认权限是public ；
// class 默认权限是 private；

public :
    string Name;
    int Id;
    void show(){
        cout<<"名字是"<< Name<< "学号是"<<Id<<endl;
    }
    void setName(string name){
        Name = name;
    }
    void setId(int id ){
        Id = id;
    }

};
int main(){
    Student xu;
    // xu.Name = "xuqinzhuo";
    // xu.Id = 12;
    xu.setName("xuqinzhuo");
    xu.setId(12);
    xu.show();

    system("pasue");
    return 0;
}