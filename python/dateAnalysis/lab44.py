import numpy as np
import matplotlib.pyplot as plt
from sklearn.svm import SVC
# 防止中文乱码
plt.rcParams['font.sans-serif'] = ['SimHei']  # 中文字体
plt.rcParams['axes.unicode_minus'] = False    # 负号正常显示
print("=== 第4题：SVM分类与支撑向量展示 ===\n")

def svm_classification_demo():
    # 设置随机种子以确保结果可复现
    np.random.seed(42)
    
    # 生成完全不交叉的两个类
    print("生成完全不交叉的两个类...")
    print("每个类包含30个样本")
    
    # 类1：中心在(1, 1)，方差较小
    class1_mean = [1, 1]
    class1_cov = [[0.1, 0], [0, 0.1]]  # 较小的方差
    class1 = np.random.multivariate_normal(class1_mean, class1_cov, 30)
    
    # 类2：中心在(3, 3)，方差较小，确保完全不交叉
    class2_mean = [3, 3]
    class2_cov = [[0.1, 0], [0, 0.1]]  # 较小的方差
    class2 = np.random.multivariate_normal(class2_mean, class2_cov, 30)
    
    # 合并数据
    X = np.vstack([class1, class2])
    y = np.array([0]*30 + [1]*30)  # 类别标签
    
    print(f"数据形状: X={X.shape}, y={y.shape}")
    print(f"类别0范围: X∈[{class1[:,0].min():.2f}, {class1[:,0].max():.2f}], "
          f"Y∈[{class1[:,1].min():.2f}, {class1[:,1].max():.2f}]")
    print(f"类别1范围: X∈[{class2[:,0].min():.2f}, {class2[:,0].max():.2f}], "
          f"Y∈[{class2[:,1].min():.2f}, {class2[:,1].max():.2f}]")
    
    # 检查数据是否完全不交叉
    class1_x_max, class1_x_min = class1[:,0].max(), class1[:,0].min()
    class1_y_max, class1_y_min = class1[:,1].max(), class1[:,1].min()
    class2_x_max, class2_x_min = class2[:,0].max(), class2[:,0].min()
    class2_y_max, class2_y_min = class2[:,1].max(), class2[:,1].min()
    
    if (class1_x_max < class2_x_min and class1_y_max < class2_y_min) or \
       (class2_x_max < class1_x_min and class2_y_max < class1_y_min):
        print("✓ 验证：两个类完全不交叉（线性可分）")
    else:
        print("⚠ 警告：两个类可能有交叉，尝试调整参数")
    
    # 创建并训练SVM模型
    print("\n训练SVM分类器...")
    svm_model = SVC(kernel='linear', C=1.0)  # 使用线性核，C=1.0
    svm_model.fit(X, y)
    
    # 获取支撑向量
    support_vectors = svm_model.support_vectors_
    support_vector_indices = svm_model.support_
    
    print(f"支撑向量数量: {len(support_vectors)}")
    print(f"支撑向量索引: {support_vector_indices}")
    
    # 获取决策函数的参数
    w = svm_model.coef_[0]  # 权重向量
    b = svm_model.intercept_[0]  # 偏置项
    
    print(f"决策函数: {w[0]:.3f} * x1 + {w[1]:.3f} * x2 + {b:.3f} = 0")
    print(f"分类准确率: {svm_model.score(X, y):.4f}")
    
    # 创建网格用于绘制决策边界
    x_min, x_max = X[:, 0].min() - 0.5, X[:, 0].max() + 0.5
    y_min, y_max = X[:, 1].min() - 0.5, X[:, 1].max() + 0.5
    
    xx, yy = np.meshgrid(
        np.linspace(x_min, x_max, 200),
        np.linspace(y_min, y_max, 200)
    )
    
    # 预测网格点的类别
    Z = svm_model.predict(np.c_[xx.ravel(), yy.ravel()])
    Z = Z.reshape(xx.shape)
    
    # 可视化
    plt.figure(figsize=(14, 10))
    
    # 1. 绘制决策区域
    plt.contourf(xx, yy, Z, alpha=0.3, cmap='coolwarm', levels=[-0.5, 0.5, 1.5])
    
    # 2. 绘制决策边界
    plt.contour(xx, yy, Z, colors='black', linewidths=1, levels=[0.5], alpha=0.8)
    
    # 3. 绘制数据点
    plt.scatter(X[y==0, 0], X[y==0, 1], 
                c='blue', marker='o', s=80, alpha=0.8, 
                edgecolors='k', linewidths=1, label='类别 0 (蓝色)')
    plt.scatter(X[y==1, 0], X[y==1, 1], 
                c='red', marker='^', s=80, alpha=0.8, 
                edgecolors='k', linewidths=1, label='类别 1 (红色)')
    
    # 4. 高亮显示支撑向量
    plt.scatter(support_vectors[:, 0], support_vectors[:, 1], 
                s=200, facecolors='none', edgecolors='gold', 
                linewidths=3, marker='s', label='支撑向量')
    
    # 5. 绘制决策边界线
    # 计算决策边界线
    a = -w[0] / w[1]
    b_line = -b / w[1]
    decision_boundary_x = np.linspace(x_min, x_max, 100)
    decision_boundary_y = a * decision_boundary_x + b_line
    
    plt.plot(decision_boundary_x, decision_boundary_y, 
             'k-', linewidth=2.5, label='决策边界')
    
    # 6. 绘制间隔边界
    margin = 1 / np.sqrt(np.sum(w**2))
    
    # 上间隔边界
    margin_y_upper = a * decision_boundary_x + (b_line + margin)
    # 下间隔边界
    margin_y_lower = a * decision_boundary_x + (b_line - margin)
    
    plt.plot(decision_boundary_x, margin_y_upper, 
             'k--', linewidth=1.5, alpha=0.7, label='间隔边界')
    plt.plot(decision_boundary_x, margin_y_lower, 
             'k--', linewidth=1.5, alpha=0.7)
    
    # 7. 填充间隔区域
    plt.fill_between(decision_boundary_x, margin_y_lower, margin_y_upper, 
                     alpha=0.1, color='gray', label='间隔区域')
    
    # 设置图形属性
    plt.xlabel('特征 X1', fontsize=12)
    plt.ylabel('特征 X2', fontsize=12)
    plt.title('SVM分类器：决策边界与支撑向量', fontsize=14, fontweight='bold')
    plt.legend(loc='upper left', fontsize=11)
    plt.grid(True, alpha=0.3, linestyle='--')
    plt.axis('equal')
    
    # 添加信息文本框
    info_text = f"""
    SVM 模型信息:
    • 核函数: 线性
    • 参数 C: 1.0
    • 权重 w: [{w[0]:.3f}, {w[1]:.3f}]
    • 偏置 b: {b:.3f}
    • 支撑向量数量: {len(support_vectors)}
    • 分类准确率: {svm_model.score(X, y):.2%}
    • 间隔宽度: {2*margin:.3f}
    """
    
    plt.text(0.02, 0.98, info_text, 
             transform=plt.gca().transAxes,
             fontsize=10,
             verticalalignment='top',
             bbox=dict(boxstyle='round', facecolor='wheat', alpha=0.9))
    
    # 调整布局
    plt.tight_layout()
    plt.show()
    
    # 打印详细信息
    print("\n支撑向量详细信息:")
    print("-" * 50)
    for i, sv in enumerate(support_vectors):
        print(f"支撑向量 {i+1}: 位置=({sv[0]:.3f}, {sv[1]:.3f}), "
              f"原始数据索引={support_vector_indices[i]}, "
              f"类别={y[support_vector_indices[i]]}")
    
    print(f"\n间隔宽度: {2*margin:.4f}")
    
    # 绘制支撑向量的放大视图
    print("\n生成支撑向量特写图...")
    plt.figure(figsize=(10, 8))
    
    # 绘制决策边界附近的区域
    plt.contourf(xx, yy, Z, alpha=0.3, cmap='coolwarm', levels=[-0.5, 0.5, 1.5])
    plt.contour(xx, yy, Z, colors='black', linewidths=1, levels=[0.5], alpha=0.8)
    
    # 绘制所有数据点（灰色，透明度较低）
    plt.scatter(X[:, 0], X[:, 1], c='gray', s=30, alpha=0.3, label='所有数据点')
    
    # 高亮显示支撑向量
    for i, sv in enumerate(support_vectors):
        color = 'blue' if y[support_vector_indices[i]] == 0 else 'red'
        plt.scatter(sv[0], sv[1], 
                   s=300, facecolors=color, edgecolors='gold',
                   linewidths=3, marker='s', alpha=0.8,
                   label=f'支撑向量 {i+1} (类{y[support_vector_indices[i]]})')
    
    # 绘制决策边界和间隔边界
    plt.plot(decision_boundary_x, decision_boundary_y, 'k-', linewidth=2.5, label='决策边界')
    plt.plot(decision_boundary_x, margin_y_upper, 'k--', linewidth=1.5, alpha=0.7, label='间隔边界')
    plt.plot(decision_boundary_x, margin_y_lower, 'k--', linewidth=1.5, alpha=0.7)
    
    # 只放大支撑向量附近的区域
    if len(support_vectors) > 0:
        sv_x_min, sv_x_max = support_vectors[:,0].min()-0.3, support_vectors[:,0].max()+0.3
        sv_y_min, sv_y_max = support_vectors[:,1].min()-0.3, support_vectors[:,1].max()+0.3
        plt.xlim(sv_x_min, sv_x_max)
        plt.ylim(sv_y_min, sv_y_max)
    
    plt.xlabel('特征 X1', fontsize=12)
    plt.ylabel('特征 X2', fontsize=12)
    plt.title('支撑向量特写图', fontsize=14, fontweight='bold')
    plt.legend(loc='upper left', fontsize=11)
    plt.grid(True, alpha=0.3, linestyle='--')
    
    plt.tight_layout()
    plt.show()
    
    return svm_model, support_vectors

# 执行第4题
if __name__ == "__main__":
    try:
        # 尝试导入sklearn，如果失败则提供安装指导
        svm_model, support_vectors = svm_classification_demo()
        print(f"\n✓ 第4题完成！")
        print(f"  成功训练SVM模型，找到{len(support_vectors)}个支撑向量")
        print(f"  生成2张可视化图形：主视图和支撑向量特写图")
    except ImportError as e:
        print(f"\n错误: {e}")
        print("需要安装scikit-learn库才能运行此程序")
        print("请执行: pip install scikit-learn")