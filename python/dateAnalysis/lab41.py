import numpy as np
import statsmodels.api as sm
import matplotlib.pyplot as plt

years = np.arange(1990, 2006)

# 人口自然增长率
y = np.array([
    10.55, 10.42, 10.06, 9.14, 8.18, 7.58, 7.16, 6.95,
    6.87, 6.45, 6.01, 5.87, 5.57, 5.39, 5.38, 5.39
])

# 国民总收入 GNI
gni = np.array([
    68018, 70142, 70851, 74763, 86479, 98479, 108065, 115096,
    116812, 131274, 135472, 140880, 145907, 159587, 181889, 213152
])

# CPI 增长率
cpi = np.array([
    24.1, 17.1, 8.3, 6.3, 2.8, -1.4, -0.8, 0.8,
    2.8, -0.8, 0.4, 0.7, -0.8, 1.2, 3.9, 1.8
])

# 人均 GDP
pcgdp = np.array([
    4044, 5046, 5846, 6556, 7198, 7766, 8598, 9158,
    9606, 10482, 11028, 11536, 12040, 12396, 14340, 16024
])

X = np.column_stack([gni, cpi, pcgdp])
X = sm.add_constant(X)

model = sm.OLS(y, X)
result = model.fit()
print(result.summary())

# 拟合效果图
plt.figure()
plt.plot(years, y, 'o-', label='Actual')
plt.plot(years, result.fittedvalues, 's--', label='Fitted')
plt.xlabel('Year')
plt.ylabel('Population Natural Growth Rate')
plt.legend()
plt.grid(True)
plt.show()
