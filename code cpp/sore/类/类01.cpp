#include<iostream>
#include<string>
using namespace std;

class Person {
public:
    void setName(string Name) {
        name = Name;
    }
    string getName() {
        return name;
    }
    void setAge(int Age) {
        if (Age > 150 || Age < 0) {
            cout << "重新输入" << endl;
            return;
        }
        age = Age;
    }
    int getAge() {
        return age;
    }

private:
    string name;
    int age;
};

int main() {
    Person xu;
    xu.setName("徐勤卓");
    xu.setAge(20);
    cout << "名字是 " << xu.getName() << endl;
    cout << "年龄是 " << xu.getAge() << endl;
    
    system("pause");
    return 0;
}

