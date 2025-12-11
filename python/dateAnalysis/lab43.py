import numpy as np
import matplotlib.pyplot as plt
from sklearn.cluster import KMeans
from sklearn.metrics import silhouette_score, adjusted_rand_score
# 防止中文乱码
plt.rcParams['font.sans-serif'] = ['SimHei']  # 中文字体
plt.rcParams['axes.unicode_minus'] = False    # 负号正常显示
print("=== 第3题：KMeans聚类分析 ===\n")

def kmeans_analysis():
    # 3.1 生成随机数据
    np.random.seed(42)
    
    print("生成三个均值、方差各不相同，且相互之间有少量交叉的类...")
    
    # 生成三个有少量交叉的类
    centers = [[1, 1], [2.5, 2.5], [2, 0.5]]  # 不同的均值
    stds = [0.3, 0.4, 0.35]  # 不同的方差
    
    datasets = []
    for i, (center, std) in enumerate(zip(centers, stds)):
        data = np.random.normal(loc=center, scale=std, size=(30, 2))
        datasets.append(data)
        print(f"类别 {i+1}: 中心={center}, 标准差={std}, 样本数=30")
    
    X = np.vstack(datasets)
    true_labels = np.array([0]*30 + [1]*30 + [2]*30)
    
    print(f"\n总样本数: {X.shape[0]}")
    print(f"数据范围: X∈[{X[:,0].min():.2f}, {X[:,0].max():.2f}], Y∈[{X[:,1].min():.2f}, {X[:,1].max():.2f}]")
    
    # 可视化原始数据和聚类结果
    fig, axes = plt.subplots(2, 2, figsize=(15, 12))
    
    # 1. 原始数据
    print("\n1. 显示原始数据分布...")
    colors = ['red', 'blue', 'green']
    for i in range(3):
        axes[0, 0].scatter(datasets[i][:, 0], datasets[i][:, 1], 
                          c=colors[i], label=f'Class {i+1}', alpha=0.7, s=50)
    axes[0, 0].set_xlabel('特征1')
    axes[0, 0].set_ylabel('特征2')
    axes[0, 0].set_title('原始数据 - 3个类（有少量交叉）')
    axes[0, 0].legend()
    axes[0, 0].grid(True, alpha=0.3)
    
    # 2. KMeans聚类（3类）
    print("2. 进行KMeans聚类（3类）...")
    kmeans_3 = KMeans(n_clusters=3, random_state=42, n_init=10)
    labels_3 = kmeans_3.fit_predict(X)
    scatter_3 = axes[0, 1].scatter(X[:, 0], X[:, 1], c=labels_3, cmap='viridis', alpha=0.7, s=50)
    axes[0, 1].scatter(kmeans_3.cluster_centers_[:, 0], kmeans_3.cluster_centers_[:, 1], 
                      marker='x', s=200, linewidths=3, color='red', label='聚类中心')
    axes[0, 1].set_xlabel('特征1')
    axes[0, 1].set_ylabel('特征2')
    axes[0, 1].set_title('KMeans聚类 - 3类')
    axes[0, 1].legend()
    axes[0, 1].grid(True, alpha=0.3)
    
    # 3. KMeans聚类（4类）
    print("3. 进行KMeans聚类（4类）...")
    kmeans_4 = KMeans(n_clusters=4, random_state=42, n_init=10)
    labels_4 = kmeans_4.fit_predict(X)
    scatter_4 = axes[1, 0].scatter(X[:, 0], X[:, 1], c=labels_4, cmap='viridis', alpha=0.7, s=50)
    axes[1, 0].scatter(kmeans_4.cluster_centers_[:, 0], kmeans_4.cluster_centers_[:, 1], 
                      marker='x', s=200, linewidths=3, color='red', label='聚类中心')
    axes[1, 0].set_xlabel('特征1')
    axes[1, 0].set_ylabel('特征2')
    axes[1, 0].set_title('KMeans聚类 - 4类')
    axes[1, 0].legend()
    axes[1, 0].grid(True, alpha=0.3)
    
    # 4. KMeans聚类（5类）
    print("4. 进行KMeans聚类（5类）...")
    kmeans_5 = KMeans(n_clusters=5, random_state=42, n_init=10)
    labels_5 = kmeans_5.fit_predict(X)
    scatter_5 = axes[1, 1].scatter(X[:, 0], X[:, 1], c=labels_5, cmap='viridis', alpha=0.7, s=50)
    axes[1, 1].scatter(kmeans_5.cluster_centers_[:, 0], kmeans_5.cluster_centers_[:, 1], 
                      marker='x', s=200, linewidths=3, color='red', label='聚类中心')
    axes[1, 1].set_xlabel('特征1')
    axes[1, 1].set_ylabel('特征2')
    axes[1, 1].set_title('KMeans聚类 - 5类')
    axes[1, 1].legend()
    axes[1, 1].grid(True, alpha=0.3)
    
    plt.tight_layout()
    plt.show()
    
    # 计算并显示聚类评估指标
    print("\n聚类效果评估:")
    print("=" * 50)
    
    for n_clusters, labels, kmeans_model in [(3, labels_3, kmeans_3), 
                                           (4, labels_4, kmeans_4), 
                                           (5, labels_5, kmeans_5)]:
        sil_score = silhouette_score(X, labels)
        ari_score = adjusted_rand_score(true_labels, labels) if n_clusters == 3 else "N/A"
        
        print(f"K={n_clusters}:")
        print(f"  轮廓系数 = {sil_score:.4f}")
        if n_clusters == 3:
            print(f"  调整兰德指数 = {ari_score:.4f}")
        print(f"  聚类中心位置:")
        for i, center in enumerate(kmeans_model.cluster_centers_):
            print(f"    中心{i+1}: ({center[0]:.3f}, {center[1]:.3f})")
        print()
    
    # 额外分析：肘部法则确定最佳K值
    print("使用肘部法则分析最佳K值...")
    inertias = []
    K_range = range(1, 8)
    
    for k in K_range:
        kmeans = KMeans(n_clusters=k, random_state=42, n_init=10)
        kmeans.fit(X)
        inertias.append(kmeans.inertia_)
    
    plt.figure(figsize=(10, 6))
    plt.plot(K_range, inertias, 'bo-', linewidth=2, markersize=8)
    plt.xlabel('聚类数量 K')
    plt.ylabel('簇内平方和 (Inertia)')
    plt.title('肘部法则 - 确定最佳聚类数量')
    plt.grid(True, alpha=0.3)
    plt.xticks(K_range)
    plt.show()
    
    print("\n肘部法则分析完成！通过图形可以观察最佳聚类数量。")

# 执行第3题
if __name__ == "__main__":
    kmeans_analysis()
    print(f"\n第3题完成！共生成4张图：原始数据图 + 3张聚类结果图")