from scipy.stats import norm
import matplotlib.pyplot as plt
import numpy as np

print("\n" + "=" * 50)
print("问题6：正态分布参数估计")
print("=" * 50)

# 使用问题3中的生活花费数据
data = np.array([2800, 2950, 3100, 2900, 3200, 3300, 
                3400, 3150, 3250, 3350, 3450, 3600]) + np.random.normal(0, 100, 12)

print("生活花费数据:")
for i, spending in enumerate(data, 1):
    print(f"  第{i}月: {spending:.2f}元")

# 极大似然估计
mu_mle = np.mean(data)
sigma2_mle = np.var(data, ddof=0)  # ddof=0 表示使用极大似然估计
sigma_mle = np.sqrt(sigma2_mle)

print(f"\n极大似然估计结果:")
print(f"  均值μ的MLE: {mu_mle:.4f}")
print(f"  方差σ²的MLE: {sigma2_mle:.4f}")
print(f"  标准差σ的MLE: {sigma_mle:.4f}")

# 无偏估计对比
mu_unbiased = np.mean(data)
sigma2_unbiased = np.var(data, ddof=1)  # 无偏估计
sigma_unbiased = np.sqrt(sigma2_unbiased)

print(f"\n无偏估计对比:")
print(f"  均值μ的无偏估计: {mu_unbiased:.4f}")
print(f"  方差σ²的无偏估计: {sigma2_unbiased:.4f}")
print(f"  标准差σ的无偏估计: {sigma_unbiased:.4f}")

# 计算置信区间
from scipy.stats import t
alpha = 0.05
n = len(data)
dof = n - 1

# 均值的置信区间
t_value = t.ppf(1 - alpha/2, dof)
mu_ci_lower = mu_mle - t_value * sigma_unbiased / np.sqrt(n)
mu_ci_upper = mu_mle + t_value * sigma_unbiased / np.sqrt(n)

print(f"\n95%置信区间:")
print(f"  均值μ的置信区间: ({mu_ci_lower:.4f}, {mu_ci_upper:.4f})")

# 可视化拟合的正态分布
plt.figure(figsize=(12, 8))

# 绘制直方图
plt.hist(data, bins=6, density=True, alpha=0.7, color='lightblue', 
         edgecolor='black', linewidth=1.2, label='数据直方图')

# 绘制拟合的正态分布曲线
x_norm = np.linspace(min(data)-200, max(data)+200, 200)
y_norm_mle = norm.pdf(x_norm, mu_mle, sigma_mle)
y_norm_unbiased = norm.pdf(x_norm, mu_unbiased, sigma_unbiased)

plt.plot(x_norm, y_norm_mle, 'r-', linewidth=3, 
         label=f'MLE拟合: μ={mu_mle:.1f}, σ={sigma_mle:.1f}')
plt.plot(x_norm, y_norm_unbiased, 'g--', linewidth=2, 
         label=f'无偏估计拟合: μ={mu_unbiased:.1f}, σ={sigma_unbiased:.1f}')

plt.xlabel('生活花费 (元)', fontsize=12)
plt.ylabel('概率密度', fontsize=12)
plt.title('生活花费的正态分布拟合与参数估计', fontsize=14)
plt.legend(fontsize=11)
plt.grid(True, alpha=0.3)

# 添加均值和置信区间标记
plt.axvline(mu_mle, color='red', linestyle='-', alpha=0.7, linewidth=1)
plt.axvline(mu_ci_lower, color='red', linestyle=':', alpha=0.5, linewidth=1)
plt.axvline(mu_ci_upper, color='red', linestyle=':', alpha=0.5, linewidth=1)

plt.tight_layout()
plt.show()

# 正态性检验（Q-Q图）
from scipy.stats import probplot

plt.figure(figsize=(10, 6))
probplot(data, dist="norm", plot=plt)
plt.title('Q-Q图: 数据正态性检验', fontsize=14)
plt.grid(True, alpha=0.3)
plt.tight_layout()
plt.show()

print(f"\n参数估计总结:")
print(f"  使用极大似然估计，生活花费服从正态分布 N({mu_mle:.2f}, {sigma_mle:.2f}²)")
print(f"  95%置信区间表明，真实的月均生活花费在{mu_ci_lower:.2f}元到{mu_ci_upper:.2f}元之间")