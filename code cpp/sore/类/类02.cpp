#include<iostream>
using namespace std;
// 分析点与一个圆的关系
class Point {
public:
    void setX(int X){
        m_X = X;
    }
    int getX(){
        return m_X;
    }
    void setY(int Y){
        m_Y = Y;
    }
    int getY(){
        return m_Y;
    }
private:
    int m_X;
    int m_Y;
};
class Circle{
public :
    void setR(int R){
        m_R = R;
    }
    int getR(){
        return m_R;
    }
    void setCenter(Point Center){
        center = Center;
    }
    Point getCenter(){
        return center;
    }
private :
    int m_R;
    Point center;
};

void isIncircle(Circle &c, Point &p){
    int distance= (c.getCenter().getX()-p.getX())*(c.getCenter().getX()-p.getX())+
    (c.getCenter().getY()- p.getY())* (c.getCenter().getY()- p.getY());
    int ss = c.getR() *c.getR();
    if(distance == ss){
        cout <<"点在圆上"<<endl;
    }else if(distance >ss){
        cout << "点在圆外"<< endl;
    }else{
        cout << "点在圆内"<<endl;
    }
}

int main(){
    Circle cir;
    cir.setR(10);
    Point center;
    center.setX(10);
    center.setY(0);
    cir.setCenter(center);

    Point pp;
    pp.setX(10);
    pp.setY(11);
    isIncircle(cir,pp);

    system("pause");
    return 0;
}