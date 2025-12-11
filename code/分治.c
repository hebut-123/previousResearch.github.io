#include <stdio.h>
#include <stdlib.h>
#include <math.h>

#define INF 1e9

// 定义点结构体
typedef struct {
    double x, y;
} Point;

// 计算两点之间的距离
double distance(Point p1, Point p2) {
    return sqrt((p1.x - p2.x) * (p1.x - p2.x) + (p1.y - p2.y) * (p1.y - p2.y));
}

// 比较函数，用于排序（按x坐标）
int compareX(const void* a, const void* b) {
    Point* p1 = (Point*)a;
    Point* p2 = (Point*)b;
    if (p1->x < p2->x) return -1;
    if (p1->x > p2->x) return 1;
    return 0;
}

// 比较函数，用于排序（按y坐标）
int compareY(const void* a, const void* b) {
    Point* p1 = (Point*)a;
    Point* p2 = (Point*)b;
    if (p1->y < p2->y) return -1;
    if (p1->y > p2->y) return 1;
    return 0;
}

// 暴力法：计算小于3个点时的最小距离
double bruteForce(Point points[], int n) {
    double min_dist = INF;
    for (int i = 0; i < n; i++) {
        for (int j = i + 1; j < n; j++) {
            double d = distance(points[i], points[j]);
            if (d < min_dist) {
                min_dist = d;
            }
        }
    }
    return min_dist;
}

// 合并阶段：检查跨越分割线的最小点对距离
double closestSplitPair(Point points[], Point strip[], int size, double delta) {
    double min_dist = delta;

    for (int i = 0; i < size; i++) {
        for (int j = i + 1; j < size && (strip[j].y - strip[i].y) < min_dist; j++) {
            double d = distance(strip[i], strip[j]);
            if (d < min_dist) {
                min_dist = d;
            }
        }
    }

    return min_dist;
}

// 分治法：递归计算最小点对距离
double closestPair(Point points[], Point points_y[], int left, int right) {
    if (right - left <= 3) {
        return bruteForce(points + left, right - left + 1);
    }

    int mid = (left + right) / 2;
    Point midPoint = points[mid];

    // 递归计算左半部分和右半部分
    double d1 = closestPair(points, points_y, left, mid);
    double d2 = closestPair(points, points_y, mid + 1, right);

    double delta = fmin(d1, d2);

    // 构建跨越分割线的点集
    Point* strip = (Point*)malloc((right - left + 1) * sizeof(Point));
    int j = 0;
    for (int i = left; i <= right; i++) {
        if (fabs(points[i].x - midPoint.x) < delta) {
            strip[j++] = points[i];
        }
    }

    // 合并阶段：计算跨越分割线的最小点对距离
    double min_dist = closestSplitPair(points, strip, j, delta);
    free(strip);

    return fmin(min_dist, delta);
}

// 主函数：入口，调用分治法进行计算
double closestPairWrapper(Point points[], int n) {
    // 按x和y坐标对点排序
    Point* points_x = (Point*)malloc(n * sizeof(Point));
    Point* points_y = (Point*)malloc(n * sizeof(Point));

    for (int i = 0; i < n; i++) {
        points_x[i] = points[i];
        points_y[i] = points[i];
    }

    qsort(points_x, n, sizeof(Point), compareX);
    qsort(points_y, n, sizeof(Point), compareY);

    double result = closestPair(points_x, points_y, 0, n - 1);

    free(points_x);
    free(points_y);
    return result;
}

// 测试主程序
int main() {
    int n;
    printf("请输入点的数量: ");
    scanf("%d", &n);

    Point* points = (Point*)malloc(n * sizeof(Point));

    printf("请输入每个点的坐标 (x, y): \n");
    for (int i = 0; i < n; i++) {
        scanf("%lf %lf", &points[i].x, &points[i].y);
    }

    double minDist = closestPairWrapper(points, n);
    printf("最小点对距离是: %.6f\n", minDist);

    free(points);
    return 0;
}
