from scipy.stats import binom
import matplotlib.pyplot as plt
import numpy as np

print("\n" + "=" * 50)
print("问题5：二项分布概率计算")
print("=" * 50)

n = 50  # 射击次数
p = 0.1  # 命中概率

print(f"射击参数:")
print(f"  射击次数: {n}")
print(f"  单次命中概率: {p}")

# 计算击中10次以上且40次以下的概率
# P(10 < X < 40) = P(X <= 39) - P(X <= 10)
prob_less_than_40 = binom.cdf(39, n, p)
prob_less_than_10 = binom.cdf(10, n, p)
target_prob = prob_less_than_40 - prob_less_than_10

print(f"\n概率计算:")
print(f"  P(X ≤ 10) = {prob_less_than_10:.8f}")
print(f"  P(X ≤ 39) = {prob_less_than_40:.8f}")
print(f"  P(10 < X < 40) = P(X ≤ 39) - P(X ≤ 10) = {target_prob:.8f}")
print(f"  即: {target_prob*100:.6f}%")

# 计算其他相关概率用于对比
prob_exactly_10 = binom.pmf(10, n, p)
prob_exactly_40 = binom.pmf(40, n, p)
prob_10_or_less = binom.cdf(10, n, p)
prob_40_or_more = 1 - binom.cdf(39, n, p)

print(f"\n相关概率:")
print(f"  P(X = 10) = {prob_exactly_10:.8f}")
print(f"  P(X = 40) = {prob_exactly_40:.8f}")
print(f"  P(X ≤ 10) = {prob_10_or_less:.8f}")
print(f"  P(X ≥ 40) = {prob_40_or_more:.8f}")

# 可视化二项分布
x_binom = np.arange(0, n+1)
pmf = binom.pmf(x_binom, n, p)

plt.figure(figsize=(12, 8))

# 概率质量函数
plt.subplot(2, 1, 1)
plt.bar(x_binom, pmf, alpha=0.7, color='skyblue', edgecolor='navy', linewidth=0.5)
# 标记目标区间
target_indices = (x_binom > 10) & (x_binom < 40)
plt.bar(x_binom[target_indices], pmf[target_indices], alpha=0.9, color='orange', edgecolor='red', linewidth=0.5, label='目标区间: 10 < X < 40')
plt.axvline(10, color='red', linestyle='--', alpha=0.8, label='X = 10')
plt.axvline(40, color='red', linestyle='--', alpha=0.8, label='X = 40')
plt.xlabel('命中次数')
plt.ylabel('概率')
plt.title(f'二项分布概率质量函数 (n={n}, p={p})')
plt.legend()
plt.grid(True, alpha=0.3)

# 累积分布函数
plt.subplot(2, 1, 2)
cdf = binom.cdf(x_binom, n, p)
plt.plot(x_binom, cdf, 'g-', linewidth=2, marker='o', markersize=3)
plt.axvline(10, color='red', linestyle='--', alpha=0.8)
plt.axvline(40, color='red', linestyle='--', alpha=0.8)
plt.axhline(prob_less_than_10, color='blue', linestyle=':', alpha=0.7, label=f'P(X≤10)={prob_less_than_10:.4f}')
plt.axhline(prob_less_than_40, color='purple', linestyle=':', alpha=0.7, label=f'P(X≤39)={prob_less_than_40:.4f}')
plt.xlabel('命中次数')
plt.ylabel('累积概率')
plt.title(f'二项分布累积分布函数 (n={n}, p={p})')
plt.legend()
plt.grid(True, alpha=0.3)

plt.tight_layout()
plt.show()

print(f"\n结论: 击中10次以上且40次以下的概率约为 {target_prob*100:.4f}%")